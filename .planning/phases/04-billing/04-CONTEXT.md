# Phase 4: Hóa Đơn & Báo Cáo - Context

**Gathered:** 27-03-2026
**Status:** Ready for planning
**Source:** ROADMAP.md + REQUIREMENTS.md

<domain>
## Phase Boundary

Phase 4: Billing & Reports - Theo dõi chi phí phụ và báo cáo kinh doanh toàn diện

### Phase Goals:
1. Người dùng có thể ghi nhận và phân loại chi phí phụ (tiền thuê, điện nước, v.v.)
2. Người dùng có thể xem báo cáo hàng xuất cho hoạt động đại lý
3. Người dùng có thể xem báo cáo tình trạng tồn kho với mức tồn kho hiện tại
4. Người dùng có thể xem báo cáo nhập/xuất theo sản phẩm
5. Người dùng có thể xem báo cáo bán hàng theo ngày và theo nhân viên
6. Người dùng có thể xem báo cáo doanh thu theo ngày, tháng và năm
7. Tất cả báo cáo có thể được in hoặc xuất

</domain>

<decisions>
## Implementation Decisions

### 1. Reporting Tool
- **Quyết định:** Sử dụng FastReport.OpenSource
- **Lý do:** Crystal Reports không hỗ trợ .NET Core. FastReport.OpenSource miễn phí, tương thích .NET Core, mã nguồn mở

### 2. Report Format  
- **Quyết định:** HTML export mặc định cho screen viewing, PDF export cho in ấn
- **Lý do:** Đơn giản, không cần runtime bổ sung

### 3. Report Framework
- **Quyết định:** Dùng Razor Views với Bootstrap tables cho báo cáo đơn giản
- **Lý do:** Tận dụng infrastructure có sẵn, dễ tùy chỉnh

### 4. Date Filtering
- **Quyết định:** Sử dụng Vietnamese culture (vi-VN) cho date picker
- **Lý do:** Định dạng DD/MM/yyyy phù hợp với thông lệ Việt Nam

### 5. Cost Categories
- **Quyết định:** Fixed categories: Tiền thuê, Điện, Nước, Internet, Lương, Marketing, Khác
- **Lý do:** Phù hợp với mô hình cửa hàng điện thoại nhỏ

</decisions>

<specifics>
## Specific Ideas

### Cost Tracking (COST-01, COST-02, COST-03)
- Entity: Expense với Category, Amount, Date, Description
- Categories: Tiền thuê, Điện, Nước, Internet, Lương, Marketing, Khác
- Monthly expense summary view

### Agent Reports (ARPT-01, ARPT-02, ARPT-03)
- Stock status report (current inventory levels)
- Output/Export report (wholesale transactions by date range)
- Print capability via browser print

### Company Reports (CRPT-01 đến CRPT-07)
- Import/Export by product report
- Sales by day report
- Sales by employee report  
- Revenue by day/month/year report
- All reports with date range filtering and print/export

</specifics>

<deferred>
## Deferred Ideas

- Hóa đơn điện tử (E-Invoice) - Tuân thủ Nghị định 70/2025 - cần research riêng
- Export Excel - có thể thêm sau
- Chart/Graph visualizations - v2

</deferred>

---

*Phase: 04-billing*
*Context gathered: 27-03-2026*
