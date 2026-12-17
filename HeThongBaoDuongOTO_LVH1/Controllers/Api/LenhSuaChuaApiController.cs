using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HeThongBaoDuongOTO_LVH1.Data;
using HeThongBaoDuongOTO_LVH1.Models;

namespace HeThongBaoDuongOTO_LVH1.Controllers.Api
{
    [ApiController]
    [Route("api/LenhSuaChua")]
    public class LenhSuaChuaApiController : ControllerBase
    {
        private readonly QuanLiGaraDbContext _context;

        public LenhSuaChuaApiController(QuanLiGaraDbContext context)
        {
            _context = context;
        }

        // 1. GET: api/LenhSuaChua
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LenhSuaChua>>> LayDanhSachLenh()
        {
            return await _context.LenhSuaChuas.OrderByDescending(l => l.Id).ToListAsync();
        }

        // 2. POST: api/LenhSuaChua
        [HttpPost]
        public async Task<ActionResult<LenhSuaChua>> TaoLenhSuaChua([FromBody] LenhSuaChua lenh)
        {
            // Reset khóa chính và tự sinh mã hợp lệ nếu gửi từ mẫu Swagger mặc định
            lenh.Id = 0;
            if (string.IsNullOrWhiteSpace(lenh.MaLenh) || lenh.MaLenh == "string"
                || await _context.LenhSuaChuas.AnyAsync(l => l.MaLenh == lenh.MaLenh))
            {
                lenh.MaLenh = $"LSC-2026-{Random.Shared.Next(1000, 9999)}";
            }

            lenh.NgayTiepNhan = DateTime.Now;
            if (lenh.NgayDuKienXong.HasValue && lenh.NgayDuKienXong.Value.Year < 1753) lenh.NgayDuKienXong = null;
            if (lenh.NgayHoanThanh.HasValue && lenh.NgayHoanThanh.Value.Year < 1753) lenh.NgayHoanThanh = null;
            lenh.TrangThai = "Đang trong xưởng";

            // Chuẩn hóa các khóa ngoại: tránh lỗi SQL Foreign Key khi Swagger truyền giá trị 0
            if (lenh.KhachHangId <= 0 || (lenh.KhachHangId.HasValue && !await _context.KhachHangs.AnyAsync(k => k.Id == lenh.KhachHangId.Value)))
            {
                lenh.KhachHangId = null;
            }
            if (!lenh.KhachHangId.HasValue && !string.IsNullOrWhiteSpace(lenh.SoDienThoai))
            {
                var kh = await _context.KhachHangs.FirstOrDefaultAsync(k => k.SoDienThoai == lenh.SoDienThoai);
                if (kh != null) lenh.KhachHangId = kh.Id;
            }

            if (lenh.XeId <= 0 || (lenh.XeId.HasValue && !await _context.Xes.AnyAsync(x => x.Id == lenh.XeId.Value)))
            {
                lenh.XeId = null;
            }
            if (!lenh.XeId.HasValue && !string.IsNullOrWhiteSpace(lenh.BienSoXe))
            {
                var xe = await _context.Xes.FirstOrDefaultAsync(x => x.BienSoXe == lenh.BienSoXe);
                if (xe != null) lenh.XeId = xe.Id;
            }

            if (lenh.KhoangSuaChuaId <= 0 || (lenh.KhoangSuaChuaId.HasValue && !await _context.KhoangSuaChuas.AnyAsync(k => k.Id == lenh.KhoangSuaChuaId.Value)))
            {
                lenh.KhoangSuaChuaId = null;
            }
            if (!lenh.KhoangSuaChuaId.HasValue && !string.IsNullOrWhiteSpace(lenh.KhoangSuaChua))
            {
                var khoang = await _context.KhoangSuaChuas.FirstOrDefaultAsync(k =>
                    k.TenKhoang.Contains(lenh.KhoangSuaChua) || lenh.KhoangSuaChua.Contains(k.TenKhoang));
                if (khoang != null) lenh.KhoangSuaChuaId = khoang.Id;
            }

            if (lenh.NhanVienCoVanId <= 0 || (lenh.NhanVienCoVanId.HasValue && !await _context.NhanViens.AnyAsync(n => n.Id == lenh.NhanVienCoVanId.Value)))
            {
                lenh.NhanVienCoVanId = null;
            }
            if (lenh.NhanVienKyThuatId <= 0 || (lenh.NhanVienKyThuatId.HasValue && !await _context.NhanViens.AnyAsync(n => n.Id == lenh.NhanVienKyThuatId.Value)))
            {
                lenh.NhanVienKyThuatId = null;
            }

            _context.LenhSuaChuas.Add(lenh);
            await _context.SaveChangesAsync();

            return Ok(new { thongBao = "Tạo lệnh sửa chữa thành công!", duLieu = lenh });
        }

