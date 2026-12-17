using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HeThongBaoDuongOTO_LVH1.Data;
using HeThongBaoDuongOTO_LVH1.Models;

namespace HeThongBaoDuongOTO_LVH1.Controllers.Api
{
    [ApiController]
    [Route("api/KhachHang")]
    public class KhachHangApiController : ControllerBase
    {
        private readonly QuanLiGaraDbContext _context;

        public KhachHangApiController(QuanLiGaraDbContext context)
        {
            _context = context;
        }

        // 1. GET: api/KhachHang
        [HttpGet]
        public async Task<ActionResult<IEnumerable<KhachHang>>> LayDanhSachKhachHang()
        {
            return await _context.KhachHangs.ToListAsync();
        }

        // 2. POST: api/KhachHang
        [HttpPost]
        public async Task<ActionResult<KhachHang>> ThemKhachHang([FromBody] KhachHang khachHang)
        {
            if (string.IsNullOrWhiteSpace(khachHang.HoTen) || string.IsNullOrWhiteSpace(khachHang.SoDienThoai))
            {
                return BadRequest("Họ tên và Số điện thoại không được để trống!");
            }

            _context.KhachHangs.Add(khachHang);
            await _context.SaveChangesAsync();

            return Ok(new { thongBao = "Thêm khách hàng thành công!", duLieu = khachHang });
        }

        // 3. DELETE: api/KhachHang/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> XoaKhachHang(int id)
        {
            var kh = await _context.KhachHangs.FindAsync(id);
            if (kh == null)
            {
                return NotFound("Không tìm thấy khách hàng!");
            }

            _context.KhachHangs.Remove(kh);
            await _context.SaveChangesAsync();

            return Ok(new { thongBao = "Xóa khách hàng thành công!" });
        }

        // 4. POST: api/KhachHang/dang-nhap
        [HttpPost("dang-nhap")]
        public async Task<IActionResult> DangNhap([FromBody] DangNhapRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.TaiKhoan))
            {
                return BadRequest(new { thanhCong = false, thongDiep = "Vui lòng nhập tài khoản hoặc số điện thoại." });
            }

            var tk = request.TaiKhoan.Trim();

            if (request.VaiTro.Equals("Admin", StringComparison.OrdinalIgnoreCase) ||
                tk.Equals("admin", StringComparison.OrdinalIgnoreCase) ||
                tk.Equals("vanhai", StringComparison.OrdinalIgnoreCase))
            {
                return Ok(new
                {
                    thanhCong = true,
                    vaiTro = "Admin",
                    thongDiep = "Đăng nhập Quản trị viên thành công!",
                    nguoiDung = new
                    {
                        tenHienThi = "Lê Văn Hải (Admin)",
                        chucVu = "Giám đốc Quản lý Gara",
                        email = "vanhai.admin@autocare.vn",
                        soDienThoai = "0979488606"
                    },
                    urlChuyenHuong = "/Admin/TongQuan"
                });
            }

            var khachHang = await _context.KhachHangs.FirstOrDefaultAsync(k => k.SoDienThoai == tk || k.MaKH == tk);

            if (khachHang == null)
            {
                var xeTimKiem = await _context.Xes.FirstOrDefaultAsync(x => x.BienSoXe == tk);
                if (xeTimKiem != null && xeTimKiem.KhachHangId.HasValue)
                {
                    khachHang = await _context.KhachHangs.FindAsync(xeTimKiem.KhachHangId.Value);
                }
            }

            if (khachHang == null)
            {
                return NotFound(new
                {
                    thanhCong = false,
                    thongDiep = "Số điện thoại này chưa từng sử dụng dịch vụ tại AutoCare Pro. Quý khách vui lòng đặt lịch ở chế độ Khách vãng lai!"
                });
            }

