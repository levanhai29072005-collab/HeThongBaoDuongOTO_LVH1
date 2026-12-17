namespace HeThongBaoDuongOTO_LVH1.Models
{
    public class DangNhapRequest
    {
        public string TaiKhoan { get; set; } = string.Empty;
        public string? MatKhau { get; set; }
        public string VaiTro { get; set; } = "KhachHang";
    }

    public class TiepNhanXeDto
    {
        public string BienSoXe { get; set; } = string.Empty;
        public string HangXe { get; set; } = string.Empty;
        public string DongXe { get; set; } = string.Empty;
        public int SoOdo { get; set; }
        public string MucNhienLieu { get; set; } = "1/2 bình";
        public string HoTenChuXe { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;
        public string? KhoangSuaChua { get; set; } = "Khoang 1";
        public string? HangMucDichVu { get; set; }
        public decimal TienDichVu { get; set; }
        public decimal TienVatTu { get; set; }
        public decimal ThueVAT { get; set; }
        public decimal TongTien { get; set; }
    }

    public class CapNhatTrangThaiDto
    {
        public string TrangThai { get; set; } = "Đang trong xưởng";
    }

    public class XPathRequest
    {
        public string BienSoXe { get; set; } = string.Empty;
        public string BieuThucXPath { get; set; } = string.Empty;
    }
}
