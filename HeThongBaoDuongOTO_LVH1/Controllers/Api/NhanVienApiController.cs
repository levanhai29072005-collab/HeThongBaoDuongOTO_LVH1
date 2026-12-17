using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HeThongBaoDuongOTO_LVH1.Data;
using HeThongBaoDuongOTO_LVH1.Models;

namespace HeThongBaoDuongOTO_LVH1.Controllers.Api
{
    [ApiController]
    [Route("api/NhanVien")]
    public class NhanVienApiController : ControllerBase
    {
        private readonly QuanLiGaraDbContext _context;

        public NhanVienApiController(QuanLiGaraDbContext context)
        {
            _context = context;
        }

        // GET: api/NhanVien
        [HttpGet]
        public async Task<ActionResult<IEnumerable<NhanVien>>> LayDanhSachNhanVien()
        {
            return await _context.NhanViens.ToListAsync();
        }
    }
}
