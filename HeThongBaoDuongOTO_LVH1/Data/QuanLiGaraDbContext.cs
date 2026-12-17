using Microsoft.EntityFrameworkCore;
using HeThongBaoDuongOTO_LVH1.Models;

namespace HeThongBaoDuongOTO_LVH1.Data
{
    public class QuanLiGaraDbContext : DbContext
    {
        public QuanLiGaraDbContext(DbContextOptions<QuanLiGaraDbContext> options) : base(options)
        {
        }

        public DbSet<KhachHang> KhachHangs { get; set; }
        public DbSet<NhanVien> NhanViens { get; set; }
        public DbSet<Xe> Xes { get; set; }
        public DbSet<KhoangSuaChua> KhoangSuaChuas { get; set; }
        public DbSet<NhomDichVu> NhomDichVus { get; set; }
        public DbSet<DichVu> DichVus { get; set; }
        public DbSet<NhaCungCap> NhaCungCaps { get; set; }
        public DbSet<DanhMucPhuTung> DanhMucPhuTungs { get; set; }
        public DbSet<KhoPhuTung> KhoPhuTungs { get; set; }
        public DbSet<LichHen> LichHens { get; set; }
        public DbSet<LenhSuaChua> LenhSuaChuas { get; set; }
        public DbSet<HoaDon> HoaDons { get; set; }
    }
}
