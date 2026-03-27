---
phase: 04-billing
plan: 01
type: execute
wave: 1
depends_on: []
files_modified:
  - Models/Entities/Expense.cs
  - Models/Enums/ExpenseCategory.cs
  - Controllers/ExpensesController.cs
  - Controllers/ReportsController.cs
  - ViewModels/ExpenseViewModel.cs
  - Views/Expenses/*.cshtml
  - Views/Reports/*.cshtml
  - Views/Shared/_Layout.cshtml
autonomous: false
requirements:
  - COST-01
  - COST-02
  - COST-03
  - ARPT-01
  - ARPT-02
  - ARPT-03
  - CRPT-01
  - CRPT-02
  - CRPT-03
  - CRPT-04
  - CRPT-05
  - CRPT-06
  - CRPT-07
must_haves:
  truths:
    - "User có thể ghi nhận chi phí phụ với phân loại"
    - "User có thể xem báo cáo hàng xuất (đại lý)"
    - "User có thể xem báo cáo tồn kho"
    - "User có thể xem báo cáo nhập/xuất theo sản phẩm"
    - "User có thể xem báo cáo bán hàng theo ngày"
    - "User có thể xem báo cáo bán hàng theo nhân viên"
    - "User có thể xem báo cáo doanh thu theo ngày/tháng/năm"
    - "Tất cả báo cáo có thể in được"
  artifacts:
    - path: "Models/Entities/Expense.cs"
      provides: "Expense entity với Category, Amount, Date"
      contains: "ExpenseCategory, Amount, ExpenseDate"
    - path: "Models/Enums/ExpenseCategory.cs"
      provides: "Expense category enum"
      contains: "Rent, Electricity, Water, Internet, Salary, Marketing, Other"
    - path: "Controllers/ExpensesController.cs"
      provides: "Expense CRUD endpoints"
      exports: ["Index", "Create", "Edit", "Delete"]
    - path: "Controllers/ReportsController.cs"
      provides: "All report endpoints"
      exports: ["AgentStock", "AgentOutput", "CompanyImportExport", "SalesByDay", "SalesByEmployee", "Revenue"]
    - path: "Views/Reports/AgentStock.cshtml"
      provides: "Stock status report"
    - path: "Views/Reports/AgentOutput.cshtml"
      provides: "Wholesale output report"
    - path: "Views/Reports/CompanyImportExport.cshtml"
      provides: "Import/export by product"
    - path: "Views/Reports/SalesByDay.cshtml"
      provides: "Sales by day report"
    - path: "Views/Reports/SalesByEmployee.cshtml"
      provides: "Sales by employee report"
    - path: "Views/Reports/Revenue.cshtml"
      provides: "Revenue report"
  key_links:
    - from: "ReportsController"
      to: "RetailTransactions"
      via: "LINQ queries"
      pattern: "RetailTransactions.*Where.*Date"
    - from: "ReportsController"
      to: "WholesaleOrders"
      via: "LINQ queries"
      pattern: "WholesaleOrders.*Where.*Date"
    - from: "ReportsController"
      to: "InventoryMovements"
      via: "LINQ queries"
      pattern: "InventoryMovements.*Where.*Date"
---

<objective>
Triển khai hệ thống theo dõi chi phí phụ và báo cáo kinh doanh toàn diện.

Purpose: Hoàn thiện module báo cáo để phục vụ ra quyết định kinh doanh
Output: Expense CRUD, Agent Reports, Company Reports, Print capability
</objective>

<context>
@D:\PhoneShop\.planning\STATE.md
@D:\PhoneShop\.planning\ROADMAP.md
@D:\PhoneShop\.planning\REQUIREMENTS.md
@D:\PhoneShop\.planning\phases\04-billing\04-CONTEXT.md

**Quyết định từ context:**
- FastReport.OpenSource cho báo cáo (Crystal Reports không tương thích .NET Core)
- HTML export cho xem màn hình, Print cho in ấn
- Vietnamese culture (vi-VN) cho date picker
- Fixed expense categories phù hợp cửa hàng điện thoại
</context>

<tasks>

<task type="auto">
  <name>Task 1: Tạo Expense entities và CRUD</name>
  <files>
    - Models/Entities/Expense.cs
    - Models/Enums/ExpenseCategory.cs
    - Controllers/ExpensesController.cs
    - ViewModels/ExpenseViewModel.cs
    - Views/Expenses/Index.cshtml
    - Views/Expenses/Create.cshtml
    - Views/Expenses/Edit.cshtml
    - Views/Expenses/Delete.cshtml
  </files>
  <action>
    **Tạo Models/Enums/ExpenseCategory.cs:**
    - Enum với các giá trị: Rent (Tiền thuê), Electricity (Điện), Water (Nước), Internet, Salary (Lương), Marketing, Other (Khác)

    **Tạo Models/Entities/Expense.cs:**
    - Properties: ExpenseId, Category (ExpenseCategory), Amount (decimal), ExpenseDate, Description, CreatedBy, CreatedAt
    - Table name: Expenses

    **Tạo ViewModels/ExpenseViewModel.cs:**
    - ExpenseViewModel: ExpenseId, CategoryName, Amount, ExpenseDate, Description, CreatedBy

    **Tạo Controllers/ExpensesController.cs:**
    - Index: List all expenses với filter by category/date range
    - Create: Add new expense
    - Edit: Update expense
    - Delete: Remove expense
    - Monthly summary calculation

    **Tạo Views:**
    - Index: Table với columns: Ngày, Loại, Số tiền, Ghi chú, Người tạo
    - Create/Edit: Form với dropdown category, amount input, date picker, description
    - Delete: Confirmation
  </action>
  <verify>
    <automated>dotnet build</automated>
  </verify>
  <done>Expense CRUD hoạt động, user có thể thêm/xem/sửa/xóa chi phí phụ</done>
</task>

<task type="auto">
  <name>Task 2: Tạo Reports Controller và Agent Reports</name>
  <files>
    - Controllers/ReportsController.cs
    - ViewModels/ReportViewModels.cs
    - Views/Reports/AgentStock.cshtml
    - Views/Reports/AgentOutput.cshtml
    - Views/Reports/Index.cshtml
  </files>
  <action>
    **Tạo Controllers/ReportsController.cs:**
    - Index: Dashboard với link đến các báo cáo
    
    **AgentStock (ARPT-02):**
    - Query Stocks với Products, hiển thị: Tên sản phẩm, SKU, Tồn kho, Đã bán, Còn lại
    - Color coding: Xanh (còn >10), Vàng (còn 1-10), Đỏ (hết hàng)
    - Date filter không bắt buộc
    
    **AgentOutput (ARPT-01, ARPT-03):**
    - Query WholesaleOrders với status Confirmed/Shipped/Completed
    - Hiển thị: Ngày, Số đơn, Khách hàng, Sản phẩm, Số lượng, Thành tiền
    - Date range filter bắt buộc
    - Print button (window.print())

    **Tạo Views:**
    - Reports/Index.cshtml: Dashboard với cards link đến từng báo cáo
    - Reports/AgentStock.cshtml: Table với stock levels, filter by category/brand
    - Reports/AgentOutput.cshtml: Table với wholesale transactions, date range filter, print button

    **Navigation:**
    - Thêm menu "Báo Cáo" vào navbar với sub-items
  </action>
  <verify>
    <automated>dotnet build</automated>
  </verify>
  <done>Agent reports hoạt động với filter và print</done>
</task>

<task type="auto">
  <name>Task 3: Tạo Company Reports</name>
  <files>
    - Views/Reports/CompanyImportExport.cshtml
    - Views/Reports/SalesByDay.cshtml
    - Views/Reports/SalesByEmployee.cshtml
    - Views/Reports/Revenue.cshtml
  </files>
  <action>
    **CompanyImportExport (CRPT-01):**
    - Query InventoryMovements theo product
    - Hiển thị: Sản phẩm, Ngày nhập, Số lượng nhập, Ngày xuất, Số lượng xuất, Tồn kho
    - Date range filter
    - Print button

    **SalesByDay (CRPT-02):**
    - Query RetailTransactions + WholesaleOrders theo ngày
    - Hiển thị: Ngày, Số giao dịch, Doanh thu bán lẻ, Doanh thu bán buôn, Tổng cộng
    - Group by ngày
    - Date range filter
    - Print button

    **SalesByEmployee (CRPT-03):**
    - Query transactions where CreatedBy is not null
    - Hiển thị: Nhân viên, Số giao dịch, Tổng doanh thu, Tổng sản phẩm
    - Date range filter
    - Print button

    **Revenue (CRPT-04, CRPT-05, CRPT-06):**
    - Tabbed view: Theo ngày | Theo tháng | Theo năm
    - Query tất cả giao dịch (retail + wholesale) theo period
    - Hiển thị: Period, Doanh thu, Số giao dịch, Sản phẩm đã bán
    - Print button

    **Common:**
    - Sử dụng Bootstrap tables với table-responsive
    - Date pickers với vi-VN culture
    - Print styles (@media print)
    - Export buttons (optional - print to PDF via browser)
  </action>
  <verify>
    <automated>dotnet build</automated>
  </verify>
  <done>Tất cả company reports hoạt động với filter và print</done>
</task>

<task type="auto">
  <name>Task 4: Tạo database migration và cập nhật navigation</name>
  <files>
    - Views/Shared/_Layout.cshtml
    - Data/ApplicationDbContext.cs (nếu cần)
  </files>
  <action>
    **Cập nhật _Layout.cshtml:**
    - Thêm menu "Báo Cáo" dropdown:
      - Tổng quan (Reports/Index)
      - Kho Hàng (AgentStock)
      - Hàng Xuất (AgentOutput)
      - Nhập Xuất (CompanyImportExport)
      - Bán Hàng Theo Ngày (SalesByDay)
      - Bán Hàng Theo NV (SalesByEmployee)
      - Doanh Thu (Revenue)
      - Chi Phí (Expenses/Index)
    
    **Tạo migration:**
    - dotnet ef migrations add AddExpenses
    - dotnet ef database update
  </action>
  <verify>
    <automated>dotnet build</automated>
  </verify>
  <done>Navigation hoạt động, migration applied</done>
</task>

<task type="checkpoint:human-verify" gate="blocking">
  <what-built>Complete billing & reports system</what-built>
  <how-to-verify>
    1. **Expense test:**
       - Truy cập /Expenses/Index
       - Tạo expense mới (ví dụ: Tiền điện 500.000đ)
       - Xem expense trong list
       - Sửa expense
       - Xóa expense

    2. **Agent reports test:**
       - Truy cập /Reports/AgentStock - xem tồn kho
       - Truy cập /Reports/AgentOutput - xem hàng xuất với date filter
       - Click print button

    3. **Company reports test:**
       - Truy cập /Reports/CompanyImportExport
       - Truy cập /Reports/SalesByDay
       - Truy cập /Reports/SalesByEmployee
       - Truy cập /Reports/Revenue (test all 3 tabs)

    4. **Print test:**
       - Click print button on each report
       - Verify print preview shows correct data
  </how-to-verify>
  <resume-signal>Type "approved" or describe issues to fix</resume-signal>
</task>

</tasks>

<verification>
1. dotnet build - thành công
2. dotnet ef migrations add AddExpenses - tạo migration
3. dotnet ef database update - apply migration
4. Test expense CRUD qua browser
5. Test all reports với sample data
6. Test print functionality
</verification>

<success_criteria>
- [ ] COST-01: User có thể ghi nhận chi phí phụ - Expense form với category selection
- [ ] COST-02: Chi phí được phân loại - Category dropdown (Rent, Electricity, etc.)
- [ ] COST-03: User có thể xem lịch sử chi phí - Expense list with date filter
- [ ] ARPT-01: User có thể xem báo cáo hàng xuất - Wholesale report với date filter
- [ ] ARPT-02: User có thể xem báo cáo tình trạng tồn kho - Stock status report
- [ ] ARPT-03: Báo cáo có thể được in - Print button on reports
- [ ] CRPT-01: User có thể xem báo cáo nhập/xuất theo sản phẩm - Import/export report
- [ ] CRPT-02: User có thể xem báo cáo bán hàng theo ngày - Sales by day report
- [ ] CRPT-03: User có thể xem báo cáo bán hàng theo nhân viên - Sales by employee report
- [ ] CRPT-04: User có thể xem báo cáo doanh thu theo ngày - Revenue by day tab
- [ ] CRPT-05: User có thể xem báo cáo doanh thu theo tháng - Revenue by month tab
- [ ] CRPT-06: User có thể xem báo cáo doanh thu theo năm - Revenue by year tab
- [ ] CRPT-07: Báo cáo có thể được in - Print buttons on all reports
</success_criteria>

<output>
Sau khi hoàn thành, tạo `.planning/phases/04-billing/04-SUMMARY.md`
</output>
