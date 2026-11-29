namespace EvDb.Core.Tests;

/// <summary>
/// Array-typed record members use [OrderedEquality] (Generator.Equals): they compare by
/// content, element by element and in order, not by array reference.
/// </summary>
[Trait("Kind", "UnitTest")]
public class EqualityTests
{
    [Fact]
    public void Snapshot_result_with_same_state_bytes_in_different_arrays_is_equal()
    {
        var a = new EvDbStoredSnapshotResult(7, null, [1, 2, 3]);
        var b = new EvDbStoredSnapshotResult(7, null, [1, 2, 3]);

        Assert.NotSame(a.State, b.State);
        Assert.Equal(a, b);
        Assert.True(a == b);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    [Theory]
    [InlineData(new byte[] { 1, 2, 4 })]    // different content
    [InlineData(new byte[] { 3, 2, 1 })]    // same elements, different order
    [InlineData(new byte[] { 1, 2 })]       // different length
    public void Snapshot_result_with_different_state_is_not_equal(byte[] other)
    {
        var a = new EvDbStoredSnapshotResult(7, null, [1, 2, 3]);
        var b = new EvDbStoredSnapshotResult(7, null, other);

        Assert.NotEqual(a, b);
    }

    [Fact]
    public void Admin_query_templates_compare_create_environment_by_content()
    {
        var a = new EvDbAdminQueryTemplates { CreateEnvironment = ["create a", "create b"], DestroyEnvironment = "drop" };
        var same = new EvDbAdminQueryTemplates { CreateEnvironment = ["create a", "create b"], DestroyEnvironment = "drop" };
        var reordered = new EvDbAdminQueryTemplates { CreateEnvironment = ["create b", "create a"], DestroyEnvironment = "drop" };

        Assert.Equal(a, same);
        Assert.Equal(a.GetHashCode(), same.GetHashCode());
        Assert.NotEqual(a, reordered); // script order matters
    }
}
