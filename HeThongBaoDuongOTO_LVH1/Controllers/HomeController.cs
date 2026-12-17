using System.Diagnostics;
using HeThongBaoDuongOTO_LVH1.Models;
using Microsoft.AspNetCore.Mvc;

namespace HeThongBaoDuongOTO_LVH1.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        [HttpGet("/index.html")]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [HttpGet("/dang-nhap")]
        [HttpGet("/dang-nhap.html")]
        public IActionResult DangNhap()
        {
            return View();
        }

        [HttpGet]
        [HttpGet("/khach-hang-portal")]
        [HttpGet("/khach-hang-portal.html")]
        public IActionResult KhachHangPortal()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
