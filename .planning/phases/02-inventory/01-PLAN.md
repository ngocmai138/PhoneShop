---
phase: 02-inventory
plan: 01
type: execute
wave: 1
depends_on:
  - 01-authentication
files_modified:
  - Models/Entities/Product.cs
  - Models/Entities/Category.cs
  - Models/Entities/Brand.cs
  - Models/Entities/Supplier.cs
  - Models/Entities/Import.cs
  - Models/Entities/ImportDetail.cs
  - Models/Entities/Stock.cs
  - Models/Entities/Imei.cs
  - Models/Entities/InventoryMovement.cs
  - Models/ValueObjects/Money.cs
  - Data/PhoneShopDbContext.cs
  - Controllers/ProductsController.cs
  - Controllers/CategoriesController.cs
  - Controllers/BrandsController.cs
  - Controllers/SuppliersController.cs
  - Controllers/ImportsController.cs
  - Controllers/InventoryController.cs
  - Controllers/ImeisController.cs
  - ViewModels/*.cs
  - Views/Products/*.cshtml
  - Views/Categories/*.cshtml
  - Views/Brands/*.cshtml
  - Views/Suppliers/*.cshtml
  - Views/Imports/*.cshtml
  - Views/Inventory/*.cshtml
  - Views/Imeis/*.cshtml
autonomous: false
requirements:
  - PROD-01
  - PROD-02
  - PROD-03
  - PROD-04
  - PROD-05
  - IMPT-01
  - IMPT-02
  - IMPT-03
  - IMPT-04
  - INV-01
  - INV-02
  - INV-03
  - INV-04
  - INV-05
must_haves:
  truths:
    - "User có thể thêm/sửa/xem sản phẩm với search/filter"
    - "User có thể đặt giá mua và giá bán cho mỗi sản phẩm"
    - "User có thể theo dõi điện thoại bằng số serial IMEI duy nhất"
    - "User có thể tạo đơn nhập hàng từ nhà cung cấp với IMEI"
    - "User có thể xem mức tồn kho hiện tại theo sản phẩm và trạng thái IMEI"
    - "Hệ thống ngăn chặn trùng lặp IMEI trong toàn bộ kho hàng"
  artifacts:
    - path: "Models/Entities/Product.cs"
      provides: "Product entity với IMEI tracking"
      contains: "HasImei, Imeis collection"
    - path: "Models/Entities/Imei.cs"
      provides: "IMEI serial number entity"
      contains: "ImeiNumber, Status, ProductId"
    - path: "Models/Entities/InventoryMovement.cs"
      provides: "Audit trail cho inventory"
      contains: "MovementType, Quantity, ProductId"
    - path: "Controllers/ProductsController.cs"
      provides: "Product CRUD endpoints"
      exports: ["Index", "Create", "Edit", "Delete", "Details"]
    - path: "Controllers/ImportsController.cs"
      provides: "Import order endpoints"
      exports: ["Index", "Create", "Details", "AddImeis"]
    - path: "Controllers/InventoryController.cs"
      provides: "Inventory tracking endpoints"
      exports: ["Index", "ByProduct", "ImeiStatus"]
    - path: "Data/PhoneShopDbContext.cs"
      provides: "Database context với tất cả entities"
      contains: "Products, Categories, Stocks, Imeis, InventoryMovements"
  key_links:
    - from: "Product.cs"
      to: "Imei.cs"
      via: "1-to-many relationship"
      pattern: "public ICollection<Imei> Imeis"
    - from: "Import.cs"
      to: "Imei.cs"
      via: "Import provides IMEIs"
      pattern: "import.Imeis.Add(imei)"
    - from: "Imei.cs"
      to: "InventoryMovement.cs"
      via: "Mỗi thay đổi status tạo movement"
      pattern: "new InventoryMovement(MovementType, Imei)"
    - from: "Product.cs"
      to: "Stock.cs"
      via: "1-to-1 relationship"
      pattern: "public Stock Stock"
---

<objective>
Triển khai hệ thống quản lý inventory và product catalog hoàn chỉnh với IMEI tracking, import orders, và audit trail.

Purpose: Nền tảng cho sales operations với accurate inventory tracking
Output: Product CRUD, IMEI management, import orders, inventory tracking, audit trail
</objective>

<context>
@D:\PhoneShop\PhoneShop.csproj
@D:\PhoneShop\Data\ApplicationDbContext.cs
@D:\PhoneShop\Models\ApplicationUser.cs
@D:\PhoneShop\.planning\research\PITFALLS.md

**Quyết định stack từ research:**
- ASP.NET Core 9.0 + EF Core 9 + SQL Server
- Tiếp tục sử dụng ApplicationDbContext hiện có
- Thêm new entities cho products, inventory, IMEI
- IMEI validation: 15 digits với Luhn checksum
- Vietnamese culture cho currency formatting (vi-VN)

**Critical pitfalls để tránh:**
- IMEI/Serial tracking errors (Pitfall 1)
- Non-atomic inventory deduction (Pitfall 2)
- Currency formatting cho Vietnamese Dong (Pitfall 4)
- Database schema cho retail (Pitfall 6)
</context>

<tasks>

<task type="auto">
  <name>Task 1: Tạo database entities</name>
  <files>
    - Models/Entities/Category.cs
    - Models/Entities/Brand.cs
    - Models/Entities/Supplier.cs
    - Models/Entities/Product.cs
    - Models/Entities/Imei.cs
    - Models/Entities/Stock.cs
    - Models/Entities/Import.cs
    - Models/Entities/ImportDetail.cs
    - Models/Entities/InventoryMovement.cs
    - Data/PhoneShopDbContext.cs
  </files>
  <action>
    **Tạo Models/Entities/Category.cs:**
    - Properties: CategoryId (int), Name (string, required, max 100), Description (string, max 500), IsActive (bool)
    - Navigation: ICollection<Product> Products
    - Table name: Categories

    **Tạo Models/Entities/Brand.cs:**
    - Properties: BrandId (int), Name (string, required, max 100), Country (string, max 50), IsActive (bool)
    - Navigation: ICollection<Product> Products
    - Table name: Brands

    **Tạo Models/Entities/Supplier.cs:**
    - Properties: SupplierId (int), Name (string, required, max 200), Phone (string, max 20), Email (string, max 100), Address (string, max 500), IsActive (bool)
    - Navigation: ICollection<Import> Imports
    - Table name: Suppliers

    **Tạo Models/Entities/Product.cs:**
    - Properties: ProductId (int), Name (string, required, max 200), CategoryId (int, FK), BrandId (int, FK), SKU (string, max 50), HasImei (bool), PurchasePrice (decimal), SalePrice (decimal), MinStock (int), IsActive (bool), CreatedAt, UpdatedAt
    - Navigation: Category, Brand, ICollection<Imei> Imeis, Stock
    - Table name: Products

    **Tạo Models/Entities/Imei.cs:**
    - Properties: ImeiId (int), ImeiNumber (string, required, max 15, unique), ProductId (int, FK), Status (enum: Available, Sold, Warranty, Returned), ImportedAt (DateTime), SoldAt (DateTime?), PurchasePrice (decimal)
    - Unique constraint on ImeiNumber
    - Table name: Imeis

    **Tạo Models/Entities/Stock.cs:**
    - Properties: StockId (int), ProductId (int, FK, unique), Quantity (int), ReservedQuantity (int)
    - Computed: AvailableQuantity = Quantity - ReservedQuantity
    - Table name: Stocks

    **Tạo Models/Entities/Import.cs:**
    - Properties: ImportId (int), SupplierId (int, FK), InvoiceNumber (string, max 50), ImportDate (DateTime), TotalAmount (decimal), Status (enum: Draft, Confirmed, Completed), CreatedBy (string), CreatedAt
    - Navigation: Supplier, ICollection<ImportDetail> Details
    - Table name: Imports

    **Tạo Models/Entities/ImportDetail.cs:**
    - Properties: ImportDetailId (int), ImportId (int, FK), ProductId (int, FK), Quantity (int), UnitPrice (decimal), TotalAmount (decimal)
    - Navigation: Import, Product
    - Table name: ImportDetails

    **Tạo Models/Entities/InventoryMovement.cs:**
    - Properties: MovementId (int), ProductId (int, FK), ImeiId (int?, FK nullable), MovementType (enum: Import, Sale, Return, Adjustment, Warranty), Quantity (int), ReferenceId (int?), ReferenceType (string), UserId (string), Timestamp (DateTime), Note (string, max 500)
    - Table name: InventoryMovements

    **Cập nhật Data/PhoneShopDbContext.cs:**
    - Thêm DbSets: Categories, Brands, Suppliers, Products, Stocks, Imeis, Imports, ImportDetails, InventoryMovements
    - Configure relationships và table names in OnModelCreating
    - Thêm unique index on Imei.ImeiNumber
    - Thêm index on Product.SKU
    - Thêm index on InventoryMovement.Timestamp
  </action>
  <verify>
    <automated>cd D:\PhoneShop && dotnet build</automated>
  </verify>
  <done>Tất cả entities đã tạo, DbContext updated, unique constraints on IMEI</done>
</task>

<task type="auto">
  <name>Task 2: Tạo Category và Brand management</name>
  <files>
    - Controllers/CategoriesController.cs
    - Controllers/BrandsController.cs
    - ViewModels/CategoryViewModel.cs
    - ViewModels/BrandViewModel.cs
    - Views/Categories/Index.cshtml
    - Views/Categories/Create.cshtml
    - Views/Categories/Edit.cshtml
    - Views/Brands/Index.cshtml
    - Views/Brands/Create.cshtml
    - Views/Brands/Edit.cshtml
  </files>
  <action>
    **Tạo ViewModels:**
    - CategoryViewModel: CategoryId, Name, Description, IsActive
    - BrandViewModel: BrandId, Name, Country, IsActive

    **Tạo Controllers:**
    - CategoriesController với [Authorize]: Index, Create, Edit, Delete
    - BrandsController với [Authorize]: Index, Create, Edit, Delete
    - Sử dụng simple CRUD với DbContext directly (no repository pattern needed cho reference data)

    **Tạo Views:**
    - Bootstrap 5 card layout
    - Simple table với columns: Name, Description, Status, Actions
    - Create/Edit forms với Bootstrap form controls
    - Delete confirmation với warning message
    - Success/Error tempdata messages
  </action>
  <verify>
    <automated>cd D:\PhoneShop && dotnet build</automated>
  </verify>
  <done>Category và Brand management CRUD operations đang hoạt động</done>
</task>

<task type="auto">
  <name>Task 3: Tạo Supplier management</name>
  <files>
    - Controllers/SuppliersController.cs
    - ViewModels/SupplierViewModel.cs
    - Views/Suppliers/Index.cshtml
    - Views/Suppliers/Create.cshtml
    - Views/Suppliers/Edit.cshtml
    - Views/Suppliers/Details.cshtml
  </files>
  <action>
    **Tạo SupplierViewModel:**
    - SupplierId, Name, Phone, Email, Address, IsActive

    **Tạo SuppliersController với [Authorize]:**
    - Index: List all suppliers với search by name
    - Create: GET/POST cho new supplier
    - Edit: GET/POST cho editing supplier
    - Delete: GET confirmation, POST delete
    - Details: View supplier với import history

    **Tạo Views:**
    - Bootstrap card layout
    - Search input cho filtering
    - Table: Name, Phone, Email, Status, Actions
    - Create/Edit với Bootstrap form controls
    - Phone validation (Vietnamese format optional)
    - Email validation
  </action>
  <verify>
    <automated>cd D:\PhoneShop && dotnet build</automated>
  </verify>
  <done>Supplier management với CRUD và search functionality</done>
</task>

<task type="auto">
  <name>Task 4: Tạo Product management</name>
  <files>
    - Controllers/ProductsController.cs
    - ViewModels/ProductViewModel.cs
    - ViewModels/CreateProductViewModel.cs
    - ViewModels/EditProductViewModel.cs
    - Views/Products/Index.cshtml
    - Views/Products/Create.cshtml
    - Views/Products/Edit.cshtml
    - Views/Products/Details.cshtml
  </files>
  <action>
    **Tạo ViewModels:**
    - ProductViewModel: ProductId, Name, CategoryName, BrandName, SKU, HasImei, PurchasePrice, SalePrice, StockQuantity, IsActive
    - CreateProductViewModel: Name, CategoryId, BrandId, SKU, HasImei, PurchasePrice, SalePrice, MinStock
    - EditProductViewModel: ProductId, Name, CategoryId, BrandId, SKU, HasImei, PurchasePrice, SalePrice, MinStock, IsActive

    **Tạo ProductsController với [Authorize]:**
    - Index: List products với search (name, SKU), filter by category/brand, sort by name/price
    - Create: GET/POST - validate SKU uniqueness, create Stock record
    - Edit: GET/POST - update product, không thể change HasImei nếu có existing IMEIs
    - Delete: Soft delete (IsActive = false)
    - Details: Show product với stock info và IMEI list

    **Tạo Views:**
    - Index: Bootstrap table với columns: SKU, Name, Brand, Category, Price (formatted), Stock, IMEI, Status, Actions
    - Search bar + category/brand filters
    - Create/Edit forms với dropdowns cho Category, Brand
    - Price inputs với VND formatting
    - Toggle cho HasImei tracking
    - Details view với stock summary và recent IMEIs

    **Vietnamese Currency Formatting:**
    - Sử dụng `CultureInfo.GetCultureInfo("vi-VN")` cho price display
    - Format: `1.234.567 ₫`
  </action>
  <verify>
    <automated>cd D:\PhoneShop && dotnet build</automated>
  </verify>
  <done>Product CRUD với search/filter, price management, IMEI toggle</done>
</task>

<task type="auto">
  <name>Task 5: Tạo Import Order functionality</name>
  <files>
    - Controllers/ImportsController.cs
    - ViewModels/ImportViewModel.cs
    - ViewModels/ImportDetailViewModel.cs
    - ViewModels/AddImeisViewModel.cs
    - Views/Imports/Index.cshtml
    - Views/Imports/Create.cshtml
    - Views/Imports/Details.cshtml
    - Views/Imports/AddImeis.cshtml
  </files>
  <action>
    **Tạo ViewModels:**
    - ImportViewModel: ImportId, SupplierName, InvoiceNumber, ImportDate, TotalAmount, Status, Details count
    - ImportDetailViewModel: ProductName, Quantity, UnitPrice, TotalAmount
    - AddImeisViewModel: ImportId, ProductId, ImeiNumbers (list)

    **Tạo ImportsController với [Authorize]:**
    - Index: List imports với search by invoice number, date range filter
    - Create: GET/POST - select supplier, add products, set quantities và prices
    - Details: Show import với tất cả details và IMEIs
    - AddImeis: GET/POST - add IMEI numbers to import detail cho IMEI-tracked products
    - Confirm: POST - finalize import, create IMEI records, update stock, create inventory movements

    **Tạo Views:**
    - Index: Table với columns: Invoice#, Date, Supplier, Total, Status, Actions
    - Create: Multi-step form hoặc dynamic rows cho adding products
    - Details: Show tất cả products, quantities, prices, và IMEI list
    - AddImeis: Textarea cho bulk IMEI entry (one per line), validation

    **Business Logic (IMPT-02, IMPT-04):**
    - On Confirm: Cho mỗi product với HasImei, create Imei records với Status.Available
    - On Confirm: Update Stock.Quantity += imported quantity
    - On Confirm: Create InventoryMovement records với MovementType.Import
    - Validate IMEI format: 15 digits, Luhn checksum validation
  </action>
  <verify>
    <automated>cd D:\PhoneShop && dotnet build</automated>
  </verify>
  <done>Import orders với IMEI assignment, stock updates, audit trail</done>
</task>

<task type="auto">
  <name>Task 6: Tạo Inventory tracking và IMEI management</name>
  <files>
    - Controllers/InventoryController.cs
    - Controllers/ImeisController.cs
    - ViewModels/InventoryViewModel.cs
    - ViewModels/ImeiViewModel.cs
    - Views/Inventory/Index.cshtml
    - Views/Inventory/ByProduct.cshtml
    - Views/Inventory/ImeiStatus.cshtml
    - Views/Imeis/Details.cshtml
    - Views/Imeis/Lookup.cshtml
  </files>
  <action>
    **Tạo ViewModels:**
    - InventoryViewModel: ProductId, ProductName, SKU, CategoryName, Quantity, ReservedQuantity, AvailableQuantity, MinStock, HasImei
    - ImeiViewModel: ImeiId, ImeiNumber, ProductName, Status, ImportedAt, SoldAt

    **Tạo InventoryController với [Authorize]:**
    - Index: Overview của tất cả stock levels, highlight low stock items
    - ByProduct: Stock details cho specific product, IMEI list nếu applicable
    - Export: Generate inventory report (simple HTML to print)

    **Tạo ImeisController với [Authorize]:**
    - Index: List tất cả IMEIs với search, filter by status/product
    - Lookup: Search by IMEI number (cho POS để verify serial)
    - Details: IMEI history và current status

    **Tạo Views:**
    - Inventory/Index: Cards hoặc table showing tất cả products với stock levels, color-coded (green: OK, yellow: low, red: out)
    - Inventory/ByProduct: Product info + stock summary + IMEI list với status badges
    - ImeiStatus: Filter by status (Available, Sold, Warranty, Returned)
    - Imeis/Lookup: Search input, shows IMEI details when found

    **Business Logic (INV-01, INV-02, INV-03, INV-04):**
    - Unique constraint on ImeiNumber đã in database (INV-04)
    - Stock.Quantity luôn phản ánh actual count của Available + Reserved IMEIs
    - ReservedQuantity tracks IMEIs assigned to pending sales
  </action>
  <verify>
    <automated>cd D:\PhoneShop && dotnet build</automated>
  </verify>
  <done>Inventory tracking với stock levels, IMEI status, lookup functionality</done>
</task>

<task type="auto">
  <name>Task 7: Cập nhật navigation và layout</name>
  <files>
    - Views/Shared/_Layout.cshtml
    - Controllers/HomeController.cs
    - Views/Home/Index.cshtml
  </files>
  <action>
    **Cập nhật _Layout.cshtml:**
    - Thêm Inventory Management dropdown in navbar với items:
      - Products (Products/Index)
      - Categories (Categories/Index)
      - Brands (Brands/Index)
      - Suppliers (Suppliers/Index)
    - Thêm Inventory dropdown:
      - Stock Overview (Inventory/Index)
      - Import Orders (Imports/Index)
      - IMEI Lookup (Imeis/Lookup)

    **Cập nhật Home/Index.cshtml:**
    - Thêm dashboard-style overview với quick stats:
      - Total Products count
      - Low Stock Items count
      - Recent Imports count
      - Total Stock Value (formatted in VND)
    - Quick action buttons: Add Product, Create Import, View Inventory

    **Thêm Admin menu cho Inventory section:**
    - Chỉ Admin role có thể access: Categories, Brands, Suppliers
    - Staff có thể access: Products, Imports, Inventory (read)
    - Tất cả users cần [Authorize] attribute
  </action>
  <verify>
    <automated>cd D:\PhoneShop && dotnet build</automated>
  </verify>
  <done>Navigation updated với Inventory section, Home dashboard với quick stats</done>
</task>

<task type="checkpoint:human-verify" gate="blocking">
  <what-built>Complete inventory và product catalog management với IMEI tracking</what-built>
  <how-to-verify>
    1. **Product CRUD test:**
       - Tạo new product (ví dụ: "iPhone 15 Pro")
       - Đặt HasImei = true
       - Đặt PurchasePrice và SalePrice
       - Verify stock record created

    2. **Import Order test:**
       - Tạo import từ supplier
       - Thêm product với quantity
       - Thêm IMEIs (ví dụ: 3 IMEI numbers)
       - Confirm import
       - Verify stock updated
       - Verify IMEIs created với status "Available"

    3. **IMEI Duplicate test:**
       - Thử add same IMEI to another import
       - Verify error message (INV-04)

    4. **Inventory tracking test:**
       - View Inventory/Index
       - Verify product shows correct stock quantity
       - View ByProduct để see IMEI list

    5. **Audit Trail test:**
       - Check InventoryMovements table
       - Verify import created movement records

    6. **Price formatting test:**
       - View products list
       - Verify prices display as "1.234.567 ₫" format
  </how-to-verify>
  <resume-signal>Type "approved" hoặc describe issues to fix</resume-signal>
</task>

</tasks>

<verification>
1. Chạy `dotnet build` - phải thành công không có lỗi
2. Chạy `dotnet ef migrations add AddInventoryEntities` - tạo migration
3. Apply migration: `dotnet ef database update`
4. Test product CRUD qua browser
5. Test import order flow
6. Verify IMEI validation prevents duplicates
7. Verify audit trail records movements
</verification>

<success_criteria>
- [ ] PROD-01: User có thể thêm products (phones, accessories) - Add form với tất cả fields
- [ ] PROD-02: User có thể edit product information - Edit form pre-populated
- [ ] PROD-03: User có thể xem product list với search/filter - Search by name/SKU, filter by category/brand
- [ ] PROD-04: User có thể đặt product prices (purchase, sale) - Price fields với VND format
- [ ] PROD-05: IMEI tracking cho phones (unique serial per device) - HasImei toggle, IMEI list per product
- [ ] IMPT-01: User có thể tạo import orders từ suppliers - Import form với supplier selection
- [ ] IMPT-02: User có thể add serial IMEI to import orders - IMEI entry on import details
- [ ] IMPT-03: User có thể xem import history - Import list với search/date filter
- [ ] IMPT-04: Import automatically increases inventory - Stock auto-updated on confirm
- [ ] INV-01: User có thể xem current inventory levels - Inventory overview với quantities
- [ ] INV-02: User có thể xem inventory by product - By-product stock details
- [ ] INV-03: User có thể xem IMEI/serial status (available, sold, warranty) - Status filter và badges
- [ ] INV-04: System prevents duplicate IMEI - Unique constraint + validation error
- [ ] INV-05: Audit log cho all inventory movements - InventoryMovements table populated
</success_criteria>

<output>
Sau khi hoàn thành, tạo `.planning/phases/02-inventory/01-SUMMARY.md`
</output>