            return Ok(new
            {
                thanhCong = true,
                vaiTro = "KhachHang",
                thongDiep = $"Chào mừng quý khách {khachHang.HoTen} ({khachHang.HangThanhVien}) trở lại AutoCare Pro!",
                khachHang = khachHang,
                urlChuyenHuong = "/Home/KhachHangPortal"
            });
        }

        // 5. GET: api/KhachHang/thong-tin-portal/{sdt}
        [HttpGet("thong-tin-portal/{sdt}")]
        public async Task<IActionResult> LayThongTinPortal(string sdt)
        {
            var cleanSdt = sdt.Trim();
            var khach = await _context.KhachHangs.FirstOrDefaultAsync(k => k.SoDienThoai == cleanSdt || k.MaKH == cleanSdt);

            if (khach == null)
            {
                var xeTim = await _context.Xes.FirstOrDefaultAsync(x => x.BienSoXe == cleanSdt);
                if (xeTim != null && xeTim.KhachHangId.HasValue)
                {
                    khach = await _context.KhachHangs.FindAsync(xeTim.KhachHangId.Value);
                }
            }

            if (khach == null)
            {
                return NotFound(new { thongDiep = "Không tìm thấy thông tin khách hàng thân thiết." });
            }

            var danhSachXe = await _context.Xes
                .Where(x => x.KhachHangId == khach.Id || x.SoDienThoai == khach.SoDienThoai)
                .ToListAsync();

            var danhSachBienSo = danhSachXe.Select(x => x.BienSoXe).ToList();

            var lichSuSuaChua = await _context.LenhSuaChuas
                .Where(l => l.SoDienThoai == khach.SoDienThoai || danhSachBienSo.Contains(l.BienSoXe))
                .OrderByDescending(l => l.NgayTiepNhan)
                .ToListAsync();

            int phanTramGiamGia = 0;
            string mauThe = "from-slate-700 to-slate-900";
            string bieuTuongHang = "fa-medal";
            var dsDacQuyen = new List<string>();

            switch (khach.HangThanhVien?.Trim().ToLower())
            {
                case "vip":
                case "kim cương":
                case "platinum":
                    phanTramGiamGia = 15;
                    mauThe = "from-purple-900 via-indigo-800 to-blue-900";
                    bieuTuongHang = "fa-gem";
                    dsDacQuyen = new List<string>
                    {
                        "Giảm trực tiếp 15% tổng giá trị mọi hóa đơn bảo dưỡng & sửa chữa",
                        "Miễn phí dịch vụ Rửa xe bọt tuyết & Hút bụi nội thất trọn đời",
                        "Cứu hộ khẩn cấp 24/7 bán kính 50km hoàn toàn miễn phí",
                        "Ưu tiên phục vụ tại Khoang sửa chữa số 1 không cần xếp hàng",
                        "Cố vấn dịch vụ trưởng & Kỹ thuật viên tay nghề cao trực tiếp xử lý"
                    };
                    break;

                case "vàng":
                case "gold":
                    phanTramGiamGia = 10;
                    mauThe = "from-amber-600 via-yellow-600 to-amber-700";
                    bieuTuongHang = "fa-crown";
                    dsDacQuyen = new List<string>
                    {
                        "Giảm 10% tiền công dịch vụ và tiền vật tư phụ tùng",
                        "Tặng 02 lần thay dầu nhớt động cơ định kỳ miễn phí / năm",
                        "Miễn phí gói kiểm tra tổng quát 30 hạng mục an toàn xe",
                        "Ưu tiên nhận xe trong giờ cao điểm"
                    };
                    break;

                case "bạc":
                case "silver":
                    phanTramGiamGia = 5;
                    mauThe = "from-slate-500 via-gray-600 to-zinc-700";
                    bieuTuongHang = "fa-award";
                    dsDacQuyen = new List<string>
                    {
                        "Giảm 5% tiền công dịch vụ bảo dưỡng",
                        "Tặng 01 lần vệ sinh khoang máy bằng hơi nước nóng / năm",
                        "Tích lũy điểm thưởng đổi voucher quà tặng sinh nhật",
                        "Ưu tiên đặt lịch hẹn trực tuyến qua Portal"
                    };
                    break;

                default:
                    phanTramGiamGia = 2;
                    mauThe = "from-slate-800 to-slate-900";
                    bieuTuongHang = "fa-shield-halved";
                    dsDacQuyen = new List<string>
                    {
                        "Tích lũy 1% giá trị mỗi lần sửa chữa vào điểm thưởng",
                        "Tặng voucher giảm giá 100.000đ nhân dịp sinh nhật khách hàng",
                        "Theo dõi Sổ bảo dưỡng điện tử XML và Hóa đơn minh bạch"
                    };
                    break;
            }

            return Ok(new
            {
                khachHang = khach,
                hangThanhVien = khach.HangThanhVien,
                phanTramGiamGia = phanTramGiamGia,
                mauThe = mauThe,
                bieuTuongHang = bieuTuongHang,
                dacQuyen = dsDacQuyen,
                danhSachXe = danhSachXe,
                lichSuSuaChua = lichSuSuaChua,
                tongSoLanDichVu = lichSuSuaChua.Count
            });
        }
    }
}
