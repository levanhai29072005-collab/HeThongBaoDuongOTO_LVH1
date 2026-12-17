-- =========================================================================
-- HỆ THỐNG CƠ SỞ DỮ LIỆU GARA Ô TÔ CHUYÊN NGHIỆP - 14 BẢNG RÀNG BUỘC CHẶT CHẼ
-- DATABASE: QuanLiGaraOto (Microsoft SQL Server)
-- =========================================================================

USE master;
GO

IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'QuanLiGaraOto')
BEGIN
    CREATE DATABASE QuanLiGaraOto;
END
GO

USE QuanLiGaraOto;
GO

-- 1. XÓA CÁC BẢNG CŨ THEO ĐÚNG THỨ TỰ RÀNG BUỘC
IF OBJECT_ID('dbo.HoaDons', 'U') IS NOT NULL DROP TABLE dbo.HoaDons;
IF OBJECT_ID('dbo.ChiTietLenh_PhuTung', 'U') IS NOT NULL DROP TABLE dbo.ChiTietLenh_PhuTung;
IF OBJECT_ID('dbo.ChiTietLenh_DichVu', 'U') IS NOT NULL DROP TABLE dbo.ChiTietLenh_DichVu;
IF OBJECT_ID('dbo.LenhSuaChuas', 'U') IS NOT NULL DROP TABLE dbo.LenhSuaChuas;
IF OBJECT_ID('dbo.LichHens', 'U') IS NOT NULL DROP TABLE dbo.LichHens;
IF OBJECT_ID('dbo.KhoPhuTungs', 'U') IS NOT NULL DROP TABLE dbo.KhoPhuTungs;
IF OBJECT_ID('dbo.DanhMucPhuTungs', 'U') IS NOT NULL DROP TABLE dbo.DanhMucPhuTungs;
IF OBJECT_ID('dbo.NhaCungCaps', 'U') IS NOT NULL DROP TABLE dbo.NhaCungCaps;
IF OBJECT_ID('dbo.DichVus', 'U') IS NOT NULL DROP TABLE dbo.DichVus;
IF OBJECT_ID('dbo.NhomDichVus', 'U') IS NOT NULL DROP TABLE dbo.NhomDichVus;
IF OBJECT_ID('dbo.KhoangSuaChuas', 'U') IS NOT NULL DROP TABLE dbo.KhoangSuaChuas;
IF OBJECT_ID('dbo.NhanViens', 'U') IS NOT NULL DROP TABLE dbo.NhanViens;
IF OBJECT_ID('dbo.Xes', 'U') IS NOT NULL DROP TABLE dbo.Xes;
IF OBJECT_ID('dbo.KhachHangs', 'U') IS NOT NULL DROP TABLE dbo.KhachHangs;
GO

-- =========================================================================
-- TẠO 14 BẢNG DỮ LIỆU ĐÃ XỬ LÝ 100% KHÔNG BỊ TRÙNG LẶP CASCADE
-- =========================================================================

-- BẢNG 1: KHÁCH HÀNG (KhachHangs)
CREATE TABLE dbo.KhachHangs (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    MaKH NVARCHAR(50) NOT NULL UNIQUE,
    HoTen NVARCHAR(150) NOT NULL,
    SoDienThoai NVARCHAR(50) NOT NULL UNIQUE,
    Email NVARCHAR(100) NULL,
    DiaChi NVARCHAR(250) NULL,
    Cccd NVARCHAR(50) NULL,
    HangThanhVien NVARCHAR(50) DEFAULT N'Thân thiết',
    DiemTichLuy INT DEFAULT 0,
    TongChiTieu DECIMAL(18,2) DEFAULT 0,
    NgayTao DATETIME DEFAULT GETDATE(),
    GhiChu NVARCHAR(500) NULL
);
GO

-- BẢNG 2: NHÂN VIÊN GARA (NhanViens)
CREATE TABLE dbo.NhanViens (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    MaNV NVARCHAR(50) NOT NULL UNIQUE,
    HoTen NVARCHAR(150) NOT NULL,
    SoDienThoai NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100) NULL,
    ChucVu NVARCHAR(100) NOT NULL,
    ChuyenMon NVARCHAR(150) NULL,
    LuongCoBan DECIMAL(18,2) DEFAULT 10000000,
    TrangThai NVARCHAR(50) DEFAULT N'Đang làm việc'
);
GO

