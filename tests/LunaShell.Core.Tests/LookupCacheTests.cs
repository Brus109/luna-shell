using LunaShell.Core;
using Xunit;

namespace LunaShell.Core.Tests;

public sealed class LookupCacheTests
{
    [Fact]
    public void CachesHitsAndMissingValues()
    {
        int calls = 0;
        var cache = new LookupCache<string, string?>(key => { calls++; return key == "found" ? "icon" : null; });
        Assert.Equal("icon", cache.Get("found"));
        Assert.Equal("icon", cache.Get("found"));
        Assert.Null(cache.Get("missing"));
        Assert.Null(cache.Get("missing"));
        Assert.Equal(2, calls);
    }
}
