# 📚 Smart Library Hub — Hệ thống Quản lý Thư viện & Kiểm thử Tự động

[![Library Automation Tests CI](https://github.com/<your-username>/<your-repo>/actions/workflows/tests.yml/badge.svg)](https://github.com/<your-username>/<your-repo>/actions/workflows/tests.yml)

> **Lưu ý:** Thay `<your-username>/<your-repo>` bằng tên tài khoản và repository GitHub của bạn để hiển thị trạng thái CI Badge trực tiếp.

---

## 🎯 Mục tiêu dự án

Dự án xây dựng hoàn chỉnh một **Hệ thống Quản lý Thư viện (Library Management System)** hiện đại chạy trên local kết hợp với **Framework Kiểm thử Tự động (Automation Testing)** chuẩn công nghiệp cho môn học *Kiểm thử nâng cao cùng AI*.

### Tính năng chính được kiểm thử:
* **Đăng nhập & Phân quyền (`LoginDataDrivenTests`):** Xác thực tài khoản Thủ thư / Độc giả qua dữ liệu JSON (ca thường, ca biên, ca lỗi).
* **Quản lý Kho Sách (`BookCatalogPage`):** Tìm kiếm sách theo tên / ISBN, thêm sách vào giỏ mượn tạm.
* **Lập Phiếu Mượn & Giới hạn 5 cuốn (`BorrowSlipTests`):** Kiểm tra ràng buộc nghiệp vụ độc giả không được mượn vượt quá tối đa **5 cuốn** cùng lúc, hiển thị thông báo lỗi hoặc thành công.

---

## 🛠️ Công nghệ & Kiến trúc sử dụng

| Thành phần | Công nghệ / Mô hình |
| :--- | :--- |
| **Ứng dụng Web (AUT)** | HTML5, Tailwind CSS, JavaScript ES6 (`LocalStorage`), Node.js HTTP Server (`localhost:5173`) |
| **Ngôn ngữ & Runtime** | C# / .NET 10 (`net10.0`) |
| **Automation Framework** | Selenium WebDriver `4.54.0` + `Selenium.Support` |
| **Test Framework** | NUnit `5.0.0` + `NUnit3TestAdapter` |
| **Kiến trúc kiểm thử** | Page Object Model (**POM**) chuẩn OOP (`BasePage`, `LoginPage`, `BookCatalogPage`, `BorrowSlipPage`) |
| **Cấu hình & Dữ liệu** | Đọc cấu hình ngoài qua `appsettings.json` (`Microsoft.Extensions.Configuration.Json`) + Data-Driven Testing (`TestData/login_data.json` với `[TestCaseSource]`) |
| **Tối ưu & Báo cáo** | Chạy song song theo Fixture (`ParallelScope.Fixtures`), ghi log `TestContext.Progress`, tự động chụp ảnh lỗi (`ITakesScreenshot`) & đính kèm vào báo cáo `.trx` |
| **CI/CD** | GitHub Actions (`ubuntu-latest`, Chrome Headless `1920x1080`, `actions/upload-artifact@v4`) |

---

## 📂 Cây thư mục dự án

```text
web_thư_viện/
├── .github/
│   └── workflows/
│       └── tests.yml                       # Workflow GitHub Actions chạy CI tự động
├── css/
│   └── custom.css                          # CSS tùy chỉnh giao diện Dark/Light Mode
├── js/
│   ├── app.js                              # Logic giao diện SPA và xử lý DOM
│   ├── data.js                             # Dữ liệu mẫu (Tài khoản, 10 sách, 5 độc giả, 4 phiếu)
│   └── storage.js                          # Quản lý LocalStorage & nghiệp vụ mượn/trả (tối đa 5 cuốn)
├── index.html                              # Giao diện web chính (đầy đủ id & data-test)
├── server.js                               # Server Node.js nhẹ chạy ở cổng 5173
├── package.json
├── README.md
└── LibraryAutomationTests/
    ├── LibraryAutomationTests.slnx
    └── LibraryAutomationTests/
        ├── LibraryAutomationTests.csproj
        ├── AssemblyInfo.cs                 # Cấu hình chạy song song ParallelScope.Fixtures
        ├── appsettings.json                # Cấu hình BaseUrl, Browser, TimeoutSeconds, Headless
        ├── Config/
        │   └── ConfigReader.cs             # Đọc appsettings.json & biến môi trường
        ├── Pages/                          # Page Object Model (POM)
        │   ├── BasePage.cs                 # Hàm chờ tường minh WebDriverWait + logging
        │   ├── LoginPage.cs
        │   ├── BookCatalogPage.cs
        │   └── BorrowSlipPage.cs
        ├── TestData/
        │   └── login_data.json             # 8 bộ dữ liệu Data-Driven (Thường / Biên / Lỗi)
        └── Tests/                          # Test Suites kế thừa BaseTest
            ├── BaseTest.cs                 # [SetUp] khởi tạo driver, [TearDown] chụp ảnh khi lỗi
            ├── LoginDataDrivenTests.cs     # 8 test case đăng nhập tự động
            └── BorrowSlipTests.cs          # Test kiểm tra giới hạn mượn tối đa 5 cuốn
```

---

## 🚀 Hướng dẫn cài đặt và chạy kiểm thử

### Bước 1: Yêu cầu môi trường
* [.NET 10 SDK](https://dotnet.microsoft.com/download)
* [Node.js](https://nodejs.org/) (v18+)
* Trình duyệt **Google Chrome**

### Bước 2: Khởi động ứng dụng Web Quản lý Thư viện
Mở PowerShell thứ nhất tại thư mục gốc của repository:
```powershell
node server.js
```
Ứng dụng sẽ chạy tại địa chỉ: **`http://localhost:5173`**

### Bước 3: Chạy kiểm thử tự động (.NET CLI)
Mở PowerShell thứ hai tại thư mục dự án test:
```powershell
cd LibraryAutomationTests/LibraryAutomationTests
dotnet restore
```

* **Chạy toàn bộ các Fixture song song (mặc định theo `AssemblyInfo.cs`):**
  ```powershell
  dotnet test
  ```

* **Chạy từng bộ test riêng lẻ (tuần tự theo filter):**
  ```powershell
  # Chỉ chạy 8 test case Data-Driven Đăng nhập
  dotnet test --filter "FullyQualifiedName~LoginDataDrivenTests"

  # Chỉ chạy test kiểm tra giới hạn mượn vượt quá 5 cuốn
  dotnet test --filter "FullyQualifiedName~BorrowSlipTests"
  ```

* **Chạy ở chế độ Headless (không mở giao diện trình duyệt):**
  ```powershell
  $env:Headless="true"
  dotnet test
  ```

* **Chạy test và xuất file báo cáo `.trx` kèm log tiến trình:**
  ```powershell
  dotnet test --logger "console;verbosity=normal" --logger "trx;LogFileName=LibraryTestReport.trx"
  ```
  * Báo cáo `.trx` được lưu tại: `LibraryAutomationTests/LibraryAutomationTests/TestResults/LibraryTestReport.trx`
  * Nếu có test case thất bại, ảnh chụp màn hình tự động được lưu trong `TestResults/Screenshots/` và đính kèm vào báo cáo.

---

## 📸 Hình ảnh minh họa kết quả chạy Test & CI/CD

### 1. Kết quả chạy kiểm thử tại máy Local (`dotnet test`)
> *(Chèn ảnh chụp màn hình Terminal hiển thị kết quả Pass toàn bộ test case hoặc giao diện Test Explorer tại đây)*
```markdown
![Local Test Run](docs/images/local-test-result.png)
```

### 2. Kết quả chạy GitHub Actions CI (`ubuntu-latest` + Chrome Headless)
> *(Chèn ảnh chụp màn hình tab Actions trên GitHub hiển thị workflow xanh và Artifact `library-test-reports` tại đây)*
```markdown
![GitHub Actions CI](docs/images/github-actions-ci.png)
```

- **Kiem thu nghiep vu muon sach:** Xac nhan gioi han muon toi da 5 cuon sach/doc gia.
