using LibraryAutomationTests.Config;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;

namespace LibraryAutomationTests
{
    [TestFixture]
    public class LibraryTests
    {
        private IWebDriver driver = null!;
        private WebDriverWait wait = null!;

        private static string BaseUrl => ConfigReader.BaseUrl;

        private readonly By usernameInput = By.Id("username");
        private readonly By passwordInput = By.Id("password");
        private readonly By loginButton = By.CssSelector("[data-test='login-button']");
        private readonly By loadingSpinner = By.Id("loading-spinner");
        private readonly By toastSuccess = By.CssSelector("[data-test='toast-success']");

        private readonly By dashboardTitle = By.CssSelector("[data-test='dashboard-title']");
        private readonly By navBooksButton = By.Id("nav-books");
        private readonly By booksListContainer = By.CssSelector("[data-test='books-list']");

        private readonly By searchBookInput = By.CssSelector("[data-test='search-book-input']");
        private readonly By searchBookButton = By.CssSelector("[data-test='search-book-btn']");
        private readonly By addToBorrowButton = By.CssSelector("[data-test='add-borrow-btn']");
        private readonly By openBorrowListButton = By.CssSelector("[data-test='open-borrow-list']");
        private readonly By borrowedBookItem = By.CssSelector("[data-test='borrowed-book-item']");

        [SetUp]
        public void Setup()
        {
            var options = new ChromeOptions();
            options.AddArgument("--window-size=1920,1080");
            if (ConfigReader.Headless)
            {
                options.AddArgument("--headless=new");
                options.AddArgument("--no-sandbox");
                options.AddArgument("--disable-dev-shm-usage");
            }

            driver = new ChromeDriver(options);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(ConfigReader.TimeoutSeconds));
        }

        [TearDown]
        public void Teardown()
        {
            driver.Quit();
            driver.Dispose();
        }

        [Test]
        public void Test01_OpenHomePage_ShouldDisplayCorrectTitle()
        {
            driver.Navigate().GoToUrl(BaseUrl);

            wait.Until(d => !string.IsNullOrWhiteSpace(d.Title));

            Assert.That(driver.Title, Does.Contain("Quản lý Thư viện"));
        }

        [Test]
        public void Test02_LoginAsLibrarian_AndNavigateToBooksCatalog()
        {
            LoginAsLibrarian();

            var booksMenu = WaitForElementClickable(navBooksButton);
            booksMenu.Click();

            var booksList = WaitForElementVisible(booksListContainer);
            Assert.That(booksList.Displayed, Is.True);
        }
        [Test]
        public void Test03_SearchBook_AddToBorrowCart_AndVerifyInBorrowDrawer()
        {
            LoginAsLibrarian();

            WaitForElementClickable(navBooksButton).Click();

            var searchInput = WaitForElementVisible(searchBookInput);
            searchInput.Clear();
            searchInput.SendKeys("Clean Code");

            WaitForElementClickable(searchBookButton).Click();
            WaitForLoadingFinish();

            var addButton = WaitForElementClickable(addToBorrowButton);
            addButton.Click();
            WaitForLoadingFinish();

            var existingItems = driver.FindElements(borrowedBookItem);
            if (existingItems.Count == 0 || !existingItems[0].Displayed)
            {
                // Dùng JavaScript click để xuyên qua thông báo toast đang che nút Phiếu mượn
                ClickWithJavaScript(openBorrowListButton);
            }

            var bookInCart = WaitForElementVisible(borrowedBookItem);
            Assert.That(bookInCart.Displayed, Is.True);
            Assert.That(bookInCart.Text, Does.Contain("Clean Code").IgnoreCase);
        }

        private void LoginAsLibrarian()
        {
            driver.Navigate().GoToUrl(BaseUrl);

            var userField = WaitForElementVisible(usernameInput);
            var passField = WaitForElementVisible(passwordInput);
            var submitBtn = WaitForElementClickable(loginButton);

            userField.Clear();
            userField.SendKeys("thuthu01");

            passField.Clear();
            passField.SendKeys("MatKhau@123");

            submitBtn.Click();

            WaitForLoadingFinish();
            var header = WaitForElementVisible(dashboardTitle);
            Assert.That(header.Displayed, Is.True);
        }

        private IWebElement WaitForElementVisible(By locator)
        {
            return wait.Until(d =>
            {
                var element = d.FindElement(locator);
                return element.Displayed ? element : null;
            })!;
        }

        private IWebElement WaitForElementClickable(By locator)
        {
            return wait.Until(d =>
            {
                var element = d.FindElement(locator);
                return (element.Displayed && element.Enabled) ? element : null;
            })!;
        }

        private void WaitForLoadingFinish()
        {
            wait.Until(d =>
            {
                var spinners = d.FindElements(loadingSpinner);
                return spinners.Count == 0 || !spinners[0].Displayed;
            });
        }
       private void WaitForToastToDisappear()
        {
            wait.Until(d =>
            {
                var toasts = d.FindElements(toastSuccess);
                return toasts.Count == 0 || !toasts[0].Displayed;
            });
        }
        private void WaitForToastCycle()
        {
            try
            {
                // Bước 1: Chờ tối đa 2s để toast kịp hiện ra
                var shortWait = new WebDriverWait(driver, TimeSpan.FromSeconds(2));
                shortWait.Until(d => d.FindElements(toastSuccess).Count > 0);
            }
            catch (WebDriverTimeoutException) { }

            // Bước 2: Chờ toast biến mất hoàn toàn khỏi DOM/màn hình
            wait.Until(d =>
            {
                var toasts = d.FindElements(toastSuccess);
                return toasts.Count == 0 || !toasts[0].Displayed;
            });
        }
        private void ClickWithJavaScript(By locator)
{
    var element = WaitForElementVisible(locator);
    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
}
            }
}