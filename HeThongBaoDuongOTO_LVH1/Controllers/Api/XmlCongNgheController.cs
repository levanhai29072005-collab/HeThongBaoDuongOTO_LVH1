using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using System.Xml.XPath;
using System.Xml.Xsl;
using HeThongBaoDuongOTO_LVH1.Data;
using HeThongBaoDuongOTO_LVH1.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HeThongBaoDuongOTO_LVH1.Controllers.Api
{
    [ApiController]
    [Route("api/xml")]
    public class XmlCongNgheController : ControllerBase
    {
        private readonly QuanLiGaraDbContext _db;
        private readonly IWebHostEnvironment _env;

        public XmlCongNgheController(QuanLiGaraDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        private string GetXmlDirectory()
        {
            var path = Path.Combine(_env.ContentRootPath, "XML");
            if (!Directory.Exists(path))
            {
                var baseDirXml = Path.Combine(AppContext.BaseDirectory, "XML");
                if (Directory.Exists(baseDirXml))
                {
                    return baseDirXml;
                }
                Directory.CreateDirectory(path);
            }
            return path;
        }

        #region MODULE 1: HÓA ĐƠN & LỆNH SỬA CHỮA (XML + XSLT)

        private async Task<XDocument?> TaoXDocumentHoaDon(string maLenh)
        {
            var lenh = await _db.LenhSuaChuas.FirstOrDefaultAsync(l => l.MaLenh == maLenh);
            if (lenh == null) return null;

            var xe = await _db.Xes.FirstOrDefaultAsync(x => x.BienSoXe == lenh.BienSoXe);
            var khachHang = xe != null && xe.KhachHangId.HasValue
                ? await _db.KhachHangs.FindAsync(xe.KhachHangId.Value)
                : null;

            var danhSachHangMuc = new List<XElement>();
            var cacMuc = (lenh.HangMucDichVu ?? "Bảo dưỡng định kỳ")
                .Split(new[] { ';', ',', '\n', '+' }, StringSplitOptions.RemoveEmptyEntries);

            int stt = 1;
            decimal donGiaUocTinh = cacMuc.Length > 0 ? lenh.TienDichVu / cacMuc.Length : lenh.TienDichVu;

            foreach (var m in cacMuc)
            {
                var tenMuc = m.Trim();
                if (string.IsNullOrWhiteSpace(tenMuc)) continue;

                danhSachHangMuc.Add(new XElement("Muc",
                    new XElement("STT", stt++),
                    new XElement("TenMuc", tenMuc),
                    new XElement("LoaiMuc", tenMuc.ToLower().Contains("thay") || tenMuc.ToLower().Contains("nhớt") || tenMuc.ToLower().Contains("lọc") ? "Vật tư / Phụ tùng" : "Công lao động"),
                    new XElement("SoLuong", 1),
                    new XElement("DonGia", (long)donGiaUocTinh),
                    new XElement("ThanhTien", (long)donGiaUocTinh),
                    new XElement("GhiChu", "Thực hiện theo quy chuẩn AutoCare Pro")
                ));
            }

            if (!danhSachHangMuc.Any())
            {
                danhSachHangMuc.Add(new XElement("Muc",
                    new XElement("STT", 1),
                    new XElement("TenMuc", "Gói bảo dưỡng tổng quát"),
                    new XElement("LoaiMuc", "Dịch vụ trọn gói"),
                    new XElement("SoLuong", 1),
                    new XElement("DonGia", (long)lenh.TienDichVu),
                    new XElement("ThanhTien", (long)lenh.TienDichVu),
                    new XElement("GhiChu", "Bao gồm tiền công và vật tư phụ")
                ));
            }

            var doc = new XDocument(
                new XDeclaration("1.0", "utf-8", "yes"),
                new XElement("HoaDonDienTu",
                    new XElement("ThongTinChung",
                        new XElement("MaHoaDon", $"HD-{lenh.MaLenh}"),
                        new XElement("MaTraCuuXML", $"AUTOCARE-XML-{lenh.Id:D6}-{DateTime.Now:yyyyMMdd}"),
                        new XElement("NgayLap", (lenh.NgayHoanThanh ?? lenh.NgayTiepNhan).ToString("dd/MM/yyyy HH:mm")),
                        new XElement("TenGara", "AutoCare Pro - Trung Tâm Bảo Dưỡng & Sửa Chữa Ô Tô Cao Cấp"),
                        new XElement("DiaChiGara", "Số 168 Đường Phạm Văn Đồng, Cầu Giấy, Hà Nội"),
                        new XElement("Hotline", "1900 888 999 - 0988 123 456"),
                        new XElement("MaSoThue", "0109988776")
                    ),
                    new XElement("KhachHang",
                        new XElement("HoTen", !string.IsNullOrEmpty(lenh.HoTenChuXe) ? lenh.HoTenChuXe : (khachHang?.HoTen ?? "Khách hàng vãng lai")),
                        new XElement("SoDienThoai", !string.IsNullOrEmpty(lenh.SoDienThoai) ? lenh.SoDienThoai : (khachHang?.SoDienThoai ?? "Chưa cập nhật")),
                        new XElement("DiaChi", khachHang?.DiaChi ?? "Hà Nội, Việt Nam")
                    ),
                    new XElement("Xe",
                        new XElement("BienSoXe", lenh.BienSoXe),
                        new XElement("HangXeDongXe", !string.IsNullOrEmpty(lenh.HangXeDongXe) ? lenh.HangXeDongXe : $"{xe?.HangXe} {xe?.DongXe}"),
                        new XElement("SoKhung", xe?.SoKhung ?? "N/A"),
                        new XElement("SoOdo", xe?.SoOdo ?? 15000)
                    ),
                    new XElement("LenhSuaChua",
                        new XElement("MaLenh", lenh.MaLenh),
                        new XElement("KhoangSuaChua", lenh.KhoangSuaChua),
                        new XElement("KyThuatVien", lenh.KyThuatVien),
                        new XElement("NgayTiepNhan", lenh.NgayTiepNhan.ToString("dd/MM/yyyy")),
                        new XElement("TienDichVu", (long)lenh.TienDichVu),
                        new XElement("TienVatTu", (long)lenh.TienVatTu),
                        new XElement("ThueVAT", (long)lenh.ThueVAT),
                        new XElement("TongTien", (long)lenh.TongTien)
                    ),
                    new XElement("ChiTietDichVu", danhSachHangMuc)
                )
            );

            return doc;
        }

        [HttpGet("hoadon/{maLenh}/export-xml")]
        public async Task<IActionResult> ExportHoaDonXml(string maLenh)
        {
            var doc = await TaoXDocumentHoaDon(maLenh);
            if (doc == null)
            {
                return NotFound(new { message = $"Không tìm thấy lệnh sửa chữa có mã {maLenh}" });
            }

            var memoryStream = new MemoryStream();
            using (var writer = XmlWriter.Create(memoryStream, new XmlWriterSettings { Indent = true, Encoding = Encoding.UTF8 }))
            {
                doc.Save(writer);
            }
            memoryStream.Position = 0;

            return File(memoryStream, "application/xml", $"HoaDon_{maLenh}.xml");
        }

        [HttpGet("hoadon/{maLenh}/in-hoadon-html")]
        public async Task<IActionResult> InHoaDonXslt(string maLenh)
        {
            var doc = await TaoXDocumentHoaDon(maLenh);
            if (doc == null)
            {
                return NotFound($"<h3>Không tìm thấy lệnh sửa chữa #{maLenh} để xuất hóa đơn XML</h3>");
            }

            var xsltPath = Path.Combine(GetXmlDirectory(), "MauHoaDon.xslt");
            if (!System.IO.File.Exists(xsltPath))
            {
                return BadRequest("<h3>Không tìm thấy tệp XSLT mẫu hóa đơn (MauHoaDon.xslt)</h3>");
            }

            var transform = new XslCompiledTransform();
            transform.Load(xsltPath);

            using var stringWriter = new StringWriter();
            using (var xmlReader = doc.CreateReader())
            {
                transform.Transform(xmlReader, null, stringWriter);
            }

            return Content(stringWriter.ToString(), "text/html", Encoding.UTF8);
        }

        [HttpGet("hoadon/mau-xslt")]
        public IActionResult GetMauXsltHoaDon()
        {
            var xsltPath = Path.Combine(GetXmlDirectory(), "MauHoaDon.xslt");
            if (!System.IO.File.Exists(xsltPath)) return NotFound("Không tìm thấy file MauHoaDon.xslt");
            return PhysicalFile(xsltPath, "text/xml", "MauHoaDon.xslt");
        }

        #endregion

        #region MODULE 2: KHO PHỤ TÙNG (XSD SCHEMA VALIDATION & IMPORT/EXPORT)

        [HttpGet("phutung/schema-xsd")]
        public IActionResult GetPhuTungSchemaXsd()
        {
            var xsdPath = Path.Combine(GetXmlDirectory(), "PhuTungSchema.xsd");
            if (!System.IO.File.Exists(xsdPath)) return NotFound("Không tìm thấy file PhuTungSchema.xsd");
            return PhysicalFile(xsdPath, "application/xml", "PhuTungSchema.xsd");
        }

        [HttpGet("phutung/mau-xml")]
        public IActionResult GetMauXmlPhuTung()
        {
            var xmlPath = Path.Combine(GetXmlDirectory(), "MauPhuTungImport.xml");
            if (!System.IO.File.Exists(xmlPath)) return NotFound("Không tìm thấy file MauPhuTungImport.xml");
            return PhysicalFile(xmlPath, "application/xml", "MauPhuTungImport.xml");
        }

        [HttpGet("phutung/export-xml")]
        public async Task<IActionResult> ExportKhoPhuTungXml()
        {
            var list = await _db.KhoPhuTungs.ToListAsync();
            XNamespace ns = "http://autocarepro.vn/xml/phutung";

            var root = new XElement(ns + "DanhSachPhuTung",
                new XAttribute("NgayTao", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")),
                new XAttribute("NguoiLap", "Hệ thống Quản Trị AutoCare Pro"),
                new XAttribute("Gara", "AutoCare Pro Garage"),
                list.Select(pt => new XElement(ns + "PhuTung",
                    new XElement(ns + "MaSKU", pt.MaSKU),
                    new XElement(ns + "TenPhuTung", pt.TenPhuTung),
                    new XElement(ns + "DanhMuc", pt.DanhMuc),
                    new XElement(ns + "NhaSanXuat", pt.NhaSanXuat ?? "Chính hãng"),
                    new XElement(ns + "TonKho", pt.TonKho),
                    new XElement(ns + "TonKhoToiThieu", pt.TonKhoToiThieu),
                    new XElement(ns + "DonGiaNhap", pt.DonGiaNhap),
                    new XElement(ns + "DonGiaBan", pt.DonGiaBan),
                    new XElement(ns + "DonViTinh", pt.DonViTinh),
                    new XElement(ns + "TrangThai", pt.TrangThai)
                ))
            );

            var doc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), root);
            var memoryStream = new MemoryStream();
            using (var writer = XmlWriter.Create(memoryStream, new XmlWriterSettings { Indent = true, Encoding = Encoding.UTF8 }))
            {
                doc.Save(writer);
            }
            memoryStream.Position = 0;

            return File(memoryStream, "application/xml", $"KhoPhuTung_Export_{DateTime.Now:yyyyMMdd_HHmm}.xml");
        }

        [HttpPost("phutung/import-xml")]
        public async Task<IActionResult> ImportPhuTungXml()
        {
            string xmlContent = string.Empty;

            if (Request.HasFormContentType)
            {
                var form = await Request.ReadFormAsync();
                var fileXml = form.Files.GetFile("fileXml") ?? form.Files.FirstOrDefault();
                if (fileXml != null && fileXml.Length > 0)
                {
                    using var reader = new StreamReader(fileXml.OpenReadStream(), Encoding.UTF8);
                    xmlContent = await reader.ReadToEndAsync();
                }
                else if (form.TryGetValue("rawXmlContent", out var rawVal))
                {
                    xmlContent = rawVal.ToString();
                }
            }
            else
            {
                using var reader = new StreamReader(Request.Body, Encoding.UTF8);
                var bodyText = await reader.ReadToEndAsync();
                if (!string.IsNullOrWhiteSpace(bodyText))
                {
                    var trimmed = bodyText.Trim();
                    if (trimmed.StartsWith("\""))
                    {
                        try
                        {
                            xmlContent = System.Text.Json.JsonSerializer.Deserialize<string>(trimmed) ?? string.Empty;
                        }
                        catch
                        {
                            xmlContent = bodyText;
                        }
                    }
                    else
                    {
                        xmlContent = bodyText;
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(xmlContent))
            {
                return BadRequest(new { thanhCong = false, thongDiep = "Vui lòng chọn file XML hoặc gửi nội dung XML hợp lệ." });
            }

            var xsdPath = Path.Combine(GetXmlDirectory(), "PhuTungSchema.xsd");
            if (!System.IO.File.Exists(xsdPath))
            {
                return StatusCode(500, new { thanhCong = false, thongDiep = "Không tìm thấy lược đồ XSD để kiểm tra hợp lệ." });
            }

            var danhSachLoiXsd = new List<string>();
            var schemaSet = new XmlSchemaSet();
            schemaSet.Add("http://autocarepro.vn/xml/phutung", xsdPath);

            var settings = new XmlReaderSettings
            {
                ValidationType = ValidationType.Schema,
                Schemas = schemaSet
            };

            settings.ValidationEventHandler += (sender, e) =>
            {
                danhSachLoiXsd.Add($"[Dòng {e.Exception?.LineNumber}, Cột {e.Exception?.LinePosition}] {e.Message}");
            };

            try
            {
                using (var stringReader = new StringReader(xmlContent))
                using (var xmlReader = XmlReader.Create(stringReader, settings))
                {
                    while (xmlReader.Read()) { }
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    thanhCong = false,
                    thongDiep = "Cú pháp XML không hợp lệ (Well-formed XML Error).",
                    chiTietLoi = new[] { ex.Message }
                });
            }

            if (danhSachLoiXsd.Any())
            {
                return BadRequest(new
                {
                    thanhCong = false,
                    thongDiep = "Tệp XML không tuân thủ lược đồ PhuTungSchema.xsd! Nhập thất bại.",
                    soLoi = danhSachLoiXsd.Count,
                    chiTietLoi = danhSachLoiXsd
                });
            }

            XNamespace ns = "http://autocarepro.vn/xml/phutung";
            var doc = XDocument.Parse(xmlContent);
            var cacPhuTung = doc.Descendants(ns + "PhuTung").ToList();

            int soMoi = 0;
            int soCapNhat = 0;

            foreach (var ptElem in cacPhuTung)
            {
                var sku = ptElem.Element(ns + "MaSKU")?.Value?.Trim() ?? string.Empty;
                var ten = ptElem.Element(ns + "TenPhuTung")?.Value?.Trim() ?? string.Empty;
                var danhMuc = ptElem.Element(ns + "DanhMuc")?.Value?.Trim() ?? "Phụ tùng chung";
                var nsx = ptElem.Element(ns + "NhaSanXuat")?.Value?.Trim() ?? "Chính hãng";
                int tonKho = int.TryParse(ptElem.Element(ns + "TonKho")?.Value, out int tk) ? tk : 0;
                int tonKhoMin = int.TryParse(ptElem.Element(ns + "TonKhoToiThieu")?.Value, out int tkMin) ? tkMin : 5;
                decimal giaNhap = decimal.TryParse(ptElem.Element(ns + "DonGiaNhap")?.Value, out decimal gn) ? gn : 0;
                decimal giaBan = decimal.TryParse(ptElem.Element(ns + "DonGiaBan")?.Value, out decimal gb) ? gb : 0;
                var dvt = ptElem.Element(ns + "DonViTinh")?.Value?.Trim() ?? "Cái";
                var trangThai = ptElem.Element(ns + "TrangThai")?.Value?.Trim() ?? (tonKho > tonKhoMin ? "Dồi dào" : "Sắp hết hàng");

                var itemExist = await _db.KhoPhuTungs.FirstOrDefaultAsync(p => p.MaSKU == sku);
                if (itemExist != null)
                {
                    itemExist.TenPhuTung = ten;
                    itemExist.DanhMuc = danhMuc;
                    itemExist.NhaSanXuat = nsx;
                    itemExist.TonKho = tonKho;
                    itemExist.TonKhoToiThieu = tonKhoMin;
                    itemExist.DonGiaNhap = giaNhap;
                    itemExist.DonGiaBan = giaBan;
                    itemExist.DonViTinh = dvt;
                    itemExist.TrangThai = trangThai;
                    soCapNhat++;
                }
                else
                {
                    _db.KhoPhuTungs.Add(new KhoPhuTung
                    {
                        MaSKU = sku,
                        TenPhuTung = ten,
                        DanhMuc = danhMuc,
                        NhaSanXuat = nsx,
                        TonKho = tonKho,
                        TonKhoToiThieu = tonKhoMin,
                        DonGiaNhap = giaNhap,
                        DonGiaBan = giaBan,
                        DonViTinh = dvt,
                        TrangThai = trangThai
                    });
                    soMoi++;
                }
            }

            await _db.SaveChangesAsync();

            return Ok(new
            {
                thanhCong = true,
                thongDiep = $"Xác thực XSD thành công! Đã nhập {cacPhuTung.Count} phụ tùng vào hệ thống.",
                tongSoPhuTung = cacPhuTung.Count,
                themMoii = soMoi,
                capNhat = soCapNhat
            });
        }

        #endregion

        #region MODULE 3: SỔ BẢO DƯỠNG ĐIỆN TỬ (XML, XSLT & XPATH ENGINE)

        private async Task<XDocument?> TaoXDocumentSoBaoDuong(string bienSo)
        {
            var xe = await _db.Xes.FirstOrDefaultAsync(x => x.BienSoXe == bienSo);
            var lenhs = await _db.LenhSuaChuas
                .Where(l => l.BienSoXe == bienSo)
                .OrderByDescending(l => l.NgayTiepNhan)
                .ToListAsync();

            if (xe == null && !lenhs.Any()) return null;

            var khachHang = xe != null && xe.KhachHangId.HasValue
                ? await _db.KhachHangs.FindAsync(xe.KhachHangId.Value)
                : null;

            var danhSachLanBaoDuong = lenhs.Select(l => new XElement("LanBaoDuong",
                new XElement("MaLenh", l.MaLenh),
                new XElement("NgayTiepNhan", l.NgayTiepNhan.ToString("dd/MM/yyyy")),
                new XElement("KhoangSuaChua", l.KhoangSuaChua),
                new XElement("KyThuatVien", l.KyThuatVien),
                new XElement("HangMuc", l.HangMucDichVu),
                new XElement("TienDichVu", (long)l.TienDichVu),
                new XElement("TienVatTu", (long)l.TienVatTu),
                new XElement("ThueVAT", (long)l.ThueVAT),
                new XElement("TongTien", (long)l.TongTien),
                new XElement("TrangThai", l.TrangThai)
            ));

            var doc = new XDocument(
                new XDeclaration("1.0", "utf-8", "yes"),
                new XElement("SoBaoDuongDienTu",
                    new XElement("ThongTinXe",
                        new XElement("BienSoXe", bienSo),
                        new XElement("ChuXe", !string.IsNullOrEmpty(xe?.HoTenChuXe) ? xe.HoTenChuXe : (khachHang?.HoTen ?? "Khách hàng thân thiết")),
                        new XElement("SoDienThoai", !string.IsNullOrEmpty(xe?.SoDienThoai) ? xe.SoDienThoai : (khachHang?.SoDienThoai ?? "N/A")),
                        new XElement("HangXe", xe?.HangXe ?? "Toyota"),
                        new XElement("DongXe", xe?.DongXe ?? "Vios"),
                        new XElement("NamSanXuat", xe?.NamSanXuat ?? 2022),
                        new XElement("MauSac", xe?.MauSac ?? "Trắng"),
                        new XElement("SoKhung", xe?.SoKhung ?? "VIN-888999777"),
                        new XElement("SoOdo", xe?.SoOdo ?? 25000)
                    ),
                    new XElement("LichSuBaoDuong", danhSachLanBaoDuong),
                    new XElement("ThoiGianXuatXML", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"))
                )
            );

            return doc;
        }

        [HttpGet("so-bao-duong/{bienSo}/export-xml")]
        public async Task<IActionResult> ExportSoBaoDuongXml(string bienSo)
        {
            var doc = await TaoXDocumentSoBaoDuong(bienSo);
            if (doc == null)
            {
                return NotFound(new { message = $"Không tìm thấy thông tin hoặc lịch sử bảo dưỡng của xe biển số {bienSo}" });
            }

            var memoryStream = new MemoryStream();
            using (var writer = XmlWriter.Create(memoryStream, new XmlWriterSettings { Indent = true, Encoding = Encoding.UTF8 }))
            {
                doc.Save(writer);
            }
            memoryStream.Position = 0;

            return File(memoryStream, "application/xml", $"SoBaoDuong_{bienSo.Replace(" ", "_")}.xml");
        }

        [HttpGet("so-bao-duong/{bienSo}/in-so-bao-duong-html")]
        public async Task<IActionResult> InSoBaoDuongXslt(string bienSo)
        {
            var doc = await TaoXDocumentSoBaoDuong(bienSo);
            if (doc == null)
            {
                return NotFound($"<h3>Không tìm thấy lịch sử bảo dưỡng của xe biển số: {bienSo}</h3>");
            }

            var xsltPath = Path.Combine(GetXmlDirectory(), "SoBaoDuong.xslt");
            if (!System.IO.File.Exists(xsltPath))
            {
                return BadRequest("<h3>Không tìm thấy tệp XSLT sổ bảo dưỡng (SoBaoDuong.xslt)</h3>");
            }

            var transform = new XslCompiledTransform();
            transform.Load(xsltPath);

            using var stringWriter = new StringWriter();
            using (var xmlReader = doc.CreateReader())
            {
                transform.Transform(xmlReader, null, stringWriter);
            }

            return Content(stringWriter.ToString(), "text/html", Encoding.UTF8);
        }

        [HttpPost("so-bao-duong/truy-van-xpath")]
        public async Task<IActionResult> TruyVanXPath([FromBody] XPathRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.BienSoXe) || string.IsNullOrWhiteSpace(request.BieuThucXPath))
            {
                return BadRequest(new { thanhCong = false, thongDiep = "Vui lòng cung cấp biển số xe và biểu thức XPath cần truy vấn." });
            }

            var doc = await TaoXDocumentSoBaoDuong(request.BienSoXe);
            if (doc == null)
            {
                return NotFound(new { thanhCong = false, thongDiep = $"Không tìm thấy dữ liệu xe {request.BienSoXe}" });
            }

            try
            {
                var navigator = doc.CreateNavigator();
                var nodeIterator = navigator.Select(request.BieuThucXPath);

                var ketQuaList = new List<object>();
                while (nodeIterator.MoveNext())
                {
                    var current = nodeIterator.Current;
                    if (current != null)
                    {
                        ketQuaList.Add(new
                        {
                            TenNode = current.Name,
                            GiaTri = current.Value,
                            OuterXml = current.OuterXml
                        });
                    }
                }

                return Ok(new
                {
                    thanhCong = true,
                    bieuThucXPath = request.BieuThucXPath,
                    soKetQua = ketQuaList.Count,
                    ketQua = ketQuaList
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    thanhCong = false,
                    thongDiep = $"Lỗi cú pháp XPath: {ex.Message}"
                });
            }
        }

        [HttpGet("thong-ke")]
        public async Task<IActionResult> GetThongKeXml()
        {
            var tongLenh = await _db.LenhSuaChuas.CountAsync();
            var tongPhuTung = await _db.KhoPhuTungs.CountAsync();
            var tongXe = await _db.Xes.CountAsync();

            var xsdPath = Path.Combine(GetXmlDirectory(), "PhuTungSchema.xsd");
            var xsltHoaDonPath = Path.Combine(GetXmlDirectory(), "MauHoaDon.xslt");
            var xsltSoBaoDuongPath = Path.Combine(GetXmlDirectory(), "SoBaoDuong.xslt");

            return Ok(new
            {
                thanhCong = true,
                module1_HoaDon = new
                {
                    ten = "Hóa Đơn Điện Tử XML & XSLT",
                    soLuongHoaDonCoTheXuat = tongLenh,
                    xsltDaSanSang = System.IO.File.Exists(xsltHoaDonPath)
                },
                module2_KhoPhuTung = new
                {
                    ten = "Kho Phụ Tùng XSD & XML Import/Export",
                    soPhuTungHienTai = tongPhuTung,
                    xsdSchemaDaSanSang = System.IO.File.Exists(xsdPath)
                },
                module3_SoBaoDuong = new
                {
                    ten = "Sổ Bảo Dưỡng Điện Tử XML & XPath Engine",
                    soXeCoTheTruyXuat = tongXe,
                    xsltSoBaoDuongDaSanSang = System.IO.File.Exists(xsltSoBaoDuongPath)
                }
            });
        }

        #endregion
    }
}
