using LibraryAutomationTests.Pages;

namespace LibraryAutomationTests.Tests
{
    [TestFixture]
    public class BorrowSlipTests : BaseTest
    {
        [Test]
        [Category("BorrowLimit")]
        [Description("Kiểm tra ràng buộc nghiệp vụ: Độc giả mượn vượt quá giới hạn tối đa 5 cuốn sách phải bị chặn và báo lỗi.")]
        public void Test_BorrowMoreThanMaxLimitOf5Books_ShouldShowErrorMessage()
        {
            // Bước 1: Đăng nhập bằng tài khoản Thủ thư
            var loginPage = new LoginPage(driver);
            loginPage.Login("thuthu01", "MatKhau@123");
            Assert.That(loginPage.IsDashboardDisplayed(), Is.True, "Phải đăng nhập thành công vào Dashboard.");

            // Bước 2: Chuyển sang trang Kho Sách và chọn 3 cuốn sách còn hàng vào giỏ mượn
            var catalogPage = new BookCatalogPage(driver);
            catalogPage.NavigateToBooksCatalog();
            catalogPage.AddMultipleAvailableBooksToBorrowSlip(3);

            // Bước 3: Mở ngăn kéo Lập phiếu mượn (BorrowSlipPage)
            catalogPage.GoToBorrowSlip();
            var borrowSlipPage = new BorrowSlipPage(driver);
            Assert.That(borrowSlipPage.IsBorrowDrawerDisplayed(), Is.True, "Drawer lập phiếu mượn phải hiển thị.");
            Assert.That(borrowSlipPage.GetAddedBooksCount(), Is.EqualTo(3), "Phiếu mượn phải có đúng 3 cuốn đã chọn.");

            // Bước 4: Chọn độc giả DG002 (Trần Thị Bình - hiện đang mượn 3 cuốn)
            // Tổng số sách sẽ là: 3 (đang mượn) + 3 (phiếu mới) = 6 cuốn > giới hạn tối đa 5 cuốn
            borrowSlipPage.SubmitBorrowForReader("DG002", "Test kiểm tra vượt quá giới hạn 5 cuốn");

            // Bước 5: Xác nhận hệ thống hiển thị cảnh báo lỗi vượt quá giới hạn 5 cuốn
            Assert.That(borrowSlipPage.IsErrorMessageDisplayed(), Is.True,
                "Hệ thống phải hiển thị thông báo lỗi khi tổng số sách mượn vượt quá 5 cuốn.");

            string errorMessage = borrowSlipPage.GetErrorMessage();
            Assert.That(errorMessage, Does.Contain("tối đa 5 cuốn"),
                $"Thông báo lỗi không đúng kỳ vọng. Thực tế: {errorMessage}");
        }
    }
}