-- BẢNG 3: XE Ô TÔ CỦA KHÁCH (Xes)
CREATE TABLE dbo.Xes (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    BienSoXe NVARCHAR(50) NOT NULL UNIQUE,
    KhachHangId INT NULL FOREIGN KEY REFERENCES dbo.KhachHangs(Id),
    HangXe NVARCHAR(100) NOT NULL,
    DongXe NVARCHAR(100) NOT NULL,
    NamSanXuat INT DEFAULT 2022,
    MauSac NVARCHAR(50) DEFAULT N'Trắng',
    SoKhung NVARCHAR(100) NULL,
    SoMay NVARCHAR(100) NULL,
    DungTichDongCo NVARCHAR(50) DEFAULT N'2.0L',
    SoOdo INT DEFAULT 0,
    MucNhienLieu NVARCHAR(50) DEFAULT N'1/2 bình',
    HoTenChuXe NVARCHAR(150) NOT NULL,
    SoDienThoai NVARCHAR(50) NOT NULL,
    NgayTiepNhan DATETIME DEFAULT GETDATE()
);
GO

-- BẢNG 4: KHOANG SỬA CHỮA / CẦU NÂNG (KhoangSuaChuas)
CREATE TABLE dbo.KhoangSuaChuas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    MaKhoang NVARCHAR(50) NOT NULL UNIQUE,
    TenKhoang NVARCHAR(150) NOT NULL,
    LoaiCauNang NVARCHAR(100) NOT NULL,
    NhanVienPhuTrachId INT NULL FOREIGN KEY REFERENCES dbo.NhanViens(Id),
    TrangThai NVARCHAR(50) DEFAULT N'Trống'
);
GO

-- BẢNG 5: NHÓM DỊCH VỤ (NhomDichVus)
CREATE TABLE dbo.NhomDichVus (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    MaNhom NVARCHAR(50) NOT NULL UNIQUE,
    TenNhom NVARCHAR(150) NOT NULL,
    MoTa NVARCHAR(500) NULL
);
GO

-- BẢNG 6: DANH MỤC DỊCH VỤ CHI TIẾT (DichVus)
CREATE TABLE dbo.DichVus (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    MaDichVu NVARCHAR(50) NOT NULL UNIQUE,
    NhomDichVuId INT NULL FOREIGN KEY REFERENCES dbo.NhomDichVus(Id),
    TenDichVu NVARCHAR(200) NOT NULL,
    NhomDichVu NVARCHAR(100) NOT NULL,
    DonGia DECIMAL(18,2) NOT NULL,
    ThoiGianDuKienPhut INT DEFAULT 60,
    MoTa NVARCHAR(500) NULL
);
GO

-- BẢNG 7: NHÀ CUNG CẤP PHỤ TÙNG (NhaCungCaps)
CREATE TABLE dbo.NhaCungCaps (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    MaNCC NVARCHAR(50) NOT NULL UNIQUE,
    TenNhaCungCap NVARCHAR(200) NOT NULL,
    NguoiLienHe NVARCHAR(100) NULL,
    SoDienThoai NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100) NULL,
    DiaChi NVARCHAR(250) NULL,
    MaSoThue NVARCHAR(50) NULL
);
GO

-- BẢNG 8: DANH MỤC PHÂN LOẠI PHỤ TÙNG (DanhMucPhuTungs)
CREATE TABLE dbo.DanhMucPhuTungs (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    MaDanhMuc NVARCHAR(50) NOT NULL UNIQUE,
    TenDanhMuc NVARCHAR(150) NOT NULL,
    MoTa NVARCHAR(500) NULL
);
GO

-- BẢNG 9: KHO PHỤ TÙNG & VẬT TƯ (KhoPhuTungs)
CREATE TABLE dbo.KhoPhuTungs (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    MaSKU NVARCHAR(50) NOT NULL UNIQUE,
    TenPhuTung NVARCHAR(250) NOT NULL,
    DanhMucId INT NULL FOREIGN KEY REFERENCES dbo.DanhMucPhuTungs(Id),
    DanhMuc NVARCHAR(100) DEFAULT N'Dầu nhớt & Phụ gia',
    NhaCungCapId INT NULL FOREIGN KEY REFERENCES dbo.NhaCungCaps(Id),
    NhaSanXuat NVARCHAR(150) NOT NULL,
    DonViTinh NVARCHAR(50) DEFAULT N'Bộ',
    TonKho INT DEFAULT 0,
    TonKhoToiThieu INT DEFAULT 5,
    DonGiaNhap DECIMAL(18,2) NOT NULL,
    DonGiaBan DECIMAL(18,2) NOT NULL,
    ViTriKeKho NVARCHAR(100) DEFAULT N'Kệ A1',
    TrangThai NVARCHAR(50) DEFAULT N'Dồi dào'
);
GO

