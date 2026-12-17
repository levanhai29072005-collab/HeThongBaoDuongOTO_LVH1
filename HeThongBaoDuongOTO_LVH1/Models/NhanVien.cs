namespace HeThongBaoDuongOTO_LVH1.Models
{
    public class NhanVien
    {
        public int Id { get; set; }
        public string MaNV { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string ChucVu { get; set; } = "Kỹ thuật viên";
        public string? ChuyenMon { get; set; }
        public decimal LuongCoBan { get; set; } = 10000000;
        public string TrangThai { get; set; } = "Đang làm việc";
    }
}
