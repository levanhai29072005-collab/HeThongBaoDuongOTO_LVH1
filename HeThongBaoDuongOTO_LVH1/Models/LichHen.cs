namespace HeThongBaoDuongOTO_LVH1.Models
{
    public class LichHen
    {
        public int Id { get; set; }
        public string MaLichHen { get; set; } = "LH-2026-" + new Random().Next(100, 999);
        public int? KhachHangId { get; set; }
        public string? HoTen { get; set; }
        public string SoDienThoai { get; set; } = string.Empty;
        public string BienSoXe { get; set; } = string.Empty;
        public string LoaiXe { get; set; } = string.Empty;
        public string GoiDichVu { get; set; } = string.Empty;
        public DateTime NgayGioHen { get; set; } = DateTime.Now;
        public string? GhiChu { get; set; }
        public int? NhanVienTiepNhanId { get; set; }
        public string TrangThai { get; set; } = "Chờ tiếp nhận";
    }
}
