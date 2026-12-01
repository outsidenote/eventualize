#!/usr/bin/env bash
#
# Unlists, on nuget.org, every listed version of the test, demo and benchmark packages
# that releases up to 4.0.26 published by mistake. Since 5.0.0 these projects are not packaged
# (see Tests/Directory.Build.props and Benchmarks/Directory.Build.props).
#
# Unlisting hides a version from search and from version resolution, but anyone who already
# references that exact version can still restore it. It can be undone on nuget.org
# (Manage package -> Listing). Deleting a package for good needs NuGet.org support.
#
# Usage:
#   scripts/unlist-non-library-packages.sh                 # dry run: show what would be unlisted
#   NUGET_API_KEY=... scripts/unlist-non-library-packages.sh --apply
#   NUGET_API_KEY=... scripts/unlist-non-library-packages.sh --apply EvDb.DemoWebApi   # only some packages
#
# The API key needs the "Unlist package" scope for these package ids. It is read from the
# NUGET_API_KEY environment variable and handed to curl on stdin, so it never appears in
# the process list or in your shell history (when you export it rather than type it inline).
#
# Safe to re-run: versions that are already unlisted are skipped. nuget.org can take a few
# minutes to report a version as unlisted, so a re-run soon after may unlist it again (harmless).
#
# Requires: bash, curl, python3.

set -euo pipefail

DEFAULT_PACKAGES=(
    MongoDbPaternsBenchmark
    EvDb.DemoWebApi
    EvDb.StressTestsConsole
    EvDb.StressTestsWebApi
    EvDb.StructuresValidation.Abstractions
    EvDb.StructuresValidation.Repositories
    EvDb.StructuresValidation.Services
    EvDb.StructuresValidation.WebApi
)
REGISTRATION_BASE="https://api.nuget.org/v3/registration5-gz-semver2"
PUBLISH_BASE="https://www.nuget.org/api/v2/package"
MAX_RETRIES=5
HEADERS_FILE=$(mktemp)
trap 'rm -f "$HEADERS_FILE"' EXIT

apply=false
packages=()
for arg in "$@"; do
    case "$arg" in
        --apply) apply=true ;;
        -h|--help) sed -n '2,24p' "$0" | sed 's/^# \{0,1\}//'; exit 0 ;;
        -*) echo "Unknown option: $arg" >&2; exit 2 ;;
        *) packages+=("$arg") ;;
    esac
done
if [[ ${#packages[@]} -eq 0 ]]; then
    packages=("${DEFAULT_PACKAGES[@]}")
fi

if $apply && [[ -z "${NUGET_API_KEY:-}" ]]; then
    echo "NUGET_API_KEY is not set. Export a nuget.org API key with the 'Unlist package' scope." >&2
    exit 2
fi

# Prints the listed versions of a package, one per line, from the NuGet registration API.
# Registration pages with many versions are not inlined in the index; those are fetched separately.
listed_versions() {
    local id_lower
    id_lower=$(printf '%s' "$1" | tr '[:upper:]' '[:lower:]')
    curl -sSf --compressed "$REGISTRATION_BASE/$id_lower/index.json" | python3 -I -c '
import json, sys, urllib.request, gzip

def fetch(url):
    request = urllib.request.Request(url, headers={"Accept-Encoding": "gzip"})
    with urllib.request.urlopen(request) as response:
        data = response.read()
        if response.headers.get("Content-Encoding") == "gzip":
            data = gzip.decompress(data)
        return json.loads(data)

index = json.load(sys.stdin)
for page in index.get("items", []):
    leaves = page.get("items") or fetch(page["@id"]).get("items", [])
    for leaf in leaves:
        entry = leaf["catalogEntry"]
        if entry.get("listed", True):
            print(entry["version"])
'
}

# Unlists one version. Returns 0 on success; waits and retries when rate limited.
unlist() {
    local id="$1" version="$2" attempt status retry_after
    for ((attempt = 1; attempt <= MAX_RETRIES; attempt++)); do
        # The key goes through curl's config on stdin, never on the command line.
        status=$(printf 'header = "X-NuGet-ApiKey: %s"\n' "$NUGET_API_KEY" |
            curl -sS --config - -o /dev/null -D "$HEADERS_FILE" -w '%{http_code}' \
                 -X DELETE "$PUBLISH_BASE/$id/$version") || status="000"
        case "$status" in
            200|204) return 0 ;;
            429|500|502|503|504|000)
                retry_after=$(awk -F': *' 'tolower($1) == "retry-after" { gsub(/[^0-9]/, "", $2); print $2; exit }' "$HEADERS_FILE")
                retry_after=${retry_after:-$((attempt * 30))}
                echo "    HTTP $status, retrying in ${retry_after}s (attempt $attempt of $MAX_RETRIES)" >&2
                sleep "$retry_after" ;;
            401|403)
                echo "    HTTP $status: nuget.org rejected the API key. It must be valid and have the 'Unlist package' scope for $id." >&2
                return 1 ;;
            404)
                echo "    HTTP 404: $id $version not found (already deleted?), skipping" >&2
                return 0 ;;
            *)
                echo "    HTTP $status: unexpected response" >&2
                return 1 ;;
        esac
    done
    echo "    Gave up after $MAX_RETRIES attempts" >&2
    return 1
}

total=0
done_count=0
for id in "${packages[@]}"; do
    if ! versions=$(listed_versions "$id"); then
        echo "$id: could not read its versions from nuget.org" >&2
        exit 1
    fi
    if [[ -z "$versions" ]]; then
        echo "$id: no listed versions"
        continue
    fi
    count=$(grep -c . <<< "$versions")
    total=$((total + count))
    echo "$id: $count listed version(s): ${versions%%$'\n'*} .. ${versions##*$'\n'}"

    $apply || continue
    while IFS= read -r version; do
        echo "  unlisting $id $version"
        if ! unlist "$id" "$version"; then
            echo "Stopped. $done_count version(s) unlisted so far; re-run to continue." >&2
            exit 1
        fi
        done_count=$((done_count + 1))
    done <<< "$versions"
done

if $apply; then
    echo "Done: unlisted $done_count of $total version(s)."
else
    echo "Dry run: $total version(s) would be unlisted. Re-run with --apply and NUGET_API_KEY set to unlist them."
fi
