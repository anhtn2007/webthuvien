using OpenQA.Selenium;

namespace LibraryAutomationTests.Pages
{
    public class LoginPage : BasePage
    {
        private readonly By usernameInput = By.Id("username");
        private readonly By passwordInput = By.Id("password");
        private readonly By loginButton = By.CssSelector("[data-test='login-button']");
        private readonly By errorMessageLabel = By.CssSelector("[data-test='error-message']");
        private readonly By dashboardTitle = By.CssSelector("[data-test='dashboard-title']");
        private readonly By currentUserRole = By.CssSelector("[data-test='current-user-role']");

        public LoginPage(IWebDriver driver) : base(driver) { }

        public void EnterUsername(string username)
        {
            SendKeysWithWait(usernameInput, username);
        }

        public void EnterPassword(string password)
        {
            SendKeysWithWait(passwordInput, password);
        }

        public void ClickLogin()
        {
            ClickWithWait(loginButton);
        }

        public void Login(string username, string password)
        {
            EnterUsername(username);
            EnterPassword(password);
            ClickLogin();
            WaitForLoadingFinish();
        }

        public bool IsDashboardDisplayed()
        {
            return IsElementDisplayed(dashboardTitle);
        }

        public string GetCurrentUserRole()
        {
            return GetTextWithWait(currentUserRole);
        }

        public bool IsErrorMessageDisplayed()
        {
            return IsElementDisplayed(errorMessageLabel);
        }

        public string GetErrorMessage()
        {
            return GetTextWithWait(errorMessageLabel);
        }
    }
}
