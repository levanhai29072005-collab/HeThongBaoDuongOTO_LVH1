namespace HeThongBaoDuongOTO_LVH1.Models
{
    public class LenhSuaChua
    {
        public int Id { get; set; }
        public string MaLenh { get; set; } = string.Empty;
        public int? XeId { get; set; }
        public string BienSoXe { get; set; } = string.Empty;
        public int? KhachHangId { get; set; }
        public string HangXeDongXe { get; set; } = string.Empty;
        public string HoTenChuXe { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;
        public int? KhoangSuaChuaId { get; set; }
        public string KhoangSuaChua { get; set; } = "Khoang 1 - Cầu nâng 4 trụ";
        public int? NhanVienCoVanId { get; set; }
        public int? NhanVienKyThuatId { get; set; }
        public string KyThuatVien { get; set; } = "Trần Văn Bình";
        public string HangMucDichVu { get; set; } = string.Empty;
        public int? SoOdoVao { get; set; }
        public string? MucNhienLieu { get; set; }
        public decimal TienDichVu { get; set; }
        public decimal TienVatTu { get; set; }
        public decimal? TienChietKhau { get; set; }
        public decimal ThueVAT { get; set; }
        public decimal TongTien { get; set; }
        public DateTime NgayTiepNhan { get; set; } = DateTime.Now;
        public DateTime? NgayDuKienXong { get; set; }
        public DateTime? NgayHoanThanh { get; set; }
        public string TrangThai { get; set; } = "Đang trong xưởng";
    }
}
