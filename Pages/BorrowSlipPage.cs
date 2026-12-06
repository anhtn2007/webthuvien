using OpenQA.Selenium;

namespace LibraryAutomationTests.Pages
{
    public class BorrowSlipPage : BasePage
    {
        // Toàn bộ locator được đóng gói private readonly By bên trong Page
        private readonly By borrowDrawer = By.CssSelector("[data-test='borrow-drawer']");
        private readonly By addedBookItems = By.CssSelector("[data-test='borrowed-book-item']");
        private readonly By selectReaderDropdown = By.CssSelector("[data-test='select-reader']");
        private readonly By borrowDateInput = By.CssSelector("[data-test='borrow-date']");
        private readonly By dueDateInput = By.CssSelector("[data-test='due-date']");
        private readonly By borrowNotesInput = By.CssSelector("[data-test='borrow-notes']");
        private readonly By confirmBorrowButton = By.CssSelector("[data-test='confirm-borrow-btn']");
        private readonly By errorMessageBox = By.CssSelector("[data-test='borrow-error-message']");
        private readonly By successToast = By.CssSelector("[data-test='toast-success']");
        private readonly By closeDrawerButton = By.CssSelector("[data-test='close-borrow-drawer']");

        public BorrowSlipPage(IWebDriver driver) : base(driver) { }

        public bool IsBorrowDrawerDisplayed()
        {
            return IsElementDisplayed(borrowDrawer);
        }

        public string GetAddedBookTitle()
        {
            return GetTextWithWait(addedBookItems);
        }

        public int GetAddedBooksCount()
        {
            return FindElementsWithWait(addedBookItems).Count;
        }

        public void SelectReader(string readerId)
        {
            SelectByValueWithWait(selectReaderDropdown, readerId);
        }

        public void EnterBorrowNotes(string notes)
        {
            SendKeysWithWait(borrowNotesInput, notes);
        }

        public void SetDueDate(string yyyyMmDd)
        {
            SendKeysWithWait(dueDateInput, yyyyMmDd);
        }

        public void ConfirmBorrow()
        {
            ClickWithWait(confirmBorrowButton);
            WaitForLoadingFinish();
        }

        public void SubmitBorrowForReader(string readerId, string notes = "")
        {
            SelectReader(readerId);
            if (!string.IsNullOrWhiteSpace(notes))
            {
                EnterBorrowNotes(notes);
            }
            ConfirmBorrow();
        }

        public bool IsErrorMessageDisplayed()
        {
            return IsElementDisplayed(errorMessageBox);
        }

        public string GetErrorMessage()
        {
            return GetTextWithWait(errorMessageBox);
        }

        public bool IsSuccessToastDisplayed()
        {
            return IsElementDisplayed(successToast);
        }

        public string GetSuccessMessage()
        {
            return GetTextWithWait(successToast);
        }

        public void CloseBorrowDrawer()
        {
            ClickWithWait(closeDrawerButton);
        }
    }
}