-- BẢNG 10: LỊCH HẸN ĐẶT TRỰC TUYẾN (LichHens)
CREATE TABLE dbo.LichHens (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    MaLichHen NVARCHAR(50) NOT NULL UNIQUE,
    KhachHangId INT NULL FOREIGN KEY REFERENCES dbo.KhachHangs(Id),
    HoTen NVARCHAR(150) NULL,
    SoDienThoai NVARCHAR(50) NOT NULL,
    BienSoXe NVARCHAR(50) NOT NULL,
    LoaiXe NVARCHAR(100) NOT NULL,
    GoiDichVu NVARCHAR(200) NOT NULL,
    NgayGioHen DATETIME NOT NULL,
    GhiChu NVARCHAR(500) NULL,
    NhanVienTiepNhanId INT NULL FOREIGN KEY REFERENCES dbo.NhanViens(Id),
    TrangThai NVARCHAR(50) DEFAULT N'Chờ tiếp nhận'
);
GO

-- BẢNG 11: LỆNH SỬA CHỮA / PHIẾU DỊCH VỤ XƯỞNG (LenhSuaChuas)
CREATE TABLE dbo.LenhSuaChuas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    MaLenh NVARCHAR(50) NOT NULL UNIQUE,
    XeId INT NULL FOREIGN KEY REFERENCES dbo.Xes(Id),
    BienSoXe NVARCHAR(50) NOT NULL,
    KhachHangId INT NULL FOREIGN KEY REFERENCES dbo.KhachHangs(Id),
    HangXeDongXe NVARCHAR(150) NOT NULL,
    HoTenChuXe NVARCHAR(150) NOT NULL,
    SoDienThoai NVARCHAR(50) NOT NULL,
    KhoangSuaChuaId INT NULL FOREIGN KEY REFERENCES dbo.KhoangSuaChuas(Id),
    KhoangSuaChua NVARCHAR(100) DEFAULT N'Khoang 1 - Nâng 4 trụ',
    NhanVienCoVanId INT NULL FOREIGN KEY REFERENCES dbo.NhanViens(Id),
    NhanVienKyThuatId INT NULL FOREIGN KEY REFERENCES dbo.NhanViens(Id),
    KyThuatVien NVARCHAR(100) DEFAULT N'Trần Văn Bình',
    HangMucDichVu NVARCHAR(500) NOT NULL,
    SoOdoVao INT DEFAULT 0,
    MucNhienLieu NVARCHAR(50) DEFAULT N'1/2 bình',
    TienDichVu DECIMAL(18,2) DEFAULT 0,
    TienVatTu DECIMAL(18,2) DEFAULT 0,
    TienChietKhau DECIMAL(18,2) DEFAULT 0,
    ThueVAT DECIMAL(18,2) DEFAULT 0,
    TongTien DECIMAL(18,2) NOT NULL,
    NgayTiepNhan DATETIME DEFAULT GETDATE(),
    NgayDuKienXong DATETIME NULL,
    NgayHoanThanh DATETIME NULL,
    TrangThai NVARCHAR(50) DEFAULT N'Đang trong xưởng'
);
GO

-- BẢNG 12: CHI TIẾT DỊCH VỤ CỦA LỆNH (ChiTietLenh_DichVu)
CREATE TABLE dbo.ChiTietLenh_DichVu (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    LenhSuaChuaId INT NOT NULL FOREIGN KEY REFERENCES dbo.LenhSuaChuas(Id) ON DELETE CASCADE,
    DichVuId INT NULL FOREIGN KEY REFERENCES dbo.DichVus(Id),
    TenDichVu NVARCHAR(200) NOT NULL,
    DonGia DECIMAL(18,2) NOT NULL,
    SoLuong INT DEFAULT 1,
    GiamGia DECIMAL(18,2) DEFAULT 0,
    ThanhTien DECIMAL(18,2) NOT NULL,
    NhanVienThucHienId INT NULL FOREIGN KEY REFERENCES dbo.NhanViens(Id),
    TrangThai NVARCHAR(50) DEFAULT N'Đang làm'
);
GO

