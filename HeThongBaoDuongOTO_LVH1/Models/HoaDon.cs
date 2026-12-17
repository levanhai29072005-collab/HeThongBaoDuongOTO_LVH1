namespace HeThongBaoDuongOTO_LVH1.Models
{
    public class HoaDon
    {
        public int Id { get; set; }
        public string MaHoaDon { get; set; } = string.Empty;
        public int LenhSuaChuaId { get; set; }
        public int? KhachHangId { get; set; }
        public DateTime NgayLap { get; set; } = DateTime.Now;
        public int? NhanVienThuNganId { get; set; } = 6;
        public string HinhThucThanhToan { get; set; } = "Chuyển khoản";
        public decimal TongTienGoc { get; set; }
        public decimal TienGiam { get; set; } = 0;
        public decimal ThueVAT { get; set; } = 0;
        public decimal TongTienDaThu { get; set; }
        public string TrangThai { get; set; } = "Đã thanh toán";
    }
}
