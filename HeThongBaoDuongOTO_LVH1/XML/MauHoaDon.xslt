<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes" doctype-public="about:blank"/>

  <xsl:template match="/HoaDonDienTu">
    <html lang="vi">
      <head>
        <meta charset="utf-8"/>
        <title>Hóa Đơn Dịch Vụ - <xsl:value-of select="ThongTinChung/MaHoaDon"/></title>
        <style>
          @page { size: A4; margin: 15mm; }
          body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            color: #1e293b;
            background-color: #f8fafc;
            margin: 0;
            padding: 20px;
          }
          .invoice-box {
            max-width: 850px;
            margin: auto;
            padding: 30px;
            background: #ffffff;
            border: 1px solid #e2e8f0;
            border-radius: 12px;
            box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.1);
          }
          .header-table {
            width: 100%;
            margin-bottom: 25px;
            border-bottom: 2px solid #2563eb;
            padding-bottom: 15px;
          }
          .garage-name {
            font-size: 24px;
            font-weight: 800;
            color: #1e3a8a;
            letter-spacing: -0.5px;
          }
          .garage-sub {
            font-size: 13px;
            color: #64748b;
            margin-top: 4px;
          }
          .invoice-title {
            text-align: right;
          }
          .invoice-badge {
            display: inline-block;
            background: #dbeafe;
            color: #1d4ed8;
            font-weight: 700;
            font-size: 12px;
            padding: 4px 10px;
            border-radius: 6px;
            text-transform: uppercase;
          }
          .invoice-code {
            font-size: 20px;
            font-weight: 700;
            color: #0f172a;
            margin-top: 5px;
          }
          .grid-info {
            display: table;
            width: 100%;
            margin-bottom: 25px;
          }
          .col-info {
            display: table-cell;
            width: 50%;
            vertical-align: top;
            padding: 12px;
            background: #f1f5f9;
            border-radius: 8px;
          }
          .col-info:first-child {
            margin-right: 10px;
          }
          .info-title {
            font-size: 12px;
            font-weight: 700;
            text-transform: uppercase;
            color: #475569;
            border-bottom: 1px solid #cbd5e1;
            padding-bottom: 6px;
            margin-bottom: 8px;
          }
          .info-row {
            font-size: 13px;
            margin-bottom: 6px;
          }
          .info-label {
            font-weight: 600;
            color: #334155;
            display: inline-block;
            width: 120px;
          }
          .data-table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 15px;
            margin-bottom: 25px;
          }
          .data-table th {
            background: #0f172a;
            color: #ffffff;
            font-size: 12px;
            font-weight: 600;
            text-transform: uppercase;
            padding: 10px 12px;
            text-align: left;
          }
          .data-table td {
            padding: 10px 12px;
            border-bottom: 1px solid #e2e8f0;
            font-size: 13px;
          }
          .data-table tr:nth-child(even) {
            background-color: #f8fafc;
          }
          .text-right { text-align: right; }
          .text-center { text-align: center; }
          .summary-table {
            width: 320px;
            margin-left: auto;
            border-collapse: collapse;
          }
          .summary-table td {
            padding: 6px 12px;
            font-size: 13px;
          }
          .total-row td {
            font-size: 16px;
            font-weight: 800;
            color: #1e3a8a;
            border-top: 2px solid #0f172a;
            padding-top: 10px;
          }
          .footer-sign {
            margin-top: 40px;
            width: 100%;
          }
          .sign-col {
            display: table-cell;
            width: 50%;
            text-align: center;
            vertical-align: top;
          }
          .sign-title {
            font-size: 14px;
            font-weight: 700;
            color: #0f172a;
          }
          .sign-note {
            font-size: 12px;
            color: #64748b;
            font-style: italic;
            margin-top: 2px;
          }
          .sign-space {
            height: 70px;
          }
          .xml-stamp {
            display: inline-block;
            border: 2px dashed #10b981;
            color: #059669;
            padding: 6px 12px;
            border-radius: 8px;
            font-size: 11px;
            font-weight: 700;
            margin-top: 15px;
          }
          .no-print {
            text-align: center;
            margin-bottom: 20px;
          }
          .btn-print {
            background: #2563eb;
            color: white;
            border: none;
            padding: 10px 20px;
            border-radius: 8px;
            font-weight: 600;
            cursor: pointer;
          }
          @media print {
            body { background: white; padding: 0; }
            .invoice-box { border: none; box-shadow: none; padding: 0; }
            .no-print { display: none; }
          }
        </style>
      </head>
      <body>
        <div class="no-print">
          <button class="btn-print" onclick="window.print()">🖨️ In Hóa Đơn Này</button>
          <button class="btn-print" style="background:#475569; margin-left: 10px;" onclick="window.close()">Đóng Cửa Sổ</button>
        </div>

        <div class="invoice-box">
          <!-- HEADER -->
          <table class="header-table">
            <tr>
              <td style="vertical-align: top;">
                <div class="garage-name">🚗 <xsl:value-of select="ThongTinChung/TenGara"/></div>
                <div class="garage-sub">📍 Địa chỉ: <xsl:value-of select="ThongTinChung/DiaChiGara"/></div>
                <div class="garage-sub">📞 Hotline: <xsl:value-of select="ThongTinChung/Hotline"/> | MST: <xsl:value-of select="ThongTinChung/MaSoThue"/></div>
              </td>
              <td class="invoice-title" style="vertical-align: top;">
                <div class="invoice-badge">Hóa Đơn Dịch Vụ Điện Tử (XML)</div>
                <div class="invoice-code"><xsl:value-of select="ThongTinChung/MaHoaDon"/></div>
                <div class="garage-sub">Ngày lập: <xsl:value-of select="ThongTinChung/NgayLap"/></div>
              </td>
            </tr>
          </table>

          <!-- THÔNG TIN KHÁCH HÀNG & XE -->
          <div class="grid-info">
            <div class="col-info" style="margin-right: 15px;">
              <div class="info-title">👤 Thông Tin Khách Hàng</div>
              <div class="info-row"><span class="info-label">Họ và tên:</span> <strong><xsl:value-of select="KhachHang/HoTen"/></strong></div>
              <div class="info-row"><span class="info-label">Số điện thoại:</span> <xsl:value-of select="KhachHang/SoDienThoai"/></div>
              <div class="info-row"><span class="info-label">Địa chỉ:</span> <xsl:value-of select="KhachHang/DiaChi"/></div>
            </div>
            <div class="col-info">
              <div class="info-title">🚘 Thông Tin Phương Tiện</div>
              <div class="info-row"><span class="info-label">Biển số xe:</span> <strong style="color: #2563eb;"><xsl:value-of select="Xe/BienSoXe"/></strong></div>
              <div class="info-row"><span class="info-label">Hãng &amp; Dòng xe:</span> <xsl:value-of select="Xe/HangXeDongXe"/></div>
              <div class="info-row"><span class="info-label">Kỹ thuật viên:</span> <xsl:value-of select="LenhSuaChua/KyThuatVien"/> (<xsl:value-of select="LenhSuaChua/KhoangSuaChua"/>)</div>
            </div>
          </div>

          <!-- BẢNG CHI TIẾT DỊCH VỤ & VẬT TƯ -->
          <table class="data-table">
            <thead>
              <tr>
                <th style="width: 40px;" class="text-center">STT</th>
                <th>Hạng Mục / Nội Dung Thực Hiện</th>
                <th style="width: 100px;">Loại Mục</th>
                <th style="width: 70px;" class="text-center">SL</th>
                <th style="width: 130px;" class="text-right">Đơn Giá (VNĐ)</th>
                <th style="width: 140px;" class="text-right">Thành Tiền (VNĐ)</th>
              </tr>
            </thead>
            <tbody>
              <xsl:for-each select="ChiTietDichVu/Muc">
                <tr>
                  <td class="text-center"><xsl:value-of select="position()"/></td>
                  <td><strong><xsl:value-of select="TenMuc"/></strong><br/><small style="color:#64748b;"><xsl:value-of select="GhiChu"/></small></td>
                  <td><xsl:value-of select="LoaiMuc"/></td>
                  <td class="text-center"><xsl:value-of select="SoLuong"/></td>
                  <td class="text-right"><xsl:value-of select="format-number(DonGia, '###,###,###')"/></td>
                  <td class="text-right"><strong><xsl:value-of select="format-number(ThanhTien, '###,###,###')"/></strong></td>
                </tr>
              </xsl:for-each>
            </tbody>
          </table>

          <!-- TỔNG KẾT CHI PHÍ -->
          <table class="summary-table">
            <tr>
              <td>Tiền dịch vụ / Công thợ:</td>
              <td class="text-right"><strong><xsl:value-of select="format-number(LenhSuaChua/TienDichVu, '###,###,###')"/> đ</strong></td>
            </tr>
            <tr>
              <td>Tiền phụ tùng thay thế:</td>
              <td class="text-right"><strong><xsl:value-of select="format-number(LenhSuaChua/TienVatTu, '###,###,###')"/> đ</strong></td>
            </tr>
            <tr>
              <td>Thuế VAT (10%):</td>
              <td class="text-right"><xsl:value-of select="format-number(LenhSuaChua/ThueVAT, '###,###,###')"/> đ</td>
            </tr>
            <tr class="total-row">
              <td>TỔNG THANH TOÁN:</td>
              <td class="text-right"><xsl:value-of select="format-number(LenhSuaChua/TongTien, '###,###,###')"/> VNĐ</td>
            </tr>
          </table>

          <!-- KÝ TÊN VÀ TEM XÁC THỰC XML -->
          <table class="footer-sign">
            <tr>
              <td class="sign-col">
                <div class="sign-title">KHÁCH HÀNG XÁC NHẬN</div>
                <div class="sign-note">(Ký và ghi rõ họ tên)</div>
                <div class="sign-space"></div>
                <div><strong><xsl:value-of select="KhachHang/HoTen"/></strong></div>
              </td>
              <td class="sign-col">
                <div class="sign-title">ĐẠI DIỆN GARAGE AUTOCARE PRO</div>
                <div class="sign-note">(Ký số &amp; đóng dấu điện tử)</div>
                <div class="xml-stamp">
                  ✔ ĐÃ KÝ ĐIỆN TỬ BẰNG XML SCHEMA<br/>
                  Mã tra cứu: <xsl:value-of select="ThongTinChung/MaTraCuuXML"/>
                </div>
              </td>
            </tr>
          </table>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