-- BẢNG 13: CHI TIẾT PHỤ TÙNG XUẤT KHO CHO LỆNH (ChiTietLenh_PhuTung)
CREATE TABLE dbo.ChiTietLenh_PhuTung (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    LenhSuaChuaId INT NOT NULL FOREIGN KEY REFERENCES dbo.LenhSuaChuas(Id) ON DELETE CASCADE,
    PhuTungId INT NULL FOREIGN KEY REFERENCES dbo.KhoPhuTungs(Id),
    MaSKU NVARCHAR(50) NOT NULL,
    TenPhuTung NVARCHAR(250) NOT NULL,
    DonViTinh NVARCHAR(50) DEFAULT N'Bộ',
    SoLuong INT NOT NULL,
    DonGiaBan DECIMAL(18,2) NOT NULL,
    ThanhTien DECIMAL(18,2) NOT NULL
);
GO

-- BẢNG 14: HÓA ĐƠN & LỊCH SỬ THANH TOÁN (HoaDons)
CREATE TABLE dbo.HoaDons (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    MaHoaDon NVARCHAR(50) NOT NULL UNIQUE,
    LenhSuaChuaId INT NOT NULL FOREIGN KEY REFERENCES dbo.LenhSuaChuas(Id),
    KhachHangId INT NULL FOREIGN KEY REFERENCES dbo.KhachHangs(Id),
    NgayLap DATETIME DEFAULT GETDATE(),
    NhanVienThuNganId INT NULL DEFAULT 6 FOREIGN KEY REFERENCES dbo.NhanViens(Id),
    HinhThucThanhToan NVARCHAR(50) DEFAULT N'Chuyển khoản',
    TongTienGoc DECIMAL(18,2) NOT NULL,
    TienGiam DECIMAL(18,2) DEFAULT 0,
    ThueVAT DECIMAL(18,2) DEFAULT 0,
    TongTienDaThu DECIMAL(18,2) NOT NULL,
    TrangThai NVARCHAR(50) DEFAULT N'Đã thanh toán'
);
GO

-- =========================================================================
-- CHÈN DỮ LIỆU MẪU ĐỒNG BỘ 100% CHO CẢ 14 BẢNG
-- =========================================================================

-- 1. Khách hàng
    INSERT INTO dbo.KhachHangs (MaKH, HoTen, SoDienThoai, Email, DiaChi, HangThanhVien, TongChiTieu) VALUES
    (N'KH-001', N'Nguyễn Văn Anh', N'0988123456', N'vananh.nguyen@gmail.com', N'Cầu Giấy, Hà Nội', N'VIP', 45800000),
    (N'KH-002', N'Lê Thị Bích', N'0912888999', N'bichle@yahoo.com', N'Quận 1, TP.HCM', N'Vàng', 18500000),
    (N'KH-003', N'Trần Minh Hoàng', N'0977654321', N'hoangtran@gmail.com', N'Hải Châu, Đà Nẵng', N'Bạc', 8900000),
    (N'KH-004', N'Phạm Tuấn Dũng', N'0903112233', N'tuandung.pham@gmail.com', N'Ba Đình, Hà Nội', N'VIP', 62400000),
    (N'KH-005', N'Hoàng Thu Trang', N'0965998877', N'thutrang@outlook.com', N'Đống Đa, Hà Nội', N'Thân thiết', 3200000),
    (N'KH-006', N'Vũ Đình Trọng', N'0982334455', N'trongvu@gmail.com', N'Thanh Xuân, Hà Nội', N'Bạc', 7500000),
    (N'KH-007', N'Đỗ Hải Nam', N'0915667788', N'hainam.do@gmail.com', N'Quận 7, TP.HCM', N'Vàng', 24900000),
    (N'KH-008', N'Bùi Thanh Tâm', N'0938445566', N'thanhtam@gmail.com', N'Hà Đông, Hà Nội', N'Thân thiết', 1650000);
    GO

    -- 2. Nhân viên
    INSERT INTO dbo.NhanViens (MaNV, HoTen, SoDienThoai, Email, ChucVu, ChuyenMon) VALUES
    (N'NV-001', N'Lê Văn Hải', N'0979488606', N'vanhai.admin@autocare.vn', N'Giám đốc Gara', N'Quản trị xưởng'),
    (N'NV-002', N'Trần Văn Bình', N'0912345001', N'binhtran@autocare.vn', N'Cố vấn dịch vụ', N'Tư vấn kỹ thuật & Tiếp nhận'),
    (N'NV-003', N'Phạm Hoàng Nam', N'0912345002', N'nampham@autocare.vn', N'Kỹ thuật viên máy gầm', N'Đại tu máy gầm Toyota/Mazda'),
    (N'NV-004', N'Nguyễn Kỹ Thuật', N'0912345003', N'thuatnguyen@autocare.vn', N'Kỹ thuật viên điện', N'Điện - Điều hòa & Hộp số'),
    (N'NV-005', N'Lê Văn Detail', N'0912345004', N'detail.le@autocare.vn', N'Kỹ thuật viên Detailing', N'Đánh bóng & Phủ Ceramic'),
    (N'NV-006', N'Đặng Thu Ngân', N'0912345005', N'ngandang@autocare.vn', N'Thu ngân', N'Kế toán & Thu ngân');
    GO

    -- 3. Xe của khách
    INSERT INTO dbo.Xes (BienSoXe, HangXe, DongXe, NamSanXuat, MauSac, SoOdo, MucNhienLieu, HoTenChuXe, SoDienThoai, KhachHangId) VALUES
    (N'30A-123.45', N'Toyota', N'Camry 2.5Q', 2021, N'Đen', 45000, N'1/2 bình', N'Nguyễn Văn Anh', N'0988123456', 1),
    (N'51F-888.99', N'Mazda', N'CX-5 2.0 Premium', 2022, N'Đỏ Soul Red', 30000, N'3/4 bình', N'Lê Thị Bích', N'0912888999', 2),
    (N'43A-061.92', N'Honda', N'CR-V Turbo', 2020, N'Trắng Ngọc', 52000, N'Đầy bình', N'Trần Minh Hoàng', N'0977654321', 3),
    (N'30H-999.88', N'Mercedes-Benz', N'GLC 300 4Matic', 2023, N'Xám Selenite', 18000, N'1/4 bình', N'Phạm Tuấn Dũng', N'0903112233', 4),
    (N'29A-456.78', N'Hyundai', N'SantaFe 2.2D', 2021, N'Xanh Cavansite', 38000, N'1/2 bình', N'Vũ Đình Trọng', N'0982334455', 6),
    (N'51K-777.66', N'VinFast', N'VF8 Plus', 2023, N'Bạc Desat', 15000, N'Đầy bình', N'Đỗ Hải Nam', N'0915667788', 7);