        // 3. POST: api/LenhSuaChua/{id}/xuat-xuong
        [HttpPost("{id}/xuat-xuong")]
        public async Task<IActionResult> XuatXuong(int id)
        {
            var lenh = await _context.LenhSuaChuas.FindAsync(id);
            if (lenh == null)
            {
                return NotFound(new { thongBao = "Không tìm thấy lệnh sửa chữa!" });
            }

            lenh.TrangThai = "Đã xuất xưởng";
            lenh.NgayHoanThanh = DateTime.Now;

            var khach = await _context.KhachHangs.FirstOrDefaultAsync(k => k.SoDienThoai == lenh.SoDienThoai);
            if (khach != null)
            {
                khach.TongChiTieu += lenh.TongTien;
                if (khach.TongChiTieu >= 50000000) khach.HangThanhVien = "VIP Kim Cương";
                else if (khach.TongChiTieu >= 20000000) khach.HangThanhVien = "Vàng";
                else if (khach.TongChiTieu >= 5000000) khach.HangThanhVien = "Bạc";
            }

            var maHd = $"HD-{lenh.MaLenh}";
            var hoaDon = await _context.HoaDons.FirstOrDefaultAsync(h => h.LenhSuaChuaId == lenh.Id || h.MaHoaDon == maHd);
            if (hoaDon == null)
            {
                hoaDon = new HoaDon
                {
                    MaHoaDon = maHd,
                    LenhSuaChuaId = lenh.Id,
                    KhachHangId = khach?.Id,
                    NgayLap = DateTime.Now,
                    NhanVienThuNganId = 6,
                    HinhThucThanhToan = "Chuyển khoản / Tiền mặt",
                    TongTienGoc = lenh.TongTien - lenh.ThueVAT,
                    TienGiam = 0,
                    ThueVAT = lenh.ThueVAT,
                    TongTienDaThu = lenh.TongTien,
                    TrangThai = "Đã thanh toán"
                };
                _context.HoaDons.Add(hoaDon);
            }
            else
            {
                hoaDon.TrangThai = "Đã thanh toán";
                hoaDon.TongTienDaThu = lenh.TongTien;
                hoaDon.NgayLap = DateTime.Now;
                hoaDon.NhanVienThuNganId = hoaDon.NhanVienThuNganId ?? 6;
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                thongBao = $"Đã xuất xưởng xe {lenh.BienSoXe}, thu tiền {lenh.TongTien:N0}đ và ghi nhận doanh thu thành công!",
                duLieu = lenh,
                hoaDon = hoaDon
            });
        }

        // 4. PUT: api/LenhSuaChua/{id}/TrangThai
        [HttpPut("{id}/TrangThai")]
        public async Task<IActionResult> CapNhatTrangThai(int id, [FromBody] CapNhatTrangThaiDto dto)
        {
            var lenh = await _context.LenhSuaChuas.FindAsync(id);
            if (lenh == null)
            {
                return NotFound("Không tìm thấy lệnh sửa chữa!");
            }

            lenh.TrangThai = dto.TrangThai;
            if (dto.TrangThai == "Đã xuất xưởng")
            {
                lenh.NgayHoanThanh = DateTime.Now;
            }

            await _context.SaveChangesAsync();
            return Ok(new { thongBao = $"Đã chuyển trạng thái lệnh sang: {dto.TrangThai}", duLieu = lenh });
        }

        // 5. DELETE: api/LenhSuaChua/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> XuatXuongHoacXoa(int id)
        {
            var lenh = await _context.LenhSuaChuas.FindAsync(id);
            if (lenh == null)
            {
                return NotFound("Không tìm thấy lệnh sửa chữa!");
            }

            return await XuatXuong(id);
        }
    }
}
