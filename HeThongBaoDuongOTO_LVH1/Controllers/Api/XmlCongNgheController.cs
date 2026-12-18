using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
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

        private IActionResult ServeXmlAssetFile(string fileName, string contentType)
        {
            var filePath = Path.Combine(GetXmlDirectory(), fileName);
            if (!System.IO.File.Exists(filePath)) return NotFound($"Không tìm thấy file {fileName}");
            return PhysicalFile(filePath, contentType, fileName);
        }

        private static FileStreamResult XmlDocumentToDownload(XDocument doc, string downloadName)
        {
            var memoryStream = new MemoryStream();
            using (var writer = XmlWriter.Create(memoryStream, new XmlWriterSettings { Indent = true, Encoding = new UTF8Encoding(false) }))
            {
                doc.Save(writer);
            }
            memoryStream.Position = 0;
            return new FileStreamResult(memoryStream, "application/xml")
            {
                FileDownloadName = downloadName
            };
        }

        private async Task<string> DocNoiDungXmlTuRequestAsync()
        {
            string raw = string.Empty;
            if (Request.HasFormContentType)
            {
                var form = await Request.ReadFormAsync();
                var fileXml = form.Files.GetFile("fileXml") ?? form.Files.FirstOrDefault();
                if (fileXml != null && fileXml.Length > 0)
                {
                    using var reader = new StreamReader(fileXml.OpenReadStream(), Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
                    raw = await reader.ReadToEndAsync();
                }
                else if (form.TryGetValue("rawXmlContent", out var rawVal))
                {
                    raw = rawVal.ToString();
                }
            }
            else
            {
                using var bodyReader = new StreamReader(Request.Body, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
                var bodyText = await bodyReader.ReadToEndAsync();
                if (!string.IsNullOrWhiteSpace(bodyText))
                {
                    var trimmed = bodyText.Trim();
                    if (trimmed.StartsWith("\""))
                    {
                        try
                        {
                            raw = JsonSerializer.Deserialize<string>(trimmed) ?? string.Empty;
                        }
                        catch
                        {
                            raw = bodyText;
                        }
                    }
                    else if (trimmed.StartsWith("{"))
                    {
                        try
                        {
                            using var jsonDoc = JsonDocument.Parse(trimmed);
                            if (jsonDoc.RootElement.TryGetProperty("xml", out var xmlProp))
                                raw = xmlProp.GetString() ?? string.Empty;
                            else if (jsonDoc.RootElement.TryGetProperty("xmlContent", out var xmlContentProp))
                                raw = xmlContentProp.GetString() ?? string.Empty;
                        }
                        catch
                        {
                            raw = bodyText;
                        }
                    }
                    else
                    {
                        raw = bodyText;
                    }
                }
            }

            return raw.TrimStart('\uFEFF', '\u200B').Trim();
        }

        private IActionResult? KiemDinhXmlTheoXsd(string xmlContent, string? targetNamespace, string xsdFileName, string expectedRootName)
        {
            if (string.IsNullOrWhiteSpace(xmlContent))
            {
                return BadRequest(new { thanhCong = false, thongDiep = "Vui lòng chọn file XML hoặc gửi nội dung XML hợp lệ." });
            }

            var xsdPath = Path.Combine(GetXmlDirectory(), xsdFileName);
            if (!System.IO.File.Exists(xsdPath))
            {
                return StatusCode(500, new { thanhCong = false, thongDiep = $"Không tìm thấy lược đồ {xsdFileName} để kiểm tra hợp lệ." });
            }

            XDocument parsedDoc;
            try
            {
                parsedDoc = XDocument.Parse(xmlContent);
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

            if (parsedDoc.Root == null || parsedDoc.Root.Name.LocalName != expectedRootName)
            {
                return BadRequest(new
                {
                    thanhCong = false,
                    thongDiep = $"Thẻ gốc XML phải là <{expectedRootName}> theo lược đồ {xsdFileName}!",
                    soLoi = 1,
                    chiTietLoi = new[] { $"Thẻ gốc hiện tại là <{parsedDoc.Root?.Name.LocalName ?? "trống"}>, không khớp <{expectedRootName}>." }
                });
            }

            var danhSachLoiXsd = new List<string>();
            var schemaSet = new XmlSchemaSet();
            schemaSet.Add(string.IsNullOrEmpty(targetNamespace) ? null : targetNamespace, xsdPath);

            var settings = new XmlReaderSettings
            {
                ValidationType = ValidationType.Schema,
                Schemas = schemaSet
            };
            settings.ValidationEventHandler += (_, e) =>
            {
                danhSachLoiXsd.Add($"[Dòng {e.Exception?.LineNumber}, Cột {e.Exception?.LinePosition}] {e.Message}");
            };

            try
            {
                using var stringReader = new StringReader(xmlContent);
                using var xmlReader = XmlReader.Create(stringReader, settings);
                while (xmlReader.Read()) { }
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
                    thongDiep = $"Tệp XML không tuân thủ lược đồ {xsdFileName}! Nhập thất bại.",
                    soLoi = danhSachLoiXsd.Count,
                    chiTietLoi = danhSachLoiXsd
                });
            }

            return null;
        }

        private static DateTime ParseNgayVn(string? rawDate)
        {
            if (string.IsNullOrWhiteSpace(rawDate)) return DateTime.Now;
            var formats = new[] { "dd/MM/yyyy HH:mm:ss", "dd/MM/yyyy HH:mm", "dd/MM/yyyy", "yyyy-MM-ddTHH:mm:ss", "yyyy-MM-dd" };
            if (DateTime.TryParseExact(rawDate.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            {
                return dt;
            }
            return DateTime.TryParse(rawDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt) ? dt : DateTime.Now;
        }

        private async Task<KhachHang?> LayHoacTaoKhachHangAsync(string hoTen, string soDienThoai, string? diaChi)
        {
            var sdt = (soDienThoai ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(sdt) || sdt.Equals("N/A", StringComparison.OrdinalIgnoreCase) || sdt == "Chưa cập nhật")
            {
                return null;
            }

            var kh = await _db.KhachHangs.FirstOrDefaultAsync(k => k.SoDienThoai == sdt);
            if (kh != null)
            {
                if (!string.IsNullOrWhiteSpace(hoTen)) kh.HoTen = hoTen.Trim();
                if (!string.IsNullOrWhiteSpace(diaChi)) kh.DiaChi = diaChi.Trim();
                return kh;
            }

            string maKh;
            do
            {
                maKh = $"KH-{Random.Shared.Next(100, 9999)}";
            } while (await _db.KhachHangs.AnyAsync(k => k.MaKH == maKh));

            kh = new KhachHang
            {
                MaKH = maKh,
                HoTen = string.IsNullOrWhiteSpace(hoTen) ? "Khách hàng XML" : hoTen.Trim(),
                SoDienThoai = sdt,
                DiaChi = string.IsNullOrWhiteSpace(diaChi) ? "Hà Nội" : diaChi.Trim(),
                HangThanhVien = "Thân thiết",
                TongChiTieu = 0,
                NgayTao = DateTime.Now
            };
            _db.KhachHangs.Add(kh);
            await _db.SaveChangesAsync();
            return kh;
        }

        private async Task<(Xe xe, bool laTaoMoi)> LayHoacTaoXeAsync(
            string bienSo, int? khachHangId, string hoTenChuXe, string soDienThoai,
            string hangXe, string dongXe, int namSanXuat, string mauSac, string? soKhung, int soOdo)
        {
            var bs = bienSo.Trim();
            var xe = await _db.Xes.FirstOrDefaultAsync(x => x.BienSoXe == bs);
            if (xe != null)
            {
                if (khachHangId.HasValue) xe.KhachHangId = khachHangId;
                if (!string.IsNullOrWhiteSpace(hangXe)) xe.HangXe = hangXe.Trim();
                if (!string.IsNullOrWhiteSpace(dongXe)) xe.DongXe = dongXe.Trim();
                if (namSanXuat >= 1980) xe.NamSanXuat = namSanXuat;
                if (!string.IsNullOrWhiteSpace(mauSac)) xe.MauSac = mauSac.Trim();
                if (!string.IsNullOrWhiteSpace(soKhung) && soKhung != "N/A") xe.SoKhung = soKhung.Trim();
                if (soOdo > 0) xe.SoOdo = soOdo;
                if (!string.IsNullOrWhiteSpace(hoTenChuXe)) xe.HoTenChuXe = hoTenChuXe.Trim();
                if (!string.IsNullOrWhiteSpace(soDienThoai) && soDienThoai != "N/A") xe.SoDienThoai = soDienThoai.Trim();
                await _db.SaveChangesAsync();
                return (xe, false);
            }

            xe = new Xe
            {
                BienSoXe = bs,
                KhachHangId = khachHangId,
                HangXe = string.IsNullOrWhiteSpace(hangXe) ? "Ô tô" : hangXe.Trim(),
                DongXe = string.IsNullOrWhiteSpace(dongXe) ? "Tiêu chuẩn" : dongXe.Trim(),
                NamSanXuat = namSanXuat >= 1980 ? namSanXuat : 2022,
                MauSac = string.IsNullOrWhiteSpace(mauSac) ? "Trắng" : mauSac.Trim(),
                SoKhung = string.IsNullOrWhiteSpace(soKhung) || soKhung == "N/A" ? null : soKhung.Trim(),
                SoOdo = Math.Max(0, soOdo),
                HoTenChuXe = string.IsNullOrWhiteSpace(hoTenChuXe) ? "Khách hàng XML" : hoTenChuXe.Trim(),
                SoDienThoai = string.IsNullOrWhiteSpace(soDienThoai) ? "Chưa cập nhật" : soDienThoai.Trim(),
                NgayTiepNhan = DateTime.Now
            };
            _db.Xes.Add(xe);
            await _db.SaveChangesAsync();
            return (xe, true);
        }

        private async Task<int?> TimKhoangIdAsync(string? tenKhoang)
        {
            if (string.IsNullOrWhiteSpace(tenKhoang)) return null;
            var kw = tenKhoang.Trim();
            var khoang = await _db.KhoangSuaChuas.FirstOrDefaultAsync(k =>
                k.TenKhoang.Contains(kw) || kw.Contains(k.TenKhoang));
            return khoang?.Id;
        }

        #region MODULE 1: HÓA ĐƠN & LỆNH SỬA CHỮA (XML, XSD, XSLT 2 CHIỀU)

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

            var hoaDonDb = await _db.HoaDons
                .Where(h => h.LenhSuaChuaId == lenh.Id)
                .OrderByDescending(h => h.Id)
                .FirstOrDefaultAsync();

            var doc = new XDocument(
                new XDeclaration("1.0", "utf-8", "yes"),
                new XElement("HoaDonDienTu",
                    new XElement("ThongTinChung",
                        new XElement("MaHoaDon", hoaDonDb?.MaHoaDon ?? $"HD-{lenh.MaLenh}"),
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
            return XmlDocumentToDownload(doc, $"HoaDon_{maLenh}.xml");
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
        public IActionResult GetMauXsltHoaDon() => ServeXmlAssetFile("MauHoaDon.xslt", "text/xml");

        [HttpGet("hoadon/schema-xsd")]
        public IActionResult GetHoaDonSchemaXsd() => ServeXmlAssetFile("HoaDonSchema.xsd", "application/xml");

        [HttpGet("hoadon/mau-xml")]
        public IActionResult GetMauXmlHoaDon() => ServeXmlAssetFile("MauHoaDonImport.xml", "application/xml");

        [HttpPost("hoadon/import-xml")]
        public async Task<IActionResult> ImportHoaDonXml()
        {
            var xmlContent = await DocNoiDungXmlTuRequestAsync();
            var validationError = KiemDinhXmlTheoXsd(xmlContent, null, "HoaDonSchema.xsd", "HoaDonDienTu");
            if (validationError != null) return validationError;

            var doc = XDocument.Parse(xmlContent);
            var ttChung = doc.Root!.Element("ThongTinChung")!;
            var khElem = doc.Root.Element("KhachHang")!;
            var xeElem = doc.Root.Element("Xe")!;
            var lenhElem = doc.Root.Element("LenhSuaChua")!;

            var maHoaDon = ttChung.Element("MaHoaDon")!.Value.Trim();
            var ngayLap = ParseNgayVn(ttChung.Element("NgayLap")?.Value);

            var hoTenKh = khElem.Element("HoTen")!.Value.Trim();
            var sdtKh = khElem.Element("SoDienThoai")!.Value.Trim();
            var diaChiKh = khElem.Element("DiaChi")?.Value?.Trim();

            var bienSoXe = xeElem.Element("BienSoXe")!.Value.Trim();
            var hangXeDongXe = xeElem.Element("HangXeDongXe")!.Value.Trim();
            var soKhung = xeElem.Element("SoKhung")?.Value?.Trim();
            int soOdo = int.TryParse(xeElem.Element("SoOdo")?.Value, out var odoVal) ? odoVal : 0;

            var parts = hangXeDongXe.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            var hangXe = parts.Length > 0 ? parts[0] : hangXeDongXe;
            var dongXe = parts.Length > 1 ? parts[1] : hangXeDongXe;

            var maLenh = lenhElem.Element("MaLenh")!.Value.Trim();
            var khoang = lenhElem.Element("KhoangSuaChua")?.Value?.Trim() ?? "Khoang 1 - Cầu nâng 4 trụ";
            var ktv = lenhElem.Element("KyThuatVien")?.Value?.Trim() ?? "Trần Văn Bình";
            var ngayTiepNhan = ParseNgayVn(lenhElem.Element("NgayTiepNhan")?.Value);
            decimal tienDv = decimal.TryParse(lenhElem.Element("TienDichVu")?.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var dv) ? dv : 0;
            decimal tienVt = decimal.TryParse(lenhElem.Element("TienVatTu")?.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var vt) ? vt : 0;
            decimal thueVat = decimal.TryParse(lenhElem.Element("ThueVAT")?.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var vat) ? vat : 0;
            decimal tongTien = decimal.TryParse(lenhElem.Element("TongTien")?.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var tt) ? tt : (tienDv + tienVt + thueVat);

            var hangMucList = doc.XPathSelectElements("/HoaDonDienTu/ChiTietDichVu/Muc/TenMuc")
                .Select(e => e.Value.Trim())
                .Where(v => !string.IsNullOrWhiteSpace(v))
                .ToList();
            var hangMucDichVu = hangMucList.Any() ? string.Join("; ", hangMucList) : "Bảo dưỡng theo hóa đơn XML";

            var khach = await LayHoacTaoKhachHangAsync(hoTenKh, sdtKh, diaChiKh);
            var (xe, _) = await LayHoacTaoXeAsync(bienSoXe, khach?.Id, hoTenKh, sdtKh, hangXe, dongXe, 2022, "Trắng", soKhung, soOdo);
            var khoangId = await TimKhoangIdAsync(khoang);

            var lenh = await _db.LenhSuaChuas.FirstOrDefaultAsync(l => l.MaLenh == maLenh);
            string trangThaiLenh = lenh == null ? "Thêm mới" : "Cập nhật";
            if (lenh == null)
            {
                lenh = new LenhSuaChua
                {
                    MaLenh = maLenh,
                    XeId = xe.Id,
                    BienSoXe = xe.BienSoXe,
                    KhachHangId = khach?.Id,
                    HangXeDongXe = hangXeDongXe,
                    HoTenChuXe = hoTenKh,
                    SoDienThoai = sdtKh,
                    KhoangSuaChuaId = khoangId,
                    KhoangSuaChua = khoang,
                    KyThuatVien = ktv,
                    HangMucDichVu = hangMucDichVu,
                    SoOdoVao = soOdo,
                    TienDichVu = tienDv,
                    TienVatTu = tienVt,
                    ThueVAT = thueVat,
                    TongTien = tongTien,
                    NgayTiepNhan = ngayTiepNhan,
                    NgayHoanThanh = ngayLap,
                    TrangThai = "Đã xuất xưởng"
                };
                _db.LenhSuaChuas.Add(lenh);
            }
            else
            {
                lenh.XeId = xe.Id;
                lenh.BienSoXe = xe.BienSoXe;
                lenh.KhachHangId = khach?.Id;
                lenh.HangXeDongXe = hangXeDongXe;
                lenh.HoTenChuXe = hoTenKh;
                lenh.SoDienThoai = sdtKh;
                lenh.KhoangSuaChuaId = khoangId ?? lenh.KhoangSuaChuaId;
                lenh.KhoangSuaChua = khoang;
                lenh.KyThuatVien = ktv;
                lenh.HangMucDichVu = hangMucDichVu;
                lenh.TienDichVu = tienDv;
                lenh.TienVatTu = tienVt;
                lenh.ThueVAT = thueVat;
                lenh.TongTien = tongTien;
                lenh.NgayHoanThanh ??= ngayLap;
            }
            await _db.SaveChangesAsync();

            var hoaDon = await _db.HoaDons.FirstOrDefaultAsync(h => h.MaHoaDon == maHoaDon);
            string trangThaiHd = hoaDon == null ? "Thêm mới" : "Cập nhật";
            var thuNgan = await _db.NhanViens.FirstOrDefaultAsync(n => n.ChucVu.Contains("Thu ngân") || n.MaNV == "NV-006")
                          ?? await _db.NhanViens.FirstOrDefaultAsync();

            if (hoaDon == null)
            {
                hoaDon = new HoaDon
                {
                    MaHoaDon = maHoaDon,
                    LenhSuaChuaId = lenh.Id,
                    KhachHangId = khach?.Id,
                    NgayLap = ngayLap,
                    NhanVienThuNganId = thuNgan?.Id,
                    HinhThucThanhToan = "XML Đồng bộ",
                    TongTienGoc = tienDv + tienVt,
                    TienGiam = 0,
                    ThueVAT = thueVat,
                    TongTienDaThu = tongTien,
                    TrangThai = "Đã thanh toán"
                };
                _db.HoaDons.Add(hoaDon);
            }
            else
            {
                hoaDon.LenhSuaChuaId = lenh.Id;
                hoaDon.KhachHangId = khach?.Id;
                hoaDon.NgayLap = ngayLap;
                hoaDon.TongTienGoc = tienDv + tienVt;
                hoaDon.ThueVAT = thueVat;
                hoaDon.TongTienDaThu = tongTien;
                hoaDon.TrangThai = "Đã thanh toán";
            }

            if (khach != null && trangThaiHd == "Thêm mới")
            {
                khach.TongChiTieu += tongTien;
            }

            await _db.SaveChangesAsync();

            return Ok(new
            {
                thanhCong = true,
                thongDiep = $"Xác thực HoaDonSchema.xsd thành công! Đã {trangThaiHd.ToLower()} hóa đơn {maHoaDon} vào SQL Server.",
                maHoaDon,
                maLenh,
                bienSoXe,
                tongTien,
                hanhDongHoaDon = trangThaiHd,
                hanhDongLenh = trangThaiLenh
            });
        }

        #endregion

        #region MODULE 2: KHO PHỤ TÙNG (XSD SCHEMA VALIDATION & IMPORT/EXPORT)

        [HttpGet("phutung/schema-xsd")]
        public IActionResult GetPhuTungSchemaXsd() => ServeXmlAssetFile("PhuTungSchema.xsd", "application/xml");

        [HttpGet("phutung/mau-xml")]
        public IActionResult GetMauXmlPhuTung() => ServeXmlAssetFile("MauPhuTungImport.xml", "application/xml");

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
            return XmlDocumentToDownload(doc, $"KhoPhuTung_Export_{DateTime.Now:yyyyMMdd_HHmm}.xml");
        }

        [HttpPost("phutung/import-xml")]
        public async Task<IActionResult> ImportPhuTungXml()
        {
            var xmlContent = await DocNoiDungXmlTuRequestAsync();
            var validationError = KiemDinhXmlTheoXsd(xmlContent, "http://autocarepro.vn/xml/phutung", "PhuTungSchema.xsd", "DanhSachPhuTung");
            if (validationError != null) return validationError;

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
                decimal giaNhap = decimal.TryParse(ptElem.Element(ns + "DonGiaNhap")?.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal gn) ? gn : 0;
                decimal giaBan = decimal.TryParse(ptElem.Element(ns + "DonGiaBan")?.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal gb) ? gb : 0;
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

        #region MODULE 3: SỔ BẢO DƯỠNG ĐIỆN TỬ (XML, XSD, XSLT & XPATH 2 CHIỀU)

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
                return NotFound(new { message = $"Không tìm thấy xe có biển số {bienSo}" });
            }
            return XmlDocumentToDownload(doc, $"SoBaoDuong_{bienSo.Replace(" ", "_")}.xml");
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

        [HttpGet("so-bao-duong/schema-xsd")]
        public IActionResult GetSoBaoDuongSchemaXsd() => ServeXmlAssetFile("SoBaoDuongSchema.xsd", "application/xml");

        [HttpGet("so-bao-duong/mau-xml")]
        public IActionResult GetMauXmlSoBaoDuong() => ServeXmlAssetFile("MauSoBaoDuongImport.xml", "application/xml");

        [HttpPost("so-bao-duong/import-xml")]
        public async Task<IActionResult> ImportSoBaoDuongXml()
        {
            var xmlContent = await DocNoiDungXmlTuRequestAsync();
            var validationError = KiemDinhXmlTheoXsd(xmlContent, null, "SoBaoDuongSchema.xsd", "SoBaoDuongDienTu");
            if (validationError != null) return validationError;

            var doc = XDocument.Parse(xmlContent);
            var xeElem = doc.XPathSelectElement("/SoBaoDuongDienTu/ThongTinXe")!;

            var bienSo = xeElem.Element("BienSoXe")!.Value.Trim();
            var chuXe = xeElem.Element("ChuXe")!.Value.Trim();
            var sdt = xeElem.Element("SoDienThoai")?.Value?.Trim() ?? "N/A";
            var hangXe = xeElem.Element("HangXe")!.Value.Trim();
            var dongXe = xeElem.Element("DongXe")!.Value.Trim();
            int namSx = int.TryParse(xeElem.Element("NamSanXuat")?.Value, out var n) ? n : 2022;
            var mauSac = xeElem.Element("MauSac")?.Value?.Trim() ?? "Trắng";
            var soKhung = xeElem.Element("SoKhung")?.Value?.Trim();
            int soOdo = int.TryParse(xeElem.Element("SoOdo")?.Value, out var odo) ? odo : 0;

            var khach = await LayHoacTaoKhachHangAsync(chuXe, sdt, null);
            var (xe, xeMoi) = await LayHoacTaoXeAsync(bienSo, khach?.Id, chuXe, sdt, hangXe, dongXe, namSx, mauSac, soKhung, soOdo);

            var cacLan = doc.XPathSelectElements("/SoBaoDuongDienTu/LichSuBaoDuong/LanBaoDuong").ToList();
            int themMoiLenh = 0;
            int capNhatLenh = 0;

            foreach (var lanElem in cacLan)
            {
                var maLenh = lanElem.Element("MaLenh")!.Value.Trim();
                var ngayTiepNhan = ParseNgayVn(lanElem.Element("NgayTiepNhan")?.Value);
                var khoang = lanElem.Element("KhoangSuaChua")?.Value?.Trim() ?? "Khoang 1 - Cầu nâng 4 trụ";
                var ktv = lanElem.Element("KyThuatVien")?.Value?.Trim() ?? "Trần Văn Bình";
                var hangMuc = lanElem.Element("HangMuc")?.Value?.Trim();
                if (string.IsNullOrWhiteSpace(hangMuc)) hangMuc = "Bảo dưỡng định kỳ";
                decimal tienDv = decimal.TryParse(lanElem.Element("TienDichVu")?.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var dv) ? dv : 0;
                decimal tienVt = decimal.TryParse(lanElem.Element("TienVatTu")?.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var vt) ? vt : 0;
                decimal thueVat = decimal.TryParse(lanElem.Element("ThueVAT")?.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var vat) ? vat : 0;
                decimal tongTien = decimal.TryParse(lanElem.Element("TongTien")?.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var tt) ? tt : (tienDv + tienVt + thueVat);
                var trangThai = lanElem.Element("TrangThai")?.Value?.Trim() ?? "Đã xuất xưởng";
                var khoangId = await TimKhoangIdAsync(khoang);

                var lenhExist = await _db.LenhSuaChuas.FirstOrDefaultAsync(l => l.MaLenh == maLenh);
                if (lenhExist != null)
                {
                    lenhExist.XeId = xe.Id;
                    lenhExist.BienSoXe = xe.BienSoXe;
                    lenhExist.KhachHangId = khach?.Id ?? lenhExist.KhachHangId;
                    lenhExist.HangXeDongXe = $"{hangXe} {dongXe}".Trim();
                    lenhExist.HoTenChuXe = chuXe;
                    lenhExist.SoDienThoai = sdt == "N/A" ? lenhExist.SoDienThoai : sdt;
                    lenhExist.KhoangSuaChuaId = khoangId ?? lenhExist.KhoangSuaChuaId;
                    lenhExist.KhoangSuaChua = khoang;
                    lenhExist.KyThuatVien = ktv;
                    lenhExist.HangMucDichVu = hangMuc;
                    lenhExist.TienDichVu = tienDv;
                    lenhExist.TienVatTu = tienVt;
                    lenhExist.ThueVAT = thueVat;
                    lenhExist.TongTien = tongTien;
                    lenhExist.TrangThai = trangThai;
                    capNhatLenh++;
                }
                else
                {
                    _db.LenhSuaChuas.Add(new LenhSuaChua
                    {
                        MaLenh = maLenh,
                        XeId = xe.Id,
                        BienSoXe = xe.BienSoXe,
                        KhachHangId = khach?.Id,
                        HangXeDongXe = $"{hangXe} {dongXe}".Trim(),
                        HoTenChuXe = chuXe,
                        SoDienThoai = sdt == "N/A" ? "Chưa cập nhật" : sdt,
                        KhoangSuaChuaId = khoangId,
                        KhoangSuaChua = khoang,
                        KyThuatVien = ktv,
                        HangMucDichVu = hangMuc,
                        SoOdoVao = soOdo,
                        TienDichVu = tienDv,
                        TienVatTu = tienVt,
                        ThueVAT = thueVat,
                        TongTien = tongTien,
                        NgayTiepNhan = ngayTiepNhan,
                        TrangThai = trangThai
                    });
                    themMoiLenh++;
                }
            }

            await _db.SaveChangesAsync();

            return Ok(new
            {
                thanhCong = true,
                thongDiep = $"Xác thực SoBaoDuongSchema.xsd thành công! Đã đồng bộ hồ sơ xe {bienSo} và {cacLan.Count} lần bảo dưỡng vào SQL Server.",
                bienSoXe = bienSo,
                xeHanhDong = xeMoi ? "Thêm mới" : "Cập nhật",
                tongSoLanBaoDuong = cacLan.Count,
                themMoiLenh,
                capNhatLenh
            });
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

            var xmlDir = GetXmlDirectory();

            return Ok(new
            {
                thanhCong = true,
                module1_HoaDon = new
                {
                    ten = "Hóa Đơn Điện Tử XML, XSD & XSLT",
                    soLuongHoaDonCoTheXuat = tongLenh,
                    xsltDaSanSang = System.IO.File.Exists(Path.Combine(xmlDir, "MauHoaDon.xslt")),
                    xsdDaSanSang = System.IO.File.Exists(Path.Combine(xmlDir, "HoaDonSchema.xsd"))
                },
                module2_KhoPhuTung = new
                {
                    ten = "Kho Phụ Tùng XSD & XML Import/Export",
                    soPhuTungHienTai = tongPhuTung,
                    xsdSchemaDaSanSang = System.IO.File.Exists(Path.Combine(xmlDir, "PhuTungSchema.xsd"))
                },
                module3_SoBaoDuong = new
                {
                    ten = "Sổ Bảo Dưỡng Điện Tử XML, XSD & XPath Engine",
                    soXeCoTheTruyXuat = tongXe,
                    xsltSoBaoDuongDaSanSang = System.IO.File.Exists(Path.Combine(xmlDir, "SoBaoDuong.xslt")),
                    xsdDaSanSang = System.IO.File.Exists(Path.Combine(xmlDir, "SoBaoDuongSchema.xsd"))
                }
            });
        }

        #endregion
    }
}