GO

-- 4. Khoang sửa chữa
INSERT INTO dbo.KhoangSuaChuas (MaKhoang, TenKhoang, LoaiCauNang, NhanVienPhuTrachId, TrangThai) VALUES
(N'BAY-01', N'Khoang 1 - Cầu nâng 4 trụ', N'Cầu nâng 4 trụ', 3, N'Đang sửa'),
(N'BAY-02', N'Khoang 2 - Cầu nâng cắt kéo', N'Cầu nâng cắt kéo', 3, N'Đang sửa'),
(N'BAY-03', N'Khoang 3 - Cầu nâng 2 trụ', N'Cầu nâng 2 trụ', 4, N'Đang sửa'),
(N'BAY-04', N'Khoang 4 - Phòng Sơn/Detailing', N'Phòng sơn sấy', 5, N'Đang sửa'),
(N'BAY-05', N'Khoang 5 - Cầu nâng sửa nhanh', N'Cầu nâng 2 trụ', 4, N'Trống'),
(N'BAY-06', N'Khoang 6 - Khoang rửa & Bàn giao', N'Khoang rửa xe', 5, N'Trống');
GO

-- 5. Nhóm dịch vụ
INSERT INTO dbo.NhomDichVus (MaNhom, TenNhom, MoTa) VALUES
(N'GRP-BD', N'Bảo dưỡng định kỳ', N'Các gói bảo dưỡng nhanh, cấp 1, cấp 2, cấp lớn'),
(N'GRP-SC', N'Sửa chữa máy gầm', N'Đại tu động cơ, hộp số, hệ thống treo, thước lái'),
(N'GRP-DIEN', N'Điện & Điều hòa', N'Chẩn đoán điện tử hộp ECU, vệ sinh nội soi điều hòa'),
(N'GRP-CS', N'Chăm sóc xe & Detailing', N'Rửa xe bọt tuyết, đánh bóng sơn, phủ Ceramic 9H');
GO

