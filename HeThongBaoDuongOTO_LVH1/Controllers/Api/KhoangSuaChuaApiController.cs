using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HeThongBaoDuongOTO_LVH1.Data;
using HeThongBaoDuongOTO_LVH1.Models;

namespace HeThongBaoDuongOTO_LVH1.Controllers.Api
{
    [ApiController]
    [Route("api/KhoangSuaChua")]
    public class KhoangSuaChuaApiController : ControllerBase
    {
        private readonly QuanLiGaraDbContext _context;

        public KhoangSuaChuaApiController(QuanLiGaraDbContext context)
        {
            _context = context;
        }

        // GET: api/KhoangSuaChua
        [HttpGet]
        public async Task<ActionResult<IEnumerable<KhoangSuaChua>>> LayDanhSachKhoang()
        {
            return await _context.KhoangSuaChuas.ToListAsync();
        }
    }
}
