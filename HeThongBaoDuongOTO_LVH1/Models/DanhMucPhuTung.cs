namespace HeThongBaoDuongOTO_LVH1.Models
{
    public class DanhMucPhuTung
    {
        public int Id { get; set; }
        public string MaDanhMuc { get; set; } = string.Empty;
        public string TenDanhMuc { get; set; } = string.Empty;
        public string? MoTa { get; set; }
    }
}
