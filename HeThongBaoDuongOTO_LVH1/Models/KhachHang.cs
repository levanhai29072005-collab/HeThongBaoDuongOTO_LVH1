namespace HeThongBaoDuongOTO_LVH1.Models
{
    public class KhachHang
    {
        public int Id { get; set; }
        public string MaKH { get; set; } = "KH-" + new Random().Next(100, 999);
        public string HoTen { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? DiaChi { get; set; }
        public string HangThanhVien { get; set; } = "Thân thiết";
        public decimal TongChiTieu { get; set; } = 0;
        public DateTime NgayTao { get; set; } = DateTime.Now;
    }
}
