using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HeThongBaoDuongOTO_LVH1.Data;
using HeThongBaoDuongOTO_LVH1.Models;

namespace HeThongBaoDuongOTO_LVH1.Controllers.Api
{
    [ApiController]
    [Route("api/KhoPhuTung")]
    public class KhoPhuTungApiController : ControllerBase
    {
        private readonly QuanLiGaraDbContext _context;

        public KhoPhuTungApiController(QuanLiGaraDbContext context)
        {
            _context = context;
        }

        // 1. GET: api/KhoPhuTung
        [HttpGet]
        public async Task<ActionResult<IEnumerable<KhoPhuTung>>> LayDanhSachPhuTung()
        {
            return await _context.KhoPhuTungs.ToListAsync();
        }

        // 2. POST: api/KhoPhuTung
        [HttpPost]
        public async Task<ActionResult<KhoPhuTung>> ThemPhuTung([FromBody] KhoPhuTung phuTung)
        {
            if (string.IsNullOrWhiteSpace(phuTung.TenPhuTung))
            {
                return BadRequest("Tên phụ tùng không được để trống!");
            }

            if (string.IsNullOrWhiteSpace(phuTung.MaSKU))
            {
                phuTung.MaSKU = "SKU-" + new Random().Next(1000, 9999);
            }

            phuTung.TrangThai = phuTung.TonKho <= 5 ? "Sắp hết hàng" : "Dồi dào";

            _context.KhoPhuTungs.Add(phuTung);
            await _context.SaveChangesAsync();

            return Ok(new { thongBao = "Thêm phụ tùng mới thành công!", duLieu = phuTung });
        }

        // 3. DELETE: api/KhoPhuTung/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> XoaPhuTung(int id)
        {
            var pt = await _context.KhoPhuTungs.FindAsync(id);
            if (pt == null)
            {
                return NotFound("Không tìm thấy phụ tùng!");
            }

            _context.KhoPhuTungs.Remove(pt);
            await _context.SaveChangesAsync();

            return Ok(new { thongBao = "Xóa phụ tùng thành công!" });
        }
    }
}
