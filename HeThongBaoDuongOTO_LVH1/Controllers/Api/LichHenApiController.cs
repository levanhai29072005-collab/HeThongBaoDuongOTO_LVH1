using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HeThongBaoDuongOTO_LVH1.Data;
using HeThongBaoDuongOTO_LVH1.Models;

namespace HeThongBaoDuongOTO_LVH1.Controllers.Api
{
    [ApiController]
    [Route("api/LichHen")]
    public class LichHenApiController : ControllerBase
    {
        private readonly QuanLiGaraDbContext _context;

        public LichHenApiController(QuanLiGaraDbContext context)
        {
            _context = context;
        }

        // 1. GET: api/LichHen
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LichHen>>> LayDanhSachLichHen()
        {
            var danhSach = await _context.LichHens
                                         .OrderByDescending(l => l.NgayGioHen)
                                         .ToListAsync();
            return Ok(danhSach);
        }

        // 2. POST: api/LichHen
        [HttpPost]
        public async Task<ActionResult<LichHen>> TaoLichHenMoi([FromBody] LichHen lichHen)
        {
            if (string.IsNullOrWhiteSpace(lichHen.BienSoXe))
            {
                return BadRequest("Biển số xe không được để trống!");
            }

            lichHen.Id = 0;
            if (string.IsNullOrWhiteSpace(lichHen.MaLichHen) || lichHen.MaLichHen == "string"
                || await _context.LichHens.AnyAsync(l => l.MaLichHen == lichHen.MaLichHen))
            {
                lichHen.MaLichHen = $"LH-2026-{Random.Shared.Next(1000, 9999)}";
            }

            if (string.IsNullOrWhiteSpace(lichHen.SoDienThoai) || lichHen.SoDienThoai == "string")
            {
                lichHen.SoDienThoai = "0988123456";
            }

            // Chuẩn hóa khóa ngoại để tránh lỗi SQL Foreign Key khi Swagger truyền giá trị 0
            if (lichHen.KhachHangId <= 0 || (lichHen.KhachHangId.HasValue && !await _context.KhachHangs.AnyAsync(k => k.Id == lichHen.KhachHangId.Value)))
            {
                lichHen.KhachHangId = null;
            }
            if (lichHen.NhanVienTiepNhanId <= 0 || (lichHen.NhanVienTiepNhanId.HasValue && !await _context.NhanViens.AnyAsync(n => n.Id == lichHen.NhanVienTiepNhanId.Value)))
            {
                lichHen.NhanVienTiepNhanId = null;
            }

            var sdt = lichHen.SoDienThoai.Replace(".", "").Replace(" ", "").Trim();
            var khachHang = await _context.KhachHangs.FirstOrDefaultAsync(k => k.SoDienThoai == sdt || k.SoDienThoai == lichHen.SoDienThoai);
            if (khachHang != null)
            {
                lichHen.KhachHangId = khachHang.Id;
                if (string.IsNullOrWhiteSpace(lichHen.HoTen) || lichHen.HoTen == "string")
                {
                    lichHen.HoTen = khachHang.HoTen;
                }
            }

            if (lichHen.NgayGioHen == default || lichHen.NgayGioHen.Year < 1753)
            {
                lichHen.NgayGioHen = DateTime.Now.AddHours(2);
            }

            lichHen.TrangThai = "Chờ tiếp nhận";
            _context.LichHens.Add(lichHen);
            await _context.SaveChangesAsync();

            return Ok(new { thongBao = "Đặt lịch thành công!", duLieu = lichHen });
        }

        // 3. PUT: api/LichHen/{id}/xac-nhan
        [HttpPut("{id}/xac-nhan")]
        public async Task<IActionResult> XacNhanLichHen(int id)
        {
            var lich = await _context.LichHens.FindAsync(id);
            if (lich == null) return NotFound("Không tìm thấy lịch hẹn!");

            lich.TrangThai = "Đã xác nhận";
            if (!lich.NhanVienTiepNhanId.HasValue)
            {
                var nv = await _context.NhanViens.FirstOrDefaultAsync(n => n.ChucVu.Contains("Cố vấn") || n.MaNV == "NV-002");
                lich.NhanVienTiepNhanId = nv?.Id ?? 2;
            }
            await _context.SaveChangesAsync();

            return Ok(new { thongBao = "Đã xác nhận lịch hẹn thành công!", duLieu = lich });
        }

        // 4. DELETE: api/LichHen/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> XoaLichHen(int id)
        {
            var lich = await _context.LichHens.FindAsync(id);
            if (lich == null) return NotFound("Không tìm thấy lịch hẹn!");

            _context.LichHens.Remove(lich);
            await _context.SaveChangesAsync();

            return Ok(new { thongBao = "Đã xóa lịch hẹn thành công!" });
        }
    }
}
