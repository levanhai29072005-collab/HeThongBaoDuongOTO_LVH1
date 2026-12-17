<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes" doctype-public="about:blank"/>

  <xsl:template match="/SoBaoDuongDienTu">
    <html lang="vi">
      <head>
        <meta charset="utf-8"/>
        <title>Sổ Bảo Dưỡng Điện Tử XML - <xsl:value-of select="ThongTinXe/BienSoXe"/></title>
        <style>
          body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            color: #1e293b;
            background-color: #0f172a;
            margin: 0;
            padding: 30px 15px;
          }
          .container {
            max-width: 900px;
            margin: 0 auto;
            background: #ffffff;
            border-radius: 16px;
            overflow: hidden;
            box-shadow: 0 25px 50px -12px rgba(0, 0, 0, 0.35);
          }
          .hero-header {
            background: linear-gradient(135deg, #1e3a8a 0%, #3b82f6 100%);
            color: #ffffff;
            padding: 30px;
            position: relative;
          }
          .hero-title {
            font-size: 26px;
            font-weight: 800;
            letter-spacing: -0.5px;
            margin: 0 0 8px 0;
          }
          .hero-sub {
            font-size: 14px;
            opacity: 0.9;
          }
          .plate-box {
            display: inline-block;
            background: #ffffff;
            color: #1e293b;
            font-weight: 800;
            font-size: 22px;
            padding: 6px 18px;
            border-radius: 8px;
            border: 2px solid #0f172a;
            box-shadow: 0 4px 6px rgba(0,0,0,0.15);
            margin-top: 15px;
          }
          .specs-grid {
            display: grid;
            grid-template-columns: repeat(4, 1fr);
            gap: 15px;
            padding: 20px 30px;
            background: #f8fafc;
            border-bottom: 1px solid #e2e8f0;
          }
          .spec-card {
            background: #ffffff;
            padding: 12px;
            border-radius: 8px;
            border: 1px solid #e2e8f0;
          }
          .spec-label {
            font-size: 11px;
            text-transform: uppercase;
            color: #64748b;
            font-weight: 700;
          }
          .spec-value {
            font-size: 14px;
            font-weight: 700;
            color: #0f172a;
            margin-top: 4px;
          }
          .body-content {
            padding: 30px;
          }
          .section-heading {
            font-size: 18px;
            font-weight: 800;
            color: #0f172a;
            display: flex;
            align-items: center;
            gap: 8px;
            margin-bottom: 20px;
          }
          .timeline {
            position: relative;
            padding-left: 30px;
          }
          .timeline::before {
            content: '';
            position: absolute;
            left: 10px;
            top: 5px;
            bottom: 5px;
            width: 3px;
            background: #cbd5e1;
          }
          .timeline-item {
            position: relative;
            margin-bottom: 25px;
          }
          .timeline-point {
            position: absolute;
            left: -26px;
            top: 4px;
            width: 14px;
            height: 14px;
            border-radius: 50%;
            background: #3b82f6;
            border: 3px solid #ffffff;
            box-shadow: 0 0 0 2px #3b82f6;
          }
          .timeline-card {
            background: #f8fafc;
            border: 1px solid #e2e8f0;
            border-radius: 10px;
            padding: 16px;
          }
          .timeline-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            border-bottom: 1px solid #e2e8f0;
            padding-bottom: 8px;
            margin-bottom: 10px;
          }
          .service-name {
            font-size: 15px;
            font-weight: 700;
            color: #1e3a8a;
          }
          .service-date {
            font-size: 12px;
            color: #64748b;
            font-weight: 600;
          }
          .service-desc {
            font-size: 13px;
            color: #334155;
            line-height: 1.5;
            margin-bottom: 10px;
          }
          .tag-bar {
            display: flex;
            gap: 8px;
            font-size: 11px;
            flex-wrap: wrap;
          }
          .tag {
            background: #e2e8f0;
            color: #334155;
            padding: 3px 8px;
            border-radius: 4px;
            font-weight: 600;
          }
          .tag-price {
            background: #dcfce7;
            color: #15803d;
            font-weight: 700;
          }
          .xml-meta-footer {
            background: #f1f5f9;
            padding: 15px 30px;
            font-size: 12px;
            color: #64748b;
            display: flex;
            justify-content: space-between;
            border-top: 1px solid #e2e8f0;
          }
        </style>
      </head>
      <body>
        <div class="container">
          <!-- HERO -->
          <div class="hero-header">
            <div class="hero-title">📖 SỔ BẢO DƯỠNG ĐIỆN TỬ Ô TÔ</div>
            <div class="hero-sub">Hệ thống đồng bộ dữ liệu kỹ thuật XML tiêu chuẩn AutoCare Pro</div>
            <div class="plate-box">🚘 <xsl:value-of select="ThongTinXe/BienSoXe"/></div>
          </div>

          <!-- THÔNG SỐ XE -->
          <div class="specs-grid">
            <div class="spec-card">
              <div class="spec-label">Chủ xe</div>
              <div class="spec-value"><xsl:value-of select="ThongTinXe/ChuXe"/></div>
            </div>
            <div class="spec-card">
              <div class="spec-label">Hãng &amp; Dòng xe</div>
              <div class="spec-value"><xsl:value-of select="ThongTinXe/HangXe"/> <xsl:value-of select="ThongTinXe/DongXe"/></div>
            </div>
            <div class="spec-card">
              <div class="spec-label">Năm sản xuất / Màu</div>
              <div class="spec-value"><xsl:value-of select="ThongTinXe/NamSanXuat"/> - <xsl:value-of select="ThongTinXe/MauSac"/></div>
            </div>
            <div class="spec-card">
              <div class="spec-label">Số ODO hiện tại</div>
              <div class="spec-value"><xsl:value-of select="format-number(ThongTinXe/SoOdo, '###,###,###')"/> km</div>
            </div>
          </div>

          <!-- LỊCH SỬ BẢO DƯỠNG -->
          <div class="body-content">
            <div class="section-heading">
              <span>🔧</span>
              <span>LỊCH SỬ BẢO DƯỠNG &amp; SỬA CHỮA (XUẤT TỪ DỮ LIỆU XML)</span>
            </div>

            <div class="timeline">
              <xsl:for-each select="LichSuBaoDuong/LanBaoDuong">
                <div class="timeline-item">
                  <div class="timeline-point"></div>
                  <div class="timeline-card">
                    <div class="timeline-header">
                      <div class="service-name">Lệnh #<xsl:value-of select="MaLenh"/>: <xsl:value-of select="HangMuc"/></div>
                      <div class="service-date">📅 <xsl:value-of select="NgayTiepNhan"/></div>
                    </div>
                    <div class="service-desc">
                      <strong>Kỹ thuật viên phụ trách:</strong> <xsl:value-of select="KyThuatVien"/> (<xsl:value-of select="KhoangSuaChua"/>)<br/>
                      <strong>Trạng thái:</strong> <xsl:value-of select="TrangThai"/>
                    </div>
                    <div class="tag-bar">
                      <span class="tag">Công DV: <xsl:value-of select="format-number(TienDichVu, '###,###,###')"/> đ</span>
                      <span class="tag">Vật tư: <xsl:value-of select="format-number(TienVatTu, '###,###,###')"/> đ</span>
                      <span class="tag">VAT: <xsl:value-of select="format-number(ThueVAT, '###,###,###')"/> đ</span>
                      <span class="tag tag-price">Tổng cộng: <xsl:value-of select="format-number(TongTien, '###,###,###')"/> VNĐ</span>
                    </div>
                  </div>
                </div>
              </xsl:for-each>
            </div>
          </div>

          <!-- FOOTER -->
          <div class="xml-meta-footer">
            <span>Dữ liệu XML biên dịch tự động bởi <strong>AutoCare Pro XML Engine</strong></span>
            <span>Trích xuất lúc: <xsl:value-of select="ThoiGianXuatXML"/></span>
          </div>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
