using System.Text.Json;
using LibraryAutomationTests.Pages;

namespace LibraryAutomationTests.Tests
{
    public class LoginTestData
    {
        public string TestCaseName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool ExpectedSuccess { get; set; }
        public string ExpectedRole { get; set; } = string.Empty;
        public string ExpectedErrorMessage { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    [TestFixture]
    public class LoginDataDrivenTests : BaseTest
    {
        public static IEnumerable<TestCaseData> GetLoginTestData()
        {
            string dataPath = Path.Combine(AppContext.BaseDirectory, "TestData", "login_data.json");
            string jsonContent = File.ReadAllText(dataPath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var testCases = JsonSerializer.Deserialize<List<LoginTestData>>(jsonContent, options)
                            ?? new List<LoginTestData>();

            foreach (var item in testCases)
            {
                yield return new TestCaseData(item)
                    .SetName(item.TestCaseName)
                    .SetCategory(item.Category)
                    .SetDescription(item.Description);
            }
        }

        [Test]
        [TestCaseSource(nameof(GetLoginTestData))]
        public void TestLogin_DataDriven(LoginTestData data)
        {
            var loginPage = new LoginPage(driver);

            loginPage.Login(data.Username, data.Password);

            if (data.ExpectedSuccess)
            {
                Assert.That(loginPage.IsDashboardDisplayed(), Is.True,
                    $"[{data.TestCaseName}] Kỳ vọng đăng nhập thành công và hiển thị Dashboard.");
                Assert.That(loginPage.GetCurrentUserRole(), Is.EqualTo(data.ExpectedRole).IgnoreCase,
                    $"[{data.TestCaseName}] Vai trò người dùng không khớp.");
            }
            else
            {
                Assert.That(loginPage.IsErrorMessageDisplayed(), Is.True,
                    $"[{data.TestCaseName}] Kỳ vọng hiển thị thông báo lỗi.");
                Assert.That(loginPage.GetErrorMessage(), Does.Contain(data.ExpectedErrorMessage),
                    $"[{data.TestCaseName}] Nội dung thông báo lỗi không khớp.");
            }
        }
    }
}
