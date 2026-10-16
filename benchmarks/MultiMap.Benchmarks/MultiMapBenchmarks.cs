using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;

namespace MultiMaps.Benchmarks;

/// <summary>
/// Compares <see cref="MultiMap{TKey, TValue}"/> with the hand-rolled
/// <c>Dictionary&lt;TKey, List&lt;TValue&gt;&gt;</c>, both bare (not thread-safe) and guarded by a
/// single <c>lock</c>. The locked variant copies the bucket on read, so it gives the same
/// snapshot guarantee as <see cref="MultiMap{TKey, TValue}"/>; the bare one hands out its live list.
/// Every benchmark processes the whole data set: <see cref="Keys"/> keys x <see cref="ValuesPerKey"/> values.
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class MultiMapBenchmarks
{
    [Params(1_000)]
    public int Keys;

    [Params(1, 10)]
    public int ValuesPerKey;

    private int[] _keys = null!;
    private int[] _values = null!;

    private MultiMap<int, int> _multiMap = null!;
    private DictionaryOfLists _plain = null!;
    private LockedDictionaryOfLists _locked = null!;

    [GlobalSetup]
    public void Setup()
    {
        var pairs = Keys * ValuesPerKey;
        _keys = new int[pairs];
        _values = new int[pairs];
        for (var i = 0; i < pairs; i++)
        {
            _keys[i] = i % Keys;
            _values[i] = i;
        }

        _multiMap = new MultiMap<int, int>();
        _plain = new DictionaryOfLists();
        _locked = new LockedDictionaryOfLists();
        for (var i = 0; i < pairs; i++)
        {
            _multiMap.Add(_keys[i], _values[i]);
            _plain.Add(_keys[i], _values[i]);
            _locked.Add(_keys[i], _values[i]);
        }
    }

    [GlobalCleanup]
    public void Cleanup() => _multiMap.Dispose();

    // ---- Add: build a fresh map holding every pair ----

    [Benchmark(Baseline = true), BenchmarkCategory("Add")]
    public int Add_DictionaryOfLists()
    {
        var map = new DictionaryOfLists();
        for (var i = 0; i < _keys.Length; i++) map.Add(_keys[i], _values[i]);
        return map.Count;
    }

    [Benchmark, BenchmarkCategory("Add")]
    public int Add_LockedDictionaryOfLists()
    {
        var map = new LockedDictionaryOfLists();
        for (var i = 0; i < _keys.Length; i++) map.Add(_keys[i], _values[i]);
        return map.Count;
    }

    [Benchmark, BenchmarkCategory("Add")]
    public int Add_MultiMap()
    {
        using var map = new MultiMap<int, int>();
        for (var i = 0; i < _keys.Length; i++) map.Add(_keys[i], _values[i]);
        return map.Count;
    }

    // ---- Lookup: fetch the values of every key ----

    [Benchmark(Baseline = true), BenchmarkCategory("Lookup")]
    public int Lookup_DictionaryOfLists()
    {
        var total = 0;
        for (var key = 0; key < Keys; key++)
            if (_plain.TryGetValues(key, out var values)) total += values.Count;
        return total;
    }

    [Benchmark, BenchmarkCategory("Lookup")]
    public int Lookup_LockedDictionaryOfLists()
    {
        var total = 0;
        for (var key = 0; key < Keys; key++)
            if (_locked.TryGetValues(key, out var values)) total += values.Count;
        return total;
    }

    [Benchmark, BenchmarkCategory("Lookup")]
    public int Lookup_MultiMap()
    {
        var total = 0;
        for (var key = 0; key < Keys; key++)
            if (_multiMap.TryGetValues(key, out var values)) total += values.Count;
        return total;
    }

    // ---- Concurrent lookup: the same per-key lookups split across 8 reader threads ----
    // The bare dictionary is safe here only because nothing writes; it is the upper bound.

    private const int ReaderThreads = 8;

    [Benchmark(Baseline = true), BenchmarkCategory("ConcurrentLookup")]
    public int ConcurrentLookup_DictionaryOfLists() =>
        ReadInParallel(key => _plain.TryGetValues(key, out var values) ? values.Count : 0);

    [Benchmark, BenchmarkCategory("ConcurrentLookup")]
    public int ConcurrentLookup_LockedDictionaryOfLists() =>
        ReadInParallel(key => _locked.TryGetValues(key, out var values) ? values.Count : 0);

    [Benchmark, BenchmarkCategory("ConcurrentLookup")]
    public int ConcurrentLookup_MultiMap() =>
        ReadInParallel(key => _multiMap.TryGetValues(key, out var values) ? values.Count : 0);

    private int ReadInParallel(Func<int, int> lookup)
    {
        var total = 0;
        var slice = Keys / ReaderThreads;
        Parallel.For(0, ReaderThreads, new ParallelOptions { MaxDegreeOfParallelism = ReaderThreads }, t =>
        {
            var local = 0;
            for (var key = t * slice; key < (t + 1) * slice; key++) local += lookup(key);
            Interlocked.Add(ref total, local);
        });
        return total;
    }

    // ---- ContainsPair: check every stored key/value pair ----

    [Benchmark(Baseline = true), BenchmarkCategory("ContainsPair")]
    public int ContainsPair_DictionaryOfLists()
    {
        var hits = 0;
        for (var i = 0; i < _keys.Length; i++)
            if (_plain.ContainsPair(_keys[i], _values[i])) hits++;
        return hits;
    }

    [Benchmark, BenchmarkCategory("ContainsPair")]
    public int ContainsPair_LockedDictionaryOfLists()
    {
        var hits = 0;
        for (var i = 0; i < _keys.Length; i++)
            if (_locked.ContainsPair(_keys[i], _values[i])) hits++;
        return hits;
    }

    [Benchmark, BenchmarkCategory("ContainsPair")]
    public int ContainsPair_MultiMap()
    {
        var hits = 0;
        for (var i = 0; i < _keys.Length; i++)
            if (_multiMap.ContainsPair(_keys[i], _values[i])) hits++;
        return hits;
    }

    // ---- Remove: add every pair, then remove them one by one ----
    // Removal needs a full map each time, so the build cost is included; compare with "Add".

    [Benchmark(Baseline = true), BenchmarkCategory("AddThenRemove")]
    public int AddThenRemove_DictionaryOfLists()
    {
        var map = new DictionaryOfLists();
        for (var i = 0; i < _keys.Length; i++) map.Add(_keys[i], _values[i]);
        for (var i = 0; i < _keys.Length; i++) map.Remove(_keys[i], _values[i]);
        return map.Count;
    }

    [Benchmark, BenchmarkCategory("AddThenRemove")]
    public int AddThenRemove_LockedDictionaryOfLists()
    {
        var map = new LockedDictionaryOfLists();
        for (var i = 0; i < _keys.Length; i++) map.Add(_keys[i], _values[i]);
        for (var i = 0; i < _keys.Length; i++) map.Remove(_keys[i], _values[i]);
        return map.Count;
    }

    [Benchmark, BenchmarkCategory("AddThenRemove")]
    public int AddThenRemove_MultiMap()
    {
        using var map = new MultiMap<int, int>();
        for (var i = 0; i < _keys.Length; i++) map.Add(_keys[i], _values[i]);
        for (var i = 0; i < _keys.Length; i++) map.Remove(_keys[i], _values[i]);
        return map.Count;
    }
}

