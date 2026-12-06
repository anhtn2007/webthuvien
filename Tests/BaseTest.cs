using LibraryAutomationTests.Config;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;

namespace LibraryAutomationTests.Tests
{
    public class BaseTest
    {
        // Biến instance (KHÔNG dùng static) để đảm bảo an toàn luồng khi chạy song song theo Fixture
        protected IWebDriver driver = null!;

        [SetUp]
        public void SetUp()
        {
            string testName = TestContext.CurrentContext.Test.Name;
            string browser = ConfigReader.Browser;
            bool headless = ConfigReader.Headless;
            string baseUrl = ConfigReader.BaseUrl;

            TestContext.Progress.WriteLine($"[BaseTest][SetUp] Bắt đầu test '{testName}' | Browser={browser} | Headless={headless}");

            driver = CreateWebDriver(browser, headless);
            driver.Manage().Window.Size = new System.Drawing.Size(1920, 1080);

            TestContext.Progress.WriteLine($"[BaseTest][SetUp] Điều hướng tới: {baseUrl}");
            driver.Navigate().GoToUrl(baseUrl);
        }

        [TearDown]
        public void TearDown()
        {
            string testName = TestContext.CurrentContext.Test.Name;
            var status = TestContext.CurrentContext.Result.Outcome.Status;

            TestContext.Progress.WriteLine($"[BaseTest][TearDown] Kết thúc test '{testName}' | Trạng thái: {status}");

            try
            {
                if (status == TestStatus.Failed && driver is ITakesScreenshot screenshotDriver)
                {
                    CaptureAndAttachScreenshot(screenshotDriver, testName);
                }
            }
            catch (Exception ex)
            {
                TestContext.Progress.WriteLine($"[BaseTest][TearDown] Lỗi khi chụp ảnh màn hình: {ex.Message}");
            }
            finally
            {
                if (driver != null)
                {
                    TestContext.Progress.WriteLine($"[BaseTest][TearDown] Đóng trình duyệt cho test '{testName}'.");
                    driver.Quit();
                    driver.Dispose();
                }
            }
        }

        private static void CaptureAndAttachScreenshot(ITakesScreenshot screenshotDriver, string testName)
        {
            string screenshotsDir = Path.Combine(TestContext.CurrentContext.WorkDirectory, "TestResults", "Screenshots");
            Directory.CreateDirectory(screenshotsDir);

            string safeTestName = string.Concat(testName.Split(Path.GetInvalidFileNameChars())).Replace(' ', '_');
            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string filePath = Path.Combine(screenshotsDir, $"{safeTestName}_{timestamp}.png");

            Screenshot screenshot = screenshotDriver.GetScreenshot();
            screenshot.SaveAsFile(filePath);

            TestContext.Progress.WriteLine($"[BaseTest][Screenshot] Đã lưu ảnh lỗi tại: {filePath}");
            TestContext.AddTestAttachment(filePath, $"Screenshot khi test '{testName}' thất bại");
        }

        private static IWebDriver CreateWebDriver(string browser, bool headless)
        {
            switch (browser.Trim().ToLowerInvariant())
            {
                case "edge":
                    var edgeOptions = new EdgeOptions();
                    edgeOptions.AddArgument("--window-size=1920,1080");
                    if (headless)
                    {
                        edgeOptions.AddArgument("--headless=new");
                        edgeOptions.AddArgument("--no-sandbox");
                        edgeOptions.AddArgument("--disable-dev-shm-usage");
                    }
                    return new EdgeDriver(edgeOptions);

                case "firefox":
                    var firefoxOptions = new FirefoxOptions();
                    if (headless)
                    {
                        firefoxOptions.AddArgument("-headless");
                    }
                    return new FirefoxDriver(firefoxOptions);

                case "chrome":
                default:
                    var chromeOptions = new ChromeOptions();
                    chromeOptions.AddArgument("--window-size=1920,1080");
                    if (headless)
                    {
                        chromeOptions.AddArgument("--headless=new");
                        chromeOptions.AddArgument("--no-sandbox");
                        chromeOptions.AddArgument("--disable-dev-shm-usage");
                    }
                    return new ChromeDriver(chromeOptions);
            }
        }
    }
}
