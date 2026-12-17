using Microsoft.AspNetCore.Mvc;

namespace HeThongBaoDuongOTO_LVH1.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index() => RedirectToAction(nameof(TongQuan));

        [HttpGet]
        [HttpGet("/pages/tong-quan.html")]
        public IActionResult TongQuan() => View();

        [HttpGet]
        [HttpGet("/pages/tiep-nhan.html")]
        public IActionResult TiepNhan() => View();

        [HttpGet]
        [HttpGet("/pages/lenh-sua-chua.html")]
        public IActionResult LenhSuaChua() => View();

        [HttpGet]
        [HttpGet("/pages/kho-phu-tung.html")]
        public IActionResult KhoPhuTung() => View();

        [HttpGet]
        [HttpGet("/pages/khach-hang.html")]
        public IActionResult KhachHang() => View();

        [HttpGet]
        [HttpGet("/pages/lich-hen.html")]
        public IActionResult LichHen() => View();

        [HttpGet]
        [HttpGet("/pages/bao-cao.html")]
        public IActionResult BaoCao() => View();

        [HttpGet]
        [HttpGet("/pages/quan-ly-xml.html")]
        public IActionResult TrungTamXml() => View();
    }
}
