using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HeThongBaoDuongOTO_LVH1.Data;
using HeThongBaoDuongOTO_LVH1.Models;

namespace HeThongBaoDuongOTO_LVH1.Controllers.Api
{
    [ApiController]
    [Route("api/DichVu")]
    public class DichVuApiController : ControllerBase
    {
        private readonly QuanLiGaraDbContext _context;

        public DichVuApiController(QuanLiGaraDbContext context)
        {
            _context = context;
        }

        // GET: api/DichVu
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DichVu>>> LayDanhSachDichVu()
        {
            return await _context.DichVus.ToListAsync();
        }
    }
}
