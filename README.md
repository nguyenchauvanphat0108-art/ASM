# SauceDemo Test Automation Framework (.NET 8 + Selenium + NUnit)

[![SauceDemo Automation Tests](https://github.com/nguyenchauvanphat0108-art/ASM/actions/workflows/tests.yml/badge.svg)](https://github.com/nguyenchauvanphat0108-art/ASM/actions/workflows/tests.yml)

Framework kiểm thử tự động (End-to-End UI Automation Framework) cho hệ thống thương mại điện tử mẫu **[SauceDemo](https://www.saucedemo.com/)**, được xây dựng bằng **C# (.NET 8)**, **NUnit 3**, và **Selenium WebDriver 4** theo kiến trúc **Page Object Model (POM)**, hỗ trợ **Data-Driven Testing**, **chạy song song an toàn luồng**, **chụp ảnh tự động khi lỗi**, và tích hợp **CI/CD với GitHub Actions**.

---

## 1. Kiến trúc Framework & Công nghệ sử dụng

### Công nghệ cốt lõi
- **Ngôn ngữ & Runtime:** C# 12 / .NET 8 (`net8.0`)
- **Test Runner:** NUnit `3.14.0` + `NUnit3TestAdapter` `4.5.0`
- **Browser Automation:** Selenium WebDriver `4.54.0` + `Selenium.Support` `4.54.0`
- **Configuration:** `Microsoft.Extensions.Configuration` (`Json`, `Binder`) `8.0.x`
- **CI/CD:** GitHub Actions (`ubuntu-latest`, headless Chrome)

### Điểm nhấn kiến trúc
- **Page Object Model (POM) chuẩn OOP:**
  - `BasePage` đóng gói `IWebDriver`, `WebDriverWait` (Polling `200ms`), và các wrapper thao tác phần tử an toàn (`FindElement`, `Click`, `SendKeys`, `GetText`, `IsElementDisplayed`).
  - Toàn bộ `By` locator được đóng gói dạng `private readonly` bên trong từng lớp Page (`LoginPage`, `InventoryPage`, `CartPage`, `CheckoutPage`), ưu tiên `By.Id` và `By.CssSelector("[data-test='...']")`.
  - Lớp Test chỉ gọi nghiệp vụ từ Page Object, không thao tác trực tiếp với `Driver.FindElement` hay locator.
- **Zero `Thread.Sleep()`:** 100% sử dụng Explicit Wait (`WebDriverWait`) để xử lý độ trễ hiển thị phần tử, thông báo lỗi và chuyển trang (bao gồm cả tài khoản `performance_glitch_user`).
- **Cấu hình linh hoạt & Data-Driven Testing:**
  - Tham số môi trường (`BaseUrl`, `Browser`, `Headless`, `TimeoutSeconds`, `WindowSize`) được đọc từ `appsettings.json` qua `ConfigReader` và cho phép ghi đè bằng biến môi trường (phục vụ CI).
  - Bộ test đăng nhập đọc dữ liệu JSON từ `Data/login_data.json` qua `[TestCaseSource]`, bao phủ **ca thường**, **ca biên**, và **ca lỗi** (7 kịch bản).
- **Chạy song song, Logging & Báo cáo lỗi:**
  - Bật `[assembly: Parallelizable(ParallelScope.Fixtures)]` và `[assembly: LevelOfParallelism(3)]`, cô lập `IWebDriver` theo từng luồng bằng `ThreadLocal<IWebDriver?>` trong `BaseTest`.
  - `TestLogger` ghi nhật ký từng bước theo thời gian thực kèm ID luồng qua `TestContext.Progress`.
  - Khi test thất bại, `ScreenshotHelper` tự động chụp màn hình vào `TestResults/Screenshots/` kèm timestamp và đính kèm vào báo cáo qua `TestContext.AddTestAttachment()`.

---

## 2. Cấu trúc thư mục dự án

```text
SauceDemo.Automation/
├── .github/
│   └── workflows/
│       └── tests.yml                 # Workflow GitHub Actions CI/CD
├── screenshots/                      # Thư mục lưu ảnh minh họa báo cáo & CI
├── SauceDemo.Automation.sln          # Solution .NET 8
├── .gitignore
├── README.md
└── SauceDemo.Automation/
    ├── SauceDemo.Automation.csproj
    ├── AssemblyInfo.cs               # Cấu hình chạy song song NUnit
    ├── appsettings.json              # Cấu hình mặc định (URL, Browser, Headless, Timeout)
    ├── Config/
    │   ├── ConfigReader.cs           # Đọc appsettings.json & ghi đè qua biến môi trường
    │   └── TestSettings.cs           # Model cấu hình
    ├── Data/
    │   ├── LoginTestCase.cs          # Model dữ liệu Data-Driven
    │   ├── TestDataReader.cs         # Bộ đọc JSON cho [TestCaseSource]
    │   └── login_data.json           # Bộ dữ liệu kiểm thử (Normal, Boundary, Error)
    ├── Drivers/
    │   └── DriverFactory.cs          # Khởi tạo Chrome/Edge/Firefox WebDriver
    ├── Pages/
    │   ├── BasePage.cs               # Lớp nền POM + Explicit Wait wrappers
    │   ├── LoginPage.cs
    │   ├── InventoryPage.cs
    │   ├── CartPage.cs
    │   └── CheckoutPage.cs
    ├── Tests/
    │   ├── BaseTest.cs               # Vòng đời Driver (ThreadLocal) + chụp ảnh khi fail
    │   ├── SmokeTests.cs             # Kiểm thử mở trang chủ SauceDemo
    │   ├── LoginTests.cs             # Data-Driven tests cho luồng đăng nhập
    │   └── CartAndCheckoutTests.cs   # Kiểm thử giỏ hàng & thanh toán E2E
    └── Utils/
        ├── TestLogger.cs             # Helper ghi log tiến trình test
        └── ScreenshotHelper.cs       # Helper chụp ảnh màn hình khi test fail
```

---

## 3. Hướng dẫn cài đặt & Chạy kiểm thử

### Yêu cầu môi trường
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) trở lên
- Trình duyệt **Google Chrome** (Selenium Manager sẽ tự động tải `chromedriver` tương thích)

### Cài đặt dự án
```bash
git clone https://github.com/nguyenchauvanphat0108-art/ASM.git
cd ASM
dotnet restore SauceDemo.Automation.sln
dotnet build SauceDemo.Automation.sln --no-restore
```

### Các lệnh chạy test

1. **Chạy theo cấu hình mặc định trong `appsettings.json`:**
   ```bash
   dotnet test SauceDemo.Automation.sln
   ```

2. **Chạy ở chế độ có giao diện (Headed — hiển thị trình duyệt Chrome):**
   - PowerShell (Windows):
     ```powershell
     $env:Headless="false"
     dotnet test SauceDemo.Automation.sln
     ```
   - Bash (Linux/macOS):
     ```bash
     Headless=false dotnet test SauceDemo.Automation.sln
     ```

3. **Chạy ở chế độ Headless (không mở cửa sổ trình duyệt, chuẩn CI):**
   - PowerShell (Windows):
     ```powershell
     $env:Headless="true"
     dotnet test SauceDemo.Automation.sln --logger "console;verbosity=normal"
     ```
   - Bash (Linux/macOS):
     ```bash
     Headless=true dotnet test SauceDemo.Automation.sln --logger "console;verbosity=normal"
     ```

4. **Chạy và xuất báo cáo `.trx`:**
   ```bash
   dotnet test SauceDemo.Automation.sln --logger "trx;LogFileName=test_results.trx"
   ```
   File báo cáo sẽ được tạo tại `SauceDemo.Automation/TestResults/test_results.trx`, và ảnh chụp khi có test lỗi nằm tại `SauceDemo.Automation/TestResults/Screenshots/`.

---

## 4. Ảnh minh họa kiểm thử & CI/CD

| Hạng mục | Mô tả | Đường dẫn ảnh |
| :--- | :--- | :--- |
| **Test ổn định 3 lần xanh** | Kết quả chạy `dotnet test` 3 lần liên tiếp đều PASS | `screenshots/test-3-runs-pass.png` |
| **Báo cáo `.trx` & Log** | Kết quả thực thi song song và báo cáo test | `screenshots/test-report-trx.png` |
| **GitHub Actions CI Xanh** | Workflow `.github/workflows/tests.yml` chạy thành công | `screenshots/ci-green.png` |
| **GitHub Actions CI Đỏ** | Minh chứng CI phát hiện lỗi trước khi sửa xanh | `screenshots/ci-red.png` |
| **Pull Request & Merge** | Nhánh tính năng đã được kiểm tra và merge vào `main` | `screenshots/pull-request.png` |
| **GitHub Profile** | Trang GitHub cá nhân đã ghim dự án | `screenshots/profile.png` |

### Kiểm thử chạy 3 lần liên tiếp (Pass 100%)
![Test 3 Runs Pass](screenshots/test-3-runs-pass.png)

### Báo cáo `.trx` và chạy song song
![Test Report TRX](screenshots/test-report-trx.png)

### GitHub Actions CI Xanh
![CI Green](screenshots/ci-green.png)

### Minh chứng GitHub Actions CI Đỏ (trước khi sửa)
![CI Red](screenshots/ci-red.png)

### Pull Request & Merge
![Pull Request](screenshots/pull-request.png)

### GitHub Profile
![GitHub Profile](screenshots/profile.png)