-- 6. Danh mục Dịch vụ
INSERT INTO dbo.DichVus (MaDichVu, NhomDichVuId, TenDichVu, NhomDichVu, DonGia, ThoiGianDuKienPhut, MoTa) VALUES
(N'DV-RUAXE', 4, N'Rửa xe chi tiết & Hút bụi sàn', N'Chăm sóc xe', 150000, 45, N'Rửa thân xe bọt tuyết, lau kính, hút bụi sàn, dưỡng lốp'),
(N'DV-BDNHANH', 1, N'Bảo dưỡng nhanh cấp 1 & Cấp 2', N'Bảo dưỡng định kỳ', 890000, 60, N'Thay dầu máy, lọc dầu, vệ sinh lọc gió, kiểm tra 30 hạng mục'),
(N'DV-SUACHUA', 2, N'Sửa chữa máy & gầm toàn diện', N'Sửa chữa máy gầm', 8500000, 360, N'Đại tu máy gầm, hạ hộp số, thay roong gioăng, phục hồi hệ thống phanh'),
(N'DV-CERAMIC', 4, N'Đánh bóng & Phủ Ceramic 9H', N'Chăm sóc xe', 3500000, 300, N'Hiệu chỉnh bề mặt sơn 3 bước, phủ 2 lớp Ceramic cao cấp bảo vệ sơn 2 năm');
GO

-- 7. Nhà cung cấp
INSERT INTO dbo.NhaCungCaps (MaNCC, TenNhaCungCap, NguoiLienHe, SoDienThoai, DiaChi) VALUES
(N'NCC-MOBIL', N'Công Ty TNHH Dầu Nhớt ExxonMobil Việt Nam', N'Phạm Hữu Minh', N'02439887766', N'KCN Sài Đồng, Long Biên, Hà Nội'),
(N'NCC-BOSCH', N'Bosch Automotive Aftermarket Vietnam', N'Nguyễn Quang Vinh', N'02838112233', N'Tòa nhà Deutsches Haus, Lê Duẩn, Q1, TP.HCM'),
(N'NCC-BREMBO', N'Nhà Phân Phối Phanh Brembo Chính Hãng', N'Hoàng Đức Thắng', N'0908776655', N'Quận Cầu Giấy, Hà Nội'),
(N'NCC-GS', N'Công Ty TNHH Ắc Quy GS Việt Nam', N'Trần Thị Mai', N'02743756181', N'KCN VSIP 1, Thuận An, Bình Dương');
GO

-- 8. Danh mục phụ tùng
INSERT INTO dbo.DanhMucPhuTungs (MaDanhMuc, TenDanhMuc, MoTa) VALUES
(N'DM-DAU', N'Dầu nhớt', N'Dầu tổng hợp toàn phần, dầu bán tổng hợp, dầu hộp số'),
(N'DM-LOC', N'Lọc ô tô', N'Lọc dầu, lọc gió động cơ, lọc điều hòa, lọc nhiên liệu'),
(N'DM-PHANH', N'Hệ thống phanh', N'Má phanh, đĩa phanh, dầu phanh DOT4'),
(N'DM-LUA', N'Hệ thống đánh lửa', N'Bugi Iridium, bô-bin đánh lửa'),
(N'DM-DIEN', N'Điện & Ắc quy', N'Bình ắc quy khô, ắc quy AGM Start-Stop'),
(N'DM-LOP', N'Lốp xe', N'Lốp xe du lịch và SUV'),
(N'DM-HOACHAT', N'Phụ gia & Hóa chất', N'Nước làm mát, dung dịch vệ sinh kim phun, nước rửa kính');
GO

