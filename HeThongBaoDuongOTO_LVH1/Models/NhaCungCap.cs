namespace HeThongBaoDuongOTO_LVH1.Models
{
    public class NhaCungCap
    {
        public int Id { get; set; }
        public string MaNCC { get; set; } = string.Empty;
        public string TenNhaCungCap { get; set; } = string.Empty;
        public string? NguoiLienHe { get; set; }
        public string SoDienThoai { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? DiaChi { get; set; }
        public string? MaSoThue { get; set; }
    }
}
