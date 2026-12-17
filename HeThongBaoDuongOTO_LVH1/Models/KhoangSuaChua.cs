namespace HeThongBaoDuongOTO_LVH1.Models
{
    public class KhoangSuaChua
    {
        public int Id { get; set; }
        public string MaKhoang { get; set; } = string.Empty;
        public string TenKhoang { get; set; } = string.Empty;
        public string LoaiCauNang { get; set; } = "Cầu nâng 2 trụ";
        public int? NhanVienPhuTrachId { get; set; }
        public string TrangThai { get; set; } = "Trống";
    }
}
