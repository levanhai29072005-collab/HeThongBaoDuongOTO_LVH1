using Microsoft.AspNetCore.Mvc;

namespace HeThongBaoDuongOTO_LVH1.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index() => RedirectToAction(nameof(TongQuan));

        public IActionResult TongQuan() => View();

        public IActionResult TiepNhan() => View();

        public IActionResult LenhSuaChua() => View();

        public IActionResult KhoPhuTung() => View();

        public IActionResult KhachHang() => View();

        public IActionResult LichHen() => View();

        public IActionResult BaoCao() => View();

        public IActionResult TrungTamXml() => View();
    }
}
