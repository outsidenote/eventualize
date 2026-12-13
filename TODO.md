# TODO — follow-ups

Work noticed and deferred on purpose.

- **Typed feature-flags accessor over event headers.** Add a typed `FeatureFlags`
  view on `EvDbEventHeaders` (`IEvDbEventMeta.Headers`, 5.1.0), so code reads and
  stamps flags without hand-written header keys. Blocked on parity with
  [eventualize-js](https://github.com/outsidenote/eventualize-js). As of Dec 2026
  the JS repo has no feature flags on any branch, and its `EvDbEvent` has no
  headers map yet. Design both together, or port the JS design once it exists.
  Open questions: the key convention (one key per flag, such as `ff.<name>`, or
  one key holding a JSON list), value types (on/off only, or variants), and
  whether flags should reach outbox messages (they don't carry headers today).
