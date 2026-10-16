```

BenchmarkDotNet v0.15.8, macOS Tahoe 26.6.2 (25G83) [Darwin 25.6.0]
Apple M3 Max, 1 CPU, 16 logical and 16 physical cores
.NET SDK 10.0.100
  [Host]     : .NET 10.0.0 (10.0.0, 10.0.25.52411), Arm64 RyuJIT armv8.0-a
  DefaultJob : .NET 10.0.0 (10.0.0, 10.0.25.52411), Arm64 RyuJIT armv8.0-a


```
| Method                                   | Categories       | Keys | ValuesPerKey | Mean       | Error     | StdDev    | Ratio | RatioSD | Gen0    | Gen1    | Allocated | Alloc Ratio |
|----------------------------------------- |----------------- |----- |------------- |-----------:|----------:|----------:|------:|--------:|--------:|--------:|----------:|------------:|
| **Add_DictionaryOfLists**                    | **Add**              | **1000** | **1**            |  **16.125 μs** | **0.2468 μs** | **0.2061 μs** |  **1.00** |    **0.02** | **19.7754** |  **6.5918** |  **166216 B** |        **1.00** |
| Add_LockedDictionaryOfLists              | Add              | 1000 | 1            |  19.323 μs | 0.1303 μs | 0.1088 μs |  1.20 |    0.02 | 19.8364 |  5.9204 |  166288 B |        1.00 |
| Add_MultiMap                             | Add              | 1000 | 1            |  22.700 μs | 0.4174 μs | 0.3904 μs |  1.41 |    0.03 | 19.8669 |  6.5918 |  166360 B |        1.00 |
|                                          |                  |      |              |            |           |           |       |         |         |         |           |             |
| **Add_DictionaryOfLists**                    | **Add**              | **1000** | **10**           |  **78.815 μs** | **0.6510 μs** | **0.5436 μs** |  **1.00** |    **0.01** | **45.4102** | **15.1367** |  **382216 B** |        **1.00** |
| Add_LockedDictionaryOfLists              | Add              | 1000 | 10           |  99.808 μs | 0.6623 μs | 0.5171 μs |  1.27 |    0.01 | 45.4102 | 15.1367 |  382288 B |        1.00 |
| Add_MultiMap                             | Add              | 1000 | 10           | 142.029 μs | 1.5672 μs | 1.3087 μs |  1.80 |    0.02 | 45.4102 | 15.1367 |  382360 B |        1.00 |
|                                          |                  |      |              |            |           |           |       |         |         |         |           |             |
| **AddThenRemove_DictionaryOfLists**          | **AddThenRemove**    | **1000** | **1**            |  **23.348 μs** | **0.4634 μs** | **0.5861 μs** |  **1.00** |    **0.03** | **19.7754** |  **4.9438** |  **166216 B** |        **1.00** |
| AddThenRemove_LockedDictionaryOfLists    | AddThenRemove    | 1000 | 1            |  28.163 μs | 0.2734 μs | 0.2558 μs |  1.21 |    0.03 | 19.8364 |  5.4932 |  166288 B |        1.00 |
| AddThenRemove_MultiMap                   | AddThenRemove    | 1000 | 1            |  35.219 μs | 0.5611 μs | 0.5249 μs |  1.51 |    0.04 | 19.8364 |  6.5918 |  166360 B |        1.00 |
|                                          |                  |      |              |            |           |           |       |         |         |         |           |             |
| **AddThenRemove_DictionaryOfLists**          | **AddThenRemove**    | **1000** | **10**           | **186.702 μs** | **3.7328 μs** | **3.6661 μs** |  **1.00** |    **0.03** | **45.4102** | **15.1367** |  **382216 B** |        **1.00** |
| AddThenRemove_LockedDictionaryOfLists    | AddThenRemove    | 1000 | 10           | 232.146 μs | 4.4034 μs | 4.8944 μs |  1.24 |    0.03 | 45.4102 | 15.1367 |  382288 B |        1.00 |
| AddThenRemove_MultiMap                   | AddThenRemove    | 1000 | 10           | 328.195 μs | 5.5801 μs | 4.9466 μs |  1.76 |    0.04 | 45.4102 | 15.1367 |  382360 B |        1.00 |
|                                          |                  |      |              |            |           |           |       |         |         |         |           |             |
| **ConcurrentLookup_DictionaryOfLists**       | **ConcurrentLookup** | **1000** | **1**            |   **4.282 μs** | **0.0838 μs** | **0.1615 μs** |  **1.00** |    **0.05** |  **0.3281** |       **-** |    **2731 B** |        **1.00** |
| ConcurrentLookup_LockedDictionaryOfLists | ConcurrentLookup | 1000 | 1            |  52.086 μs | 0.9940 μs | 0.9298 μs | 12.18 |    0.51 |  4.2114 |       - |   35253 B |       12.91 |
| ConcurrentLookup_MultiMap                | ConcurrentLookup | 1000 | 1            |  43.283 μs | 0.6045 μs | 0.5047 μs | 10.12 |    0.40 |  4.2114 |       - |   35201 B |       12.89 |
|                                          |                  |      |              |            |           |           |       |         |         |         |           |             |
| **ConcurrentLookup_DictionaryOfLists**       | **ConcurrentLookup** | **1000** | **10**           |   **4.144 μs** | **0.0822 μs** | **0.1396 μs** |  **1.00** |    **0.05** |  **0.3281** |       **-** |    **2731 B** |        **1.00** |
| ConcurrentLookup_LockedDictionaryOfLists | ConcurrentLookup | 1000 | 10           |  53.326 μs | 0.8583 μs | 0.7167 μs | 12.88 |    0.46 |  8.0566 |  0.0610 |   67234 B |       24.62 |
| ConcurrentLookup_MultiMap                | ConcurrentLookup | 1000 | 10           |  47.527 μs | 0.8908 μs | 0.8333 μs | 11.48 |    0.43 |  8.0566 |       - |   67280 B |       24.64 |
|                                          |                  |      |              |            |           |           |       |         |         |         |           |             |
| **ContainsPair_DictionaryOfLists**           | **ContainsPair**     | **1000** | **1**            |   **3.014 μs** | **0.0109 μs** | **0.0096 μs** |  **1.00** |    **0.00** |       **-** |       **-** |         **-** |          **NA** |
| ContainsPair_LockedDictionaryOfLists     | ContainsPair     | 1000 | 1            |   5.365 μs | 0.0245 μs | 0.0205 μs |  1.78 |    0.01 |       - |       - |         - |          NA |
| ContainsPair_MultiMap                    | ContainsPair     | 1000 | 1            |  11.027 μs | 0.1038 μs | 0.0920 μs |  3.66 |    0.03 |       - |       - |         - |          NA |
|                                          |                  |      |              |            |           |           |       |         |         |         |           |             |
| **ContainsPair_DictionaryOfLists**           | **ContainsPair**     | **1000** | **10**           |  **46.580 μs** | **0.3096 μs** | **0.2744 μs** |  **1.00** |    **0.01** |       **-** |       **-** |         **-** |          **NA** |
| ContainsPair_LockedDictionaryOfLists     | ContainsPair     | 1000 | 10           |  64.731 μs | 0.2760 μs | 0.2304 μs |  1.39 |    0.01 |       - |       - |         - |          NA |
| ContainsPair_MultiMap                    | ContainsPair     | 1000 | 10           | 146.250 μs | 0.6660 μs | 0.6230 μs |  3.14 |    0.02 |       - |       - |         - |          NA |
|                                          |                  |      |              |            |           |           |       |         |         |         |           |             |
| **Lookup_DictionaryOfLists**                 | **Lookup**           | **1000** | **1**            |   **1.963 μs** | **0.0183 μs** | **0.0163 μs** |  **1.00** |    **0.01** |       **-** |       **-** |         **-** |          **NA** |
| Lookup_LockedDictionaryOfLists           | Lookup           | 1000 | 1            |   8.345 μs | 0.0475 μs | 0.0444 μs |  4.25 |    0.04 |  3.8147 |       - |   32000 B |          NA |
| Lookup_MultiMap                          | Lookup           | 1000 | 1            |  12.896 μs | 0.0623 μs | 0.0583 μs |  6.57 |    0.06 |  3.8147 |       - |   32000 B |          NA |
|                                          |                  |      |              |            |           |           |       |         |         |         |           |             |
| **Lookup_DictionaryOfLists**                 | **Lookup**           | **1000** | **10**           |   **1.742 μs** | **0.0072 μs** | **0.0064 μs** |  **1.00** |    **0.01** |       **-** |       **-** |         **-** |          **NA** |
| Lookup_LockedDictionaryOfLists           | Lookup           | 1000 | 10           |   9.246 μs | 0.0479 μs | 0.0424 μs |  5.31 |    0.03 |  7.6447 |       - |   64000 B |          NA |
| Lookup_MultiMap                          | Lookup           | 1000 | 10           |  14.480 μs | 0.1380 μs | 0.1224 μs |  8.31 |    0.07 |  7.6447 |       - |   64000 B |          NA |
