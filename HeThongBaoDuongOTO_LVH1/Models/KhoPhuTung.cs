namespace HeThongBaoDuongOTO_LVH1.Models
{
    public class KhoPhuTung
    {
        public int Id { get; set; }
        public string MaSKU { get; set; } = string.Empty;
        public string TenPhuTung { get; set; } = string.Empty;
        public string DanhMuc { get; set; } = "Dầu nhớt & Phụ gia";
        public string NhaSanXuat { get; set; } = string.Empty;
        public int TonKho { get; set; }
        public int TonKhoToiThieu { get; set; } = 5;
        public decimal DonGiaNhap { get; set; }
        public decimal DonGiaBan { get; set; }
        public string DonViTinh { get; set; } = "Bộ";
        public string TrangThai { get; set; } = "Dồi dào";
    }
}