-- 9. Kho phụ tùng
INSERT INTO dbo.KhoPhuTungs (MaSKU, TenPhuTung, DanhMucId, DanhMuc, NhaCungCapId, NhaSanXuat, TonKho, TonKhoToiThieu, DonGiaNhap, DonGiaBan, DonViTinh, TrangThai) VALUES
(N'OIL-MOBIL-5W30', N'Dầu nhớt Mobil 1 Advanced Full Synthetic 5W-30 (4L)', 1, N'Dầu nhớt', 1, N'Mobil (USA)', 48, 10, 650000, 890000, N'Can 4L', N'Dồi dào'),
(N'OIL-CASTROL-5W40', N'Dầu nhớt Castrol Magnatec Stop-Start 5W-40 (4L)', 1, N'Dầu nhớt', 1, N'Castrol (UK)', 35, 10, 580000, 780000, N'Can 4L', N'Dồi dào'),
(N'FLT-BOSCH-TY01', N'Lọc dầu nhớt động cơ Toyota/Lexus chính hãng', 2, N'Lọc ô tô', 2, N'Bosch (Đức)', 80, 15, 95000, 160000, N'Cái', N'Dồi dào'),
(N'FLT-HYU-AIR', N'Lọc gió động cơ Hyundai SantaFe / Tucson', 2, N'Lọc ô tô', 2, N'Mobis (Hàn Quốc)', 25, 8, 140000, 240000, N'Cái', N'Dồi dào'),
(N'PAD-BREMBO-FR', N'Má phanh trước Ceramic Brembo cao cấp', 3, N'Hệ thống phanh', 3, N'Brembo (Italy)', 3, 5, 1200000, 1650000, N'Bộ', N'Sắp hết hàng'),
(N'PAD-AKEBONO-RR', N'Má phanh sau Akebono Japan', 3, N'Hệ thống phanh', 3, N'Akebono (Nhật Bản)', 14, 5, 850000, 1200000, N'Bộ', N'Dồi dào'),
(N'SPK-NGK-IRIDIUM', N'Bugi Iridium cao cấp chân dài (Hộp 4 cái)', 4, N'Hệ thống đánh lửa', 2, N'NGK (Nhật Bản)', 2, 5, 680000, 960000, N'Hộp 4 cái', N'Sắp hết hàng'),
(N'BAT-GS-65AH', N'Ắc quy khô miễn bảo dưỡng GS MF 65Ah', 5, N'Điện & Ắc quy', 4, N'GS Battery (Việt Nam)', 12, 4, 1350000, 1750000, N'Bình', N'Dồi dào'),
(N'BAT-VAR-70AH', N'Ắc quy AGM Varta Silver Dynamic 70Ah Start-Stop', 5, N'Điện & Ắc quy', 2, N'Varta (Đức)', 6, 3, 2600000, 3300000, N'Bình', N'Dồi dào'),
(N'TIRE-MICH-225', N'Lốp Michelin Primacy 4 (225/55R18)', 6, N'Lốp xe', 2, N'Michelin (Pháp)', 16, 4, 2800000, 3450000, N'Lốp', N'Dồi dào'),
(N'WIP-BOSCH-AERO', N'Gạt mưa Silicon thân mềm Bosch Aerotwin (Cặp 24-18")', 7, N'Ngoại thất', 2, N'Bosch (Đức)', 22, 6, 290000, 420000, N'Cặp', N'Dồi dào'),
(N'COOL-PRESTONE', N'Nước làm mát két nước Prestone Command (4L)', 7, N'Phụ gia & Hóa chất', 1, N'Prestone (USA)', 18, 5, 190000, 280000, N'Can 4L', N'Dồi dào'),
(N'ATF-MOTUL-VI', N'Dầu hộp số tự động Motul ATF VI (1L)', 1, N'Dầu nhớt', 1, N'Motul (Pháp)', 4, 8, 220000, 310000, N'Chai 1L', N'Sắp hết hàng');
GO

-- 10. Lịch hẹn
INSERT INTO dbo.LichHens (MaLichHen, KhachHangId, HoTen, SoDienThoai, BienSoXe, LoaiXe, GoiDichVu, NgayGioHen, GhiChu, TrangThai) VALUES
(N'LH-2026-001', 1, N'Nguyễn Văn Anh', N'0988123456', N'30A-123.45', N'Sedan 4-5 chỗ', N'Bảo dưỡng nhanh (890.000đ)', DATEADD(hour, 2, GETDATE()), N'Khách hẹn làm nhanh trước 11h', N'Đã xác nhận'),
(N'LH-2026-002', 2, N'Lê Thị Bích', N'0912888999', N'51F-888.99', N'Crossover 5 chỗ', N'Rửa xe (150.000đ)', DATEADD(hour, 4, GETDATE()), N'Yêu cầu hút bụi kỹ hàng ghế sau', N'Đã xác nhận'),
(N'LH-2026-003', 3, N'Trần Minh Hoàng', N'0977654321', N'43A-061.92', N'SUV 7 chỗ', N'Sửa chữa toàn diện (Từ 8.500.000đ)', DATEADD(day, 1, GETDATE()), N'Kiểm tra tiếng kêu lục cục gầm trước', N'Chờ tiếp nhận'),
(N'LH-2026-004', 4, N'Phạm Tuấn Dũng', N'0903112233', N'30H-999.88', N'SUV 7 chỗ', N'Đánh bóng Ceramic (3.500.000đ)', DATEADD(day, 2, GETDATE()), N'Phủ ceramic toàn thân xe', N'Chờ tiếp nhận');
GO

