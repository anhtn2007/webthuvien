using OpenQA.Selenium;

namespace LibraryAutomationTests.Pages
{
    public class BookCatalogPage : BasePage
    {
        private readonly By navBooksButton = By.Id("nav-books");
        private readonly By booksListContainer = By.CssSelector("[data-test='books-list']");
        private readonly By searchInput = By.CssSelector("[data-test='search-book-input']");
        private readonly By searchButton = By.CssSelector("[data-test='search-book-btn']");
        private readonly By availableAddToBorrowButtons = By.CssSelector("[data-test='add-borrow-btn']:not([disabled])");
        private readonly By borrowSlipIcon = By.CssSelector("[data-test='open-borrow-list']");
        private readonly By cartCountBadge = By.CssSelector("[data-test='cart-count']");

        public BookCatalogPage(IWebDriver driver) : base(driver) { }

        public void NavigateToBooksCatalog()
        {
            ClickWithWait(navBooksButton);
            FindElementWithWait(booksListContainer);
        }

        public bool IsCatalogDisplayed()
        {
            return IsElementDisplayed(booksListContainer);
        }

        public void SearchBook(string bookTitle)
        {
            SendKeysWithWait(searchInput, bookTitle);
            ClickWithWait(searchButton);
            WaitForLoadingFinish();
        }

        public void AddFirstBookToBorrowSlip()
        {
            ClickWithWait(availableAddToBorrowButtons);
        }

        public void AddMultipleAvailableBooksToBorrowSlip(int quantity)
        {
            for (int i = 1; i <= quantity; i++)
            {
                ClickWithWait(availableAddToBorrowButtons);
                int expectedCount = i;
                wait.Until(_ => GetTextWithWait(cartCountBadge) == expectedCount.ToString());
            }
        }

        public void GoToBorrowSlip()
        {
            ClickWithJavaScript(borrowSlipIcon);
        }
    }
}