/// <summary>The usual hand-rolled multi-map. Not thread-safe; reads return the live list.</summary>
internal sealed class DictionaryOfLists
{
    private readonly Dictionary<int, List<int>> _map = new();

    public int Count => _map.Count;

    public void Add(int key, int value)
    {
        if (!_map.TryGetValue(key, out var bucket))
        {
            bucket = new List<int>(1);
            _map[key] = bucket;
        }
        bucket.Add(value);
    }

    public bool Remove(int key, int value)
    {
        if (!_map.TryGetValue(key, out var bucket) || !bucket.Remove(value)) return false;
        if (bucket.Count == 0) _map.Remove(key);
        return true;
    }

    public bool TryGetValues(int key, out IReadOnlyList<int> values)
    {
        var found = _map.TryGetValue(key, out var bucket);
        values = bucket!;
        return found;
    }

    public bool ContainsPair(int key, int value) => _map.TryGetValue(key, out var bucket) && bucket.Contains(value);

    public int[] CopyValues(int key) => _map.TryGetValue(key, out var bucket) ? bucket.ToArray() : [];
}

/// <summary>The same dictionary of lists behind one exclusive lock, copying on read.</summary>
internal sealed class LockedDictionaryOfLists
{
    private readonly DictionaryOfLists _inner = new();
    private readonly Lock _gate = new();

    public int Count
    {
        get { lock (_gate) return _inner.Count; }
    }

    public void Add(int key, int value)
    {
        lock (_gate) _inner.Add(key, value);
    }

    public bool Remove(int key, int value)
    {
        lock (_gate) return _inner.Remove(key, value);
    }

    public bool TryGetValues(int key, out IReadOnlyList<int> values)
    {
        int[] copy;
        lock (_gate) copy = _inner.CopyValues(key);
        values = copy;
        return copy.Length > 0;
    }

    public bool ContainsPair(int key, int value)
    {
        lock (_gate) return _inner.ContainsPair(key, value);
    }
}