-- 11. Lệnh sửa chữa
INSERT INTO dbo.LenhSuaChuas (MaLenh, XeId, BienSoXe, KhachHangId, HangXeDongXe, HoTenChuXe, SoDienThoai, KhoangSuaChuaId, KhoangSuaChua, NhanVienCoVanId, NhanVienKyThuatId, KyThuatVien, HangMucDichVu, SoOdoVao, TienDichVu, TienVatTu, ThueVAT, TongTien, TrangThai) VALUES
(N'LSC-2026-001', 1, N'30A-123.45', 1, N'Toyota Camry 2.5Q', N'Nguyễn Văn Anh', N'0988123456', 1, N'Khoang 1 - Cầu nâng 4 trụ', 2, 3, N'Trần Văn Bình', N'Bảo dưỡng cấp 40,000km + Thay dầu Mobil 5W30 + Lọc nhớt Bosch', 45000, 450000, 1050000, 120000, 1620000, N'Đang trong xưởng'),
(N'LSC-2026-002', 2, N'51F-888.99', 2, N'Mazda CX-5', N'Lê Thị Bích', N'0912888999', 2, N'Khoang 2 - Cầu nâng cắt kéo', 2, 3, N'Phạm Hoàng Nam', N'Thay má phanh trước Brembo + Tiện láng đĩa phanh', 30000, 350000, 1650000, 160000, 2160000, N'Đang trong xưởng'),
(N'LSC-2026-003', 3, N'43A-061.92', 3, N'Honda CR-V Turbo', N'Trần Minh Hoàng', N'0977654321', 3, N'Khoang 3 - Cầu nâng 2 trụ', 2, 4, N'Nguyễn Kỹ Thuật', N'Đại tu hệ thống lái & Phục hồi thước lái điện', 52000, 3500000, 4200000, 616000, 8316000, N'Đợi vật tư'),
(N'LSC-2026-004', 4, N'30H-999.88', 4, N'Mercedes GLC 300', N'Phạm Tuấn Dũng', N'0903112233', 4, N'Khoang 4 - Phòng Sơn/Detailing', 2, 5, N'Lê Văn Detail', N'Hiệu chỉnh bề mặt sơn 3 bước & Phủ Ceramic 9H cao cấp', 18000, 3500000, 0, 280000, 3780000, N'Đang trong xưởng');
GO

-- 12. Chi tiết Dịch vụ của lệnh sửa chữa
INSERT INTO dbo.ChiTietLenh_DichVu (LenhSuaChuaId, DichVuId, TenDichVu, DonGia, SoLuong, ThanhTien, NhanVienThucHienId) VALUES
(1, 2, N'Công bảo dưỡng định kỳ 40.000km', 450000, 1, 450000, 3),
(2, 3, N'Công thay má phanh & bảo dưỡng cụm phanh', 350000, 1, 350000, 3),
(3, 3, N'Công hạ thước lái & phục hồi trợ lực lái điện', 3500000, 1, 3500000, 4),
(4, 4, N'Gói hiệu chỉnh sơn 3 bước & Phủ Ceramic 9H', 3500000, 1, 3500000, 5);
GO

-- 13. Chi tiết Phụ tùng xuất kho cho lệnh
INSERT INTO dbo.ChiTietLenh_PhuTung (LenhSuaChuaId, PhuTungId, MaSKU, TenPhuTung, DonViTinh, SoLuong, DonGiaBan, ThanhTien) VALUES
(1, 1, N'OIL-MOBIL-5W30', N'Dầu nhớt Mobil 1 Advanced Full Synthetic 5W-30 (4L)', N'Can 4L', 1, 890000, 890000),
(1, 3, N'FLT-BOSCH-TY01', N'Lọc dầu nhớt động cơ Toyota/Lexus chính hãng', N'Cái', 1, 160000, 160000),
(2, 5, N'PAD-BREMBO-FR', N'Má phanh trước Ceramic Brembo cao cấp', N'Bộ', 1, 1650000, 1650000),
(3, 6, N'PAD-AKEBONO-RR', N'Bộ thước lái điện & Ro-tuyn cân bằng', N'Bộ', 1, 4200000, 4200000);
GO

-- 14. Hóa đơn thanh toán
INSERT INTO dbo.HoaDons (MaHoaDon, LenhSuaChuaId, KhachHangId, NgayLap, NhanVienThuNganId, HinhThucThanhToan, TongTienGoc, ThueVAT, TongTienDaThu) VALUES
(N'HD-2026-001', 1, 1, GETDATE(), 6, N'Chuyển khoản VietQR', 1500000, 120000, 1620000),
(N'HD-2026-002', 2, 2, GETDATE(), 6, N'Thẻ tín dụng Visa/Master', 2000000, 160000, 2160000);
GO
