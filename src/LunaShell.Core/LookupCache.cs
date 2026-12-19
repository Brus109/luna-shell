namespace LunaShell.Core;

public sealed class LookupCache<TKey, TValue>(Func<TKey, TValue> load) where TKey : notnull
{
    private readonly Dictionary<TKey, TValue> values = new();
    public TValue Get(TKey key)
    {
        if (!values.TryGetValue(key, out var value))
            values[key] = value = load(key);
        return value;
    }
}
