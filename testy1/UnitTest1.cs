using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;

namespace LibraryAutomationTests
{
    [TestFixture]
    public class UnitTest1
    {
        private IWebDriver driver = null!;
        private WebDriverWait wait = null!;
        private const string BaseUrl = "http://localhost:5173";

        [SetUp]
        public void SetUp()
        {
            var options = new ChromeOptions();
            options.AddArgument("--window-size=1920,1080");

            driver = new ChromeDriver(options);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        [Test]
        public void Test01_OpenHomePage_ShouldDisplayCorrectTitle()
        {
            driver.Navigate().GoToUrl(BaseUrl);

            // Chờ tường minh cho đến khi tiêu đề trang được tải xong
            wait.Until(d => !string.IsNullOrWhiteSpace(d.Title));

            Assert.That(driver.Title, Does.Contain("Quản lý Thư viện"));
        }

        [TearDown]
        public void TearDown()
        {
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
            }
        }
    }
}