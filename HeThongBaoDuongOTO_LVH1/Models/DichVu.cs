namespace HeThongBaoDuongOTO_LVH1.Models
{
    public class DichVu
    {
        public int Id { get; set; }
        public string MaDichVu { get; set; } = string.Empty;
        public string TenDichVu { get; set; } = string.Empty;
        public string NhomDichVu { get; set; } = string.Empty;
        public decimal DonGia { get; set; }
        public int ThoiGianPhut { get; set; } = 60;
        public string? MoTa { get; set; }
    }
}
