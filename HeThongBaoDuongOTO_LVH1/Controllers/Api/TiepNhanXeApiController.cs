using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HeThongBaoDuongOTO_LVH1.Data;
using HeThongBaoDuongOTO_LVH1.Models;

namespace HeThongBaoDuongOTO_LVH1.Controllers.Api
{
    [ApiController]
    [Route("api/TiepNhanXe")]
    public class TiepNhanXeApiController : ControllerBase
    {
        private readonly QuanLiGaraDbContext _context;

        public TiepNhanXeApiController(QuanLiGaraDbContext context)
        {
            _context = context;
        }

        // 1. GET: api/TiepNhanXe và alias /api/xe
        [HttpGet]
        [HttpGet("/api/xe")]
        public async Task<ActionResult<IEnumerable<Xe>>> LayDanhSachXe()
        {
            return await _context.Xes.OrderByDescending(x => x.Id).ToListAsync();
        }

        // 2. POST: api/TiepNhanXe
        [HttpPost]
        public async Task<IActionResult> TiepNhanXeMoi([FromBody] TiepNhanXeDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.BienSoXe) || string.IsNullOrWhiteSpace(dto.HoTenChuXe))
            {
                return BadRequest("Biển số xe và Họ tên chủ xe không được để trống!");
            }

            var khachHang = await _context.KhachHangs.FirstOrDefaultAsync(k => k.SoDienThoai == dto.SoDienThoai);
            if (khachHang == null)
            {
                khachHang = new KhachHang
                {
                    MaKH = "KH-" + new Random().Next(100, 999),
                    HoTen = dto.HoTenChuXe,
                    SoDienThoai = dto.SoDienThoai,
                    DiaChi = "Hà Nội",
                    HangThanhVien = "Mới",
                    TongChiTieu = dto.TongTien,
                    NgayTao = DateTime.Now
                };
                _context.KhachHangs.Add(khachHang);
                await _context.SaveChangesAsync();
            }
            else
            {
                khachHang.TongChiTieu += dto.TongTien;
                await _context.SaveChangesAsync();
            }

            var xe = await _context.Xes.FirstOrDefaultAsync(x => x.BienSoXe == dto.BienSoXe);
            if (xe == null)
            {
                xe = new Xe
                {
                    BienSoXe = dto.BienSoXe,
                    HangXe = dto.HangXe,
                    DongXe = dto.DongXe,
                    SoOdo = dto.SoOdo,
                    MucNhienLieu = dto.MucNhienLieu,
                    HoTenChuXe = dto.HoTenChuXe,
                    SoDienThoai = dto.SoDienThoai,
                    KhachHangId = khachHang.Id,
                    NgayTiepNhan = DateTime.Now
                };
                _context.Xes.Add(xe);
                await _context.SaveChangesAsync();
            }
            else
            {
                xe.KhachHangId = khachHang.Id;
                xe.SoOdo = dto.SoOdo;
                xe.MucNhienLieu = dto.MucNhienLieu;
                xe.HoTenChuXe = dto.HoTenChuXe;
                xe.SoDienThoai = dto.SoDienThoai;
                await _context.SaveChangesAsync();
            }

            int? khoangId = null;
            if (!string.IsNullOrEmpty(dto.KhoangSuaChua))
            {
                var khoang = await _context.KhoangSuaChuas.FirstOrDefaultAsync(k =>
                    k.TenKhoang.Contains(dto.KhoangSuaChua) || dto.KhoangSuaChua.Contains(k.TenKhoang));
                if (khoang != null) khoangId = khoang.Id;
            }
            if (khoangId == null) khoangId = 1;

            var coVan = await _context.NhanViens.FirstOrDefaultAsync(n => n.ChucVu.Contains("Cố vấn") || n.MaNV == "NV-002");
            int? coVanId = coVan?.Id ?? 2;

            var ktv = await _context.NhanViens.FirstOrDefaultAsync(n => n.ChucVu.Contains("Kỹ thuật") || n.MaNV == "NV-003");
            int? ktvId = ktv?.Id ?? 3;
            string tenKtv = ktv?.HoTen ?? "Trần Văn Bình";

            var lenh = new LenhSuaChua
            {
                MaLenh = "LSC-2026-" + new Random().Next(100, 999),
                XeId = xe.Id,
                BienSoXe = dto.BienSoXe,
                KhachHangId = khachHang.Id,
                HangXeDongXe = $"{dto.HangXe} {dto.DongXe}".Trim(),
                HoTenChuXe = dto.HoTenChuXe,
                SoDienThoai = dto.SoDienThoai,
                KhoangSuaChuaId = khoangId,
                KhoangSuaChua = dto.KhoangSuaChua ?? "Khoang 1 - Cầu nâng 4 trụ",
                NhanVienCoVanId = coVanId,
                NhanVienKyThuatId = ktvId,
                KyThuatVien = tenKtv,
                HangMucDichVu = string.IsNullOrWhiteSpace(dto.HangMucDichVu) ? "Bảo dưỡng & Kiểm tra định kỳ" : dto.HangMucDichVu,
                SoOdoVao = dto.SoOdo,
                MucNhienLieu = dto.MucNhienLieu,
                TienDichVu = dto.TienDichVu,
                TienVatTu = dto.TienVatTu,
                TienChietKhau = 0,
                ThueVAT = dto.ThueVAT,
                TongTien = dto.TongTien,
                NgayTiepNhan = DateTime.Now,
                TrangThai = "Đang trong xưởng"
            };
            _context.LenhSuaChuas.Add(lenh);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                thongBao = "Tiếp nhận xe và tạo lệnh sửa chữa thành công!",
                maLenh = lenh.MaLenh,
                xe = xe,
                lenh = lenh
            });
        }

        // 3. DELETE: api/TiepNhanXe/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> XoaXe(int id)
        {
            var xe = await _context.Xes.FindAsync(id);
            if (xe == null)
            {
                return NotFound("Không tìm thấy xe!");
            }

            _context.Xes.Remove(xe);
            await _context.SaveChangesAsync();
            return Ok(new { thongBao = "Đã xóa xe khỏi danh sách tiếp nhận!" });
        }
    }
}
