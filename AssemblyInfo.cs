// Cấu hình chạy song song các class Test (Fixture) trong NUnit
// Mỗi Fixture chạy trên một luồng riêng với instance IWebDriver độc lập
[assembly: Parallelizable(ParallelScope.Fixtures)]
[assembly: LevelOfParallelism(2)]
