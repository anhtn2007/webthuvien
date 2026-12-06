using LibraryAutomationTests.Config;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace LibraryAutomationTests.Pages
{
    public class BasePage
    {
        protected readonly IWebDriver driver;
        protected readonly WebDriverWait wait;

        private readonly By loadingSpinner = By.Id("loading-spinner");

        public BasePage(IWebDriver driver)
            : this(driver, ConfigReader.TimeoutSeconds)
        {
        }

        public BasePage(IWebDriver driver, int timeoutInSeconds)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds));
        }

        protected IWebElement FindElementWithWait(By locator)
        {
            TestContext.Progress.WriteLine($"[BasePage] Tìm phần tử (Wait Visible): {locator}");
            return wait.Until(d =>
            {
                var elements = d.FindElements(locator);
                return elements.FirstOrDefault(e => e.Displayed);
            })!;
        }

        protected IReadOnlyCollection<IWebElement> FindElementsWithWait(By locator)
        {
            TestContext.Progress.WriteLine($"[BasePage] Tìm danh sách phần tử: {locator}");
            return wait.Until(d =>
            {
                var elements = d.FindElements(locator).Where(e => e.Displayed).ToList();
                return elements.Count > 0 ? elements : null;
            })!;
        }

        protected void ClickWithWait(By locator)
        {
            TestContext.Progress.WriteLine($"[BasePage] Click phần tử (Wait Clickable): {locator}");
            IWebElement element = wait.Until(d =>
            {
                var elements = d.FindElements(locator);
                return elements.FirstOrDefault(e => e.Displayed && e.Enabled);
            })!;
            element.Click();
        }

        protected void ClickWithJavaScript(By locator)
        {
            TestContext.Progress.WriteLine($"[BasePage] Click bằng JS (tránh bị che bởi toast): {locator}");
            IWebElement element = FindElementWithWait(locator);
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
        }

        protected void SendKeysWithWait(By locator, string text)
        {
            TestContext.Progress.WriteLine($"[BasePage] Nhập dữ liệu vào {locator} (độ dài: {text?.Length ?? 0} ký tự)");
            IWebElement element = FindElementWithWait(locator);
            element.Clear();
            if (!string.IsNullOrEmpty(text))
            {
                element.SendKeys(text);
            }
        }

        protected void SelectByValueWithWait(By locator, string value)
        {
            TestContext.Progress.WriteLine($"[BasePage] Chọn giá trị '{value}' trong dropdown: {locator}");
            IWebElement selectElement = FindElementWithWait(locator);
            var select = new SelectElement(selectElement);
            select.SelectByValue(value);
        }

        protected string GetTextWithWait(By locator)
        {
            string text = FindElementWithWait(locator).Text;
            TestContext.Progress.WriteLine($"[BasePage] Lấy text từ {locator}: \"{text}\"");
            return text;
        }

        protected bool IsElementDisplayed(By locator)
        {
            try
            {
                bool displayed = FindElementWithWait(locator).Displayed;
                TestContext.Progress.WriteLine($"[BasePage] Kiểm tra hiển thị {locator}: {displayed}");
                return displayed;
            }
            catch (WebDriverTimeoutException)
            {
                TestContext.Progress.WriteLine($"[BasePage] Kiểm tra hiển thị {locator}: false (Timeout)");
                return false;
            }
        }

        protected void WaitForLoadingFinish()
        {
            TestContext.Progress.WriteLine("[BasePage] Đang chờ loading spinner hoàn tất...");
            wait.Until(d =>
            {
                var spinners = d.FindElements(loadingSpinner);
                return spinners.Count == 0 || !spinners[0].Displayed;
            });
            TestContext.Progress.WriteLine("[BasePage] Loading spinner đã ẩn.");
        }
    }
}
