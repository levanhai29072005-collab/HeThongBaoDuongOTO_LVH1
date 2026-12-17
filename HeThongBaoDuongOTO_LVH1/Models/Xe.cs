using System;

namespace HeThongBaoDuongOTO_LVH1.Models
{
    public class Xe
    {
        public int Id { get; set; }
        public string BienSoXe { get; set; } = string.Empty;
        public int? KhachHangId { get; set; }
        public string HangXe { get; set; } = string.Empty;
        public string DongXe { get; set; } = string.Empty;
        public int NamSanXuat { get; set; } = 2022;
        public string MauSac { get; set; } = "Trắng";
        public string? SoKhung { get; set; }
        public string? SoMay { get; set; }
        public string DungTichDongCo { get; set; } = "2.0L";
        public int SoOdo { get; set; }
        public string MucNhienLieu { get; set; } = "1/2 bình";
        public string HoTenChuXe { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;
        public DateTime? NgayTiepNhan { get; set; } = DateTime.Now;
    }
}
