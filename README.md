# HeThongBaoDuongOTO_LVH1 — AutoCare Pro (ASP.NET Core MVC)

Hệ thống quản lý tiếp nhận dịch vụ rửa xe, bảo dưỡng định kỳ và sửa chữa tại Gara Ô tô (ứng dụng Công nghệ XML), được xây dựng theo kiến trúc **ASP.NET Core MVC (.NET 10.0)** chuẩn **Visual Studio Community 2026**.

## Cấu trúc Solution (`HeThongBaoDuongOTO_LVH1.sln`)

```text
HeThongBaoDuongOTO_LVH1/
├── HeThongBaoDuongOTO_LVH1.sln               # Solution Visual Studio 2026
└── HeThongBaoDuongOTO_LVH1/
    ├── Properties/launchSettings.json        # Cấu hình chạy HTTP (5000), HTTPS (7050), IIS Express
    ├── Controllers/
    │   ├── HomeController.cs                 # MVC Controller: Trang chủ, Đăng nhập, Cổng khách hàng
    │   ├── AdminController.cs                # MVC Controller: Các trang quản trị xưởng Gara
    │   └── Api/                              # Các REST API Controllers (/api/* và /api/xml/*)
    ├── Models/                               # 12 Entity Models + DTO Models + ErrorViewModel
    ├── Data/
    │   ├── QuanLiGaraDbContext.cs            # Entity Framework Core DbContext
    │   └── QuanLiGaraOto_Full.sql            # Script khởi tạo 14 bảng SQL Server & dữ liệu mẫu
    ├── Views/
    │   ├── Home/                             # Index.cshtml, DangNhap.cshtml, KhachHangPortal.cshtml
    │   ├── Admin/                            # TongQuan, TiepNhan, LenhSuaChua, KhoPhuTung, KhachHang, LichHen, BaoCao, TrungTamXml
    │   └── Shared/                           # _Layout.cshtml, Error.cshtml
    ├── XML/                                  # MauPhuTungImport.xml, PhuTungSchema.xsd, MauHoaDon.xslt, SoBaoDuong.xslt
    ├── wwwroot/assets/                       # CSS, JS Light/Dark mode và hình ảnh giao diện
    ├── KetNoiSQL.json & appsettings.json     # Cấu hình chuỗi kết nối SQL Server
    └── Program.cs                            # Điểm khởi chạy ứng dụng MVC + API + Swagger
```

## Tính năng Công nghệ XML trọng tâm

- **Kiểm định dữ liệu XML với XSD (`PhuTungSchema.xsd`)**: Sử dụng `XmlSchemaSet` và `ValidationEventHandler` kiểm tra mã SKU (`xs:pattern`), đơn giá và tồn kho (`xs:minInclusive >= 0`), thứ tự thẻ (`xs:sequence`) trước khi nạp vào SQL Server.
- **Biến đổi XML sang HTML bằng XSLT (`XslCompiledTransform`)**:
  - `MauHoaDon.xslt`: Kết xuất hóa đơn dịch vụ điện tử chuẩn khổ in A4.
  - `SoBaoDuong.xslt`: Kết xuất sổ theo dõi lịch sử bảo dưỡng điện tử theo biển số xe.
- **Truy vấn dữ liệu XPath (`XPathNavigator.Select`)**: Cho phép nhập biểu thức XPath lọc trực tiếp dữ liệu trên cây XML Sổ bảo dưỡng.

## Hướng dẫn mở và chạy trên Visual Studio Community 2026

1. **Khởi tạo Cơ sở dữ liệu SQL Server:**
   - Mở **SQL Server Management Studio (SSMS)** và chạy tệp `HeThongBaoDuongOTO_LVH1/Data/QuanLiGaraOto_Full.sql`.
   - Kiểm tra chuỗi kết nối `DefaultConnection` trong `KetNoiSQL.json` và `appsettings.json` cho đúng SQL Server trên máy.
2. **Mở Solution & Chạy ứng dụng:**
   - Mở tệp `HeThongBaoDuongOTO_LVH1.sln` bằng **Visual Studio Community 2026**.
   - Chọn profile **`http`** (cổng `http://localhost:5000`) và nhấn **F5** (hoặc nút Run màu xanh).
   - Trình duyệt sẽ tự động mở vào Trang chủ (`/`).
3. **Thông tin đăng nhập mặc định:**
   - **Quản trị Gara (Admin):** Tài khoản `admin` (hoặc `vanhai`), mật khẩu `admin123`.
   - **Khách hàng thân thiết:** Số điện thoại hoặc biển số xe có trong CSDL (ví dụ `0988123456` / `30A-123.45`).
