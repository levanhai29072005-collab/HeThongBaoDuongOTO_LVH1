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
            if (string.IsNullOrWhiteSpace(lenh.MaLenh))
            {
                lenh.MaLenh = "LSC-2026-" + new Random().Next(100, 999);
            }
            lenh.NgayTiepNhan = DateTime.Now;
            lenh.TrangThai = "Đang trong xưởng";

            if (!lenh.KhachHangId.HasValue && !string.IsNullOrWhiteSpace(lenh.SoDienThoai))
            {
                var kh = await _context.KhachHangs.FirstOrDefaultAsync(k => k.SoDienThoai == lenh.SoDienThoai);
                if (kh != null) lenh.KhachHangId = kh.Id;
            }

            if (!lenh.XeId.HasValue && !string.IsNullOrWhiteSpace(lenh.BienSoXe))
            {
                var xe = await _context.Xes.FirstOrDefaultAsync(x => x.BienSoXe == lenh.BienSoXe);
                if (xe != null) lenh.XeId = xe.Id;
            }

            if (!lenh.KhoangSuaChuaId.HasValue && !string.IsNullOrWhiteSpace(lenh.KhoangSuaChua))
            {
                var khoang = await _context.KhoangSuaChuas.FirstOrDefaultAsync(k =>
                    k.TenKhoang.Contains(lenh.KhoangSuaChua) || lenh.KhoangSuaChua.Contains(k.TenKhoang));
                if (khoang != null) lenh.KhoangSuaChuaId = khoang.Id;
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
