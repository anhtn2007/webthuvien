using Microsoft.Extensions.Configuration;

namespace LibraryAutomationTests.Config
{
    public static class ConfigReader
    {
        private static readonly IConfigurationRoot Configuration;

        static ConfigReader()
        {
            Configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
        }

        private static string? GetSetting(string key)
        {
            // Ưu tiên biến môi trường (CI/CD override như Headless=true), sau đó đọc từ appsettings.json
            return Environment.GetEnvironmentVariable(key) ?? Configuration[key];
        }

        public static string BaseUrl =>
            GetSetting("BaseUrl") ?? "http://localhost:5173";

        public static string Browser =>
            GetSetting("Browser") ?? "Chrome";

        public static int TimeoutSeconds =>
            int.TryParse(GetSetting("TimeoutSeconds"), out int timeout) ? timeout : 10;

        public static bool Headless =>
            bool.TryParse(GetSetting("Headless"), out bool headless) && headless;
    }
}
