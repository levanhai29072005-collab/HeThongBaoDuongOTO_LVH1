using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HeThongBaoDuongOTO_LVH1.Data;

namespace HeThongBaoDuongOTO_LVH1.Controllers.Api
{
    [ApiController]
    [Route("api/TongQuan")]
    public class TongQuanApiController : ControllerBase
    {
        private readonly QuanLiGaraDbContext _context;

        public TongQuanApiController(QuanLiGaraDbContext context)
        {
            _context = context;
        }

        // GET: api/TongQuan/ThongKe (Thống kê thời gian thực cho Dashboard)
        [HttpGet("ThongKe")]
        public async Task<IActionResult> LayThongKeTongQuan()
        {
            var tongLenhDangSua = await _context.LenhSuaChuas.CountAsync(l => l.TrangThai != "Đã xuất xưởng");
            var tongLichHen = await _context.LichHens.CountAsync();
            var phuTungCanhBao = await _context.KhoPhuTungs.CountAsync(p => p.TonKho <= 5);
            var tongKhachHang = await _context.KhachHangs.CountAsync();

            var doanhThuHoaDon = await _context.HoaDons.SumAsync(h => (decimal?)h.TongTienDaThu) ?? 0;
            var doanhThuLenhXuat = await _context.LenhSuaChuas.Where(l => l.TrangThai == "Đã xuất xưởng").SumAsync(l => (decimal?)l.TongTien) ?? 0;
            var doanhThu = Math.Max(doanhThuHoaDon, doanhThuLenhXuat);
            if (doanhThu == 0)
            {
                doanhThu = await _context.KhachHangs.SumAsync(k => (decimal?)k.TongChiTieu) ?? 24500000;
            }

            var xeGanDay = await _context.LenhSuaChuas
                .Where(l => l.TrangThai != "Đã xuất xưởng")
                .OrderByDescending(l => l.Id)
                .Take(5)
                .ToListAsync();

            var lichGanDay = await _context.LichHens
                .OrderByDescending(l => l.Id)
                .Take(5)
                .ToListAsync();

            var tenKhoangs = new Dictionary<int, string>
            {
                { 1, "Khoang 1 - Cầu nâng 4 trụ" },
                { 2, "Khoang 2 - Cầu nâng cắt kéo" },
                { 3, "Khoang 3 - Cầu nâng 2 trụ" },
                { 4, "Khoang 4 - Phòng Sơn/Detailing" },
                { 5, "Khoang 5 - Cầu nâng sửa nhanh" },
                { 6, "Khoang 6 - Khoang rửa xe & Giao xe" }
            };

            var dsKhoang = new List<object>();
            for (int i = 1; i <= 6; i++)
            {
                string keyKhoang = $"Khoang {i}";
                string tenHienThi = tenKhoangs[i];

                var lenhTaiKhoang = await _context.LenhSuaChuas
                    .FirstOrDefaultAsync(l => (l.KhoangSuaChua.Contains(keyKhoang) || l.KhoangSuaChua.Contains($"Khoang {i}")) && l.TrangThai != "Đã xuất xưởng");

                if (lenhTaiKhoang != null)
                {
                    int tienDo = lenhTaiKhoang.TrangThai == "Đợi vật tư" ? 40 : 75;
                    dsKhoang.Add(new
                    {
                        khoangId = i,
                        tenKhoang = tenHienThi,
                        trangThai = lenhTaiKhoang.TrangThai == "Đợi vật tư" ? "Đợi vật tư" : "Đang sửa",
                        bienSoXe = lenhTaiKhoang.BienSoXe,
                        tenXe = lenhTaiKhoang.HangXeDongXe,
                        dichVu = lenhTaiKhoang.HangMucDichVu,
                        kyThuatVien = string.IsNullOrEmpty(lenhTaiKhoang.KyThuatVien) ? "Trần Văn Bình" : lenhTaiKhoang.KyThuatVien,
                        tienDo = tienDo,
                        maLenh = lenhTaiKhoang.MaLenh,
                        tongTien = lenhTaiKhoang.TongTien,
                        id = lenhTaiKhoang.Id
                    });
                }
                else
                {
                    dsKhoang.Add(new
                    {
                        khoangId = i,
                        tenKhoang = tenHienThi,
                        trangThai = "Trống",
                        bienSoXe = "Khoang đang trống",
                        tenXe = "",
                        dichVu = (i == 6) ? "Sẵn sàng rửa xe bọt tuyết & giao xe cho khách" : "Cầu nâng đã dọn sạch, sẵn sàng tiếp nhận xe",
                        kyThuatVien = "---",
                        tienDo = 0,
                        maLenh = "",
                        tongTien = 0,
                        id = 0
                    });
                }
            }

            return Ok(new
            {
                tongXeDangSua = tongLenhDangSua,
                tongLichHenHomNay = tongLichHen,
                phuTungCanhBao = phuTungCanhBao,
                tongKhachHang = tongKhachHang,
                doanhThu = doanhThu,
                congSuatKhoang = $"{Math.Min(tongLenhDangSua, 6)}/6 khoang",
                phanTramKhoang = Math.Min((tongLenhDangSua * 100) / 6, 100),
                xeGanDay = xeGanDay,
                lichGanDay = lichGanDay,
                danhSachKhoang = dsKhoang
            });
        }
    }
}
