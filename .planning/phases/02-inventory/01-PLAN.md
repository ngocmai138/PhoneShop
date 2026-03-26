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
    - "User can add/edit/view products with search/filter"
    - "User can set purchase and sale prices per product"
    - "User can track phones by unique IMEI serial number"
    - "User can create import orders from suppliers with IMEI"
    - "User can view current inventory by product and IMEI status"
    - "System prevents duplicate IMEI across entire warehouse"
  artifacts:
    - path: "Models/Entities/Product.cs"
      provides: "Product entity with IMEI tracking"
      contains: "HasImei, Imeis collection"
    - path: "Models/Entities/Imei.cs"
      provides: "IMEI serial number entity"
      contains: "ImeiNumber, Status, ProductId"
    - path: "Models/Entities/InventoryMovement.cs"
      provides: "Audit trail for inventory"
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
      provides: "Database context with all entities"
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
      via: "Each status change creates movement"
      pattern: "new InventoryMovement(MovementType, Imei)"
    - from: "Product.cs"
      to: "Stock.cs"
      via: "1-to-1 relationship"
      pattern: "public Stock Stock"
---

<objective>
Implement complete inventory and product catalog management system with IMEI tracking, import orders, and audit trail.

Purpose: Foundation for sales operations with accurate inventory tracking
Output: Product CRUD, IMEI management, import orders, inventory tracking, audit trail
</objective>

<context>
@D:\PhoneShop\PhoneShop.csproj
@D:\PhoneShop\Data\ApplicationDbContext.cs
@D:\PhoneShop\Models\ApplicationUser.cs
@D:\PhoneShop\.planning\research\PITFALLS.md

**Stack decisions from research:**
- ASP.NET Core 9.0 + EF Core 9 + SQL Server
- Continue using existing ApplicationDbContext
- Add new entities for products, inventory, IMEI
- IMEI validation: 15 digits with Luhn checksum
- Vietnamese culture for currency formatting (vi-VN)

**Critical pitfalls to avoid:**
- IMEI/Serial tracking errors (Pitfall 1)
- Non-atomic inventory deduction (Pitfall 2)
- Currency formatting for Vietnamese Dong (Pitfall 4)
- Database schema for retail (Pitfall 6)
</context>

<tasks>

<task type="auto">
  <name>Task 1: Create database entities</name>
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
    **Create Models/Entities/Category.cs:**
    - Properties: CategoryId (int), Name (string, required, max 100), Description (string, max 500), IsActive (bool)
    - Navigation: ICollection<Product> Products
    - Table name: Categories

    **Create Models/Entities/Brand.cs:**
    - Properties: BrandId (int), Name (string, required, max 100), Country (string, max 50), IsActive (bool)
    - Navigation: ICollection<Product> Products
    - Table name: Brands

    **Create Models/Entities/Supplier.cs:**
    - Properties: SupplierId (int), Name (string, required, max 200), Phone (string, max 20), Email (string, max 100), Address (string, max 500), IsActive (bool)
    - Navigation: ICollection<Import> Imports
    - Table name: Suppliers

    **Create Models/Entities/Product.cs:**
    - Properties: ProductId (int), Name (string, required, max 200), CategoryId (int, FK), BrandId (int, FK), SKU (string, max 50), HasImei (bool), PurchasePrice (decimal), SalePrice (decimal), MinStock (int), IsActive (bool), CreatedAt, UpdatedAt
    - Navigation: Category, Brand, ICollection<Imei> Imeis, Stock
    - Table name: Products

    **Create Models/Entities/Imei.cs:**
    - Properties: ImeiId (int), ImeiNumber (string, required, max 15, unique), ProductId (int, FK), Status (enum: Available, Sold, Warranty, Returned), ImportedAt (DateTime), SoldAt (DateTime?), PurchasePrice (decimal)
    - Unique constraint on ImeiNumber
    - Table name: Imeis

    **Create Models/Entities/Stock.cs:**
    - Properties: StockId (int), ProductId (int, FK, unique), Quantity (int), ReservedQuantity (int)
    - Computed: AvailableQuantity = Quantity - ReservedQuantity
    - Table name: Stocks

    **Create Models/Entities/Import.cs:**
    - Properties: ImportId (int), SupplierId (int, FK), InvoiceNumber (string, max 50), ImportDate (DateTime), TotalAmount (decimal), Status (enum: Draft, Confirmed, Completed), CreatedBy (string), CreatedAt
    - Navigation: Supplier, ICollection<ImportDetail> Details
    - Table name: Imports

    **Create Models/Entities/ImportDetail.cs:**
    - Properties: ImportDetailId (int), ImportId (int, FK), ProductId (int, FK), Quantity (int), UnitPrice (decimal), TotalAmount (decimal)
    - Navigation: Import, Product
    - Table name: ImportDetails

    **Create Models/Entities/InventoryMovement.cs:**
    - Properties: MovementId (int), ProductId (int, FK), ImeiId (int?, FK nullable), MovementType (enum: Import, Sale, Return, Adjustment, Warranty), Quantity (int), ReferenceId (int?), ReferenceType (string), UserId (string), Timestamp (DateTime), Note (string, max 500)
    - Table name: InventoryMovements

    **Update Data/PhoneShopDbContext.cs:**
    - Add DbSets: Categories, Brands, Suppliers, Products, Stocks, Imeis, Imports, ImportDetails, InventoryMovements
    - Configure relationships and table names in OnModelCreating
    - Add unique index on Imei.ImeiNumber
    - Add index on Product.SKU
    - Add index on InventoryMovement.Timestamp
  </action>
  <verify>
    <automated>cd D:\PhoneShop && dotnet build</automated>
  </verify>
  <done>All entities created, DbContext updated, unique constraints on IMEI</done>
</task>

<task type="auto">
  <name>Task 2: Create Category and Brand management</name>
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
    **Create ViewModels:**
    - CategoryViewModel: CategoryId, Name, Description, IsActive
    - BrandViewModel: BrandId, Name, Country, IsActive

    **Create Controllers:**
    - CategoriesController with [Authorize]: Index, Create, Edit, Delete
    - BrandsController with [Authorize]: Index, Create, Edit, Delete
    - Use simple CRUD with DbContext directly (no repository pattern needed for reference data)

    **Create Views:**
    - Bootstrap 5 card layout
    - Simple table with columns: Name, Description, Status, Actions
    - Create/Edit forms with Bootstrap form controls
    - Delete confirmation with warning message
    - Success/Error tempdata messages
  </action>
  <verify>
    <automated>cd D:\PhoneShop && dotnet build</automated>
  </verify>
  <done>Category and Brand management CRUD operations working</done>
</task>

<task type="auto">
  <name>Task 3: Create Supplier management</name>
  <files>
    - Controllers/SuppliersController.cs
    - ViewModels/SupplierViewModel.cs
    - Views/Suppliers/Index.cshtml
    - Views/Suppliers/Create.cshtml
    - Views/Suppliers/Edit.cshtml
    - Views/Suppliers/Details.cshtml
  </files>
  <action>
    **Create SupplierViewModel:**
    - SupplierId, Name, Phone, Email, Address, IsActive

    **Create SuppliersController with [Authorize]:**
    - Index: List all suppliers with search by name
    - Create: GET/POST for new supplier
    - Edit: GET/POST for editing supplier
    - Delete: GET confirmation, POST delete
    - Details: View supplier with import history

    **Create Views:**
    - Bootstrap card layout
    - Search input for filtering
    - Table: Name, Phone, Email, Status, Actions
    - Create/Edit with Bootstrap form controls
    - Phone validation (Vietnamese format optional)
    - Email validation
  </action>
  <verify>
    <automated>cd D:\PhoneShop && dotnet build</automated>
  </verify>
  <done>Supplier management with CRUD and search functionality</done>
</task>

<task type="auto">
  <name>Task 4: Create Product management</name>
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
    **Create ViewModels:**
    - ProductViewModel: ProductId, Name, CategoryName, BrandName, SKU, HasImei, PurchasePrice, SalePrice, StockQuantity, IsActive
    - CreateProductViewModel: Name, CategoryId, BrandId, SKU, HasImei, PurchasePrice, SalePrice, MinStock
    - EditProductViewModel: ProductId, Name, CategoryId, BrandId, SKU, HasImei, PurchasePrice, SalePrice, MinStock, IsActive

    **Create ProductsController with [Authorize]:**
    - Index: List products with search (name, SKU), filter by category/brand, sort by name/price
    - Create: GET/POST - validate SKU uniqueness, create Stock record
    - Edit: GET/POST - update product, cannot change HasImei if has existing IMEIs
    - Delete: Soft delete (IsActive = false)
    - Details: Show product with stock info and IMEI list

    **Create Views:**
    - Index: Bootstrap table with columns: SKU, Name, Brand, Category, Price (formatted), Stock, IMEI, Status, Actions
    - Search bar + category/brand filters
    - Create/Edit forms with dropdowns for Category, Brand
    - Price inputs with VND formatting
    - Toggle for HasImei tracking
    - Details view with stock summary and recent IMEIs

    **Vietnamese Currency Formatting:**
    - Use `CultureInfo.GetCultureInfo("vi-VN")` for price display
    - Format: `1.234.567 ₫`
  </action>
  <verify>
    <automated>cd D:\PhoneShop && dotnet build</automated>
  </verify>
  <done>Product CRUD with search/filter, price management, IMEI toggle</done>
</task>

<task type="auto">
  <name>Task 5: Create Import Order functionality</name>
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
    **Create ViewModels:**
    - ImportViewModel: ImportId, SupplierName, InvoiceNumber, ImportDate, TotalAmount, Status, Details count
    - ImportDetailViewModel: ProductName, Quantity, UnitPrice, TotalAmount
    - AddImeisViewModel: ImportId, ProductId, ImeiNumbers (list)

    **Create ImportsController with [Authorize]:**
    - Index: List imports with search by invoice number, date range filter
    - Create: GET/POST - select supplier, add products, set quantities and prices
    - Details: Show import with all details and IMEIs
    - AddImeis: GET/POST - add IMEI numbers to import detail for IMEI-tracked products
    - Confirm: POST - finalize import, create IMEI records, update stock, create inventory movements

    **Create Views:**
    - Index: Table with columns: Invoice#, Date, Supplier, Total, Status, Actions
    - Create: Multi-step form or dynamic rows for adding products
    - Details: Show all products, quantities, prices, and IMEI list
    - AddImeis: Textarea for bulk IMEI entry (one per line), validation

    **Business Logic (IMPT-02, IMPT-04):**
    - On Confirm: For each product with HasImei, create Imei records with Status.Available
    - On Confirm: Update Stock.Quantity += imported quantity
    - On Confirm: Create InventoryMovement records with MovementType.Import
    - Validate IMEI format: 15 digits, Luhn checksum validation
  </action>
  <verify>
    <automated>cd D:\PhoneShop && dotnet build</automated>
  </verify>
  <done>Import orders with IMEI assignment, stock updates, audit trail</done>
</task>

<task type="auto">
  <name>Task 6: Create Inventory tracking and IMEI management</name>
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
    **Create ViewModels:**
    - InventoryViewModel: ProductId, ProductName, SKU, CategoryName, Quantity, ReservedQuantity, AvailableQuantity, MinStock, HasImei
    - ImeiViewModel: ImeiId, ImeiNumber, ProductName, Status, ImportedAt, SoldAt

    **Create InventoryController with [Authorize]:**
    - Index: Overview of all stock levels, highlight low stock items
    - ByProduct: Stock details for specific product, IMEI list if applicable
    - Export: Generate inventory report (simple HTML to print)

    **Create ImeisController with [Authorize]:**
    - Index: List all IMEIs with search, filter by status/product
    - Lookup: Search by IMEI number (for POS to verify serial)
    - Details: IMEI history and current status

    **Create Views:**
    - Inventory/Index: Cards or table showing all products with stock levels, color-coded (green: OK, yellow: low, red: out)
    - Inventory/ByProduct: Product info + stock summary + IMEI list with status badges
    - ImeiStatus: Filter by status (Available, Sold, Warranty, Returned)
    - Imeis/Lookup: Search input, shows IMEI details when found

    **Business Logic (INV-01, INV-02, INV-03, INV-04):**
    - Unique constraint on ImeiNumber already in database (INV-04)
    - Stock.Quantity always reflects actual count of Available + Reserved IMEIs
    - ReservedQuantity tracks IMEIs assigned to pending sales
  </action>
  <verify>
    <automated>cd D:\PhoneShop && dotnet build</automated>
  </verify>
  <done>Inventory tracking with stock levels, IMEI status, lookup functionality</done>
</task>

<task type="auto">
  <name>Task 7: Update navigation and layout</name>
  <files>
    - Views/Shared/_Layout.cshtml
    - Controllers/HomeController.cs
    - Views/Home/Index.cshtml
  </files>
  <action>
    **Update _Layout.cshtml:**
    - Add Inventory Management dropdown in navbar with items:
      - Products (Products/Index)
      - Categories (Categories/Index)
      - Brands (Brands/Index)
      - Suppliers (Suppliers/Index)
    - Add Inventory dropdown:
      - Stock Overview (Inventory/Index)
      - Import Orders (Imports/Index)
      - IMEI Lookup (Imeis/Lookup)

    **Update Home/Index.cshtml:**
    - Add dashboard-style overview with quick stats:
      - Total Products count
      - Low Stock Items count
      - Recent Imports count
      - Total Stock Value (formatted in VND)
    - Quick action buttons: Add Product, Create Import, View Inventory

    **Add Admin menu for Inventory section:**
    - Only Admin role can access: Categories, Brands, Suppliers
    - Staff can access: Products, Imports, Inventory (read)
    - All users need [Authorize] attribute
  </action>
  <verify>
    <automated>cd D:\PhoneShop && dotnet build</automated>
  </verify>
  <done>Navigation updated with Inventory section, Home dashboard with quick stats</done>
</task>

<task type="checkpoint:human-verify" gate="blocking">
  <what-built>Complete inventory and product catalog management with IMEI tracking</what-built>
  <how-to-verify>
    1. **Product CRUD test:**
       - Create a new product (e.g., "iPhone 15 Pro")
       - Set HasImei = true
       - Set PurchasePrice and SalePrice
       - Verify stock record created

    2. **Import Order test:**
       - Create import from supplier
       - Add product with quantity
       - Add IMEIs (e.g., 3 IMEI numbers)
       - Confirm import
       - Verify stock updated
       - Verify IMEIs created with status "Available"

    3. **IMEI Duplicate test:**
       - Try to add same IMEI to another import
       - Verify error message (INV-04)

    4. **Inventory tracking test:**
       - View Inventory/Index
       - Verify product shows correct stock quantity
       - View ByProduct to see IMEI list

    5. **Audit Trail test:**
       - Check InventoryMovements table
       - Verify import created movement records

    6. **Price formatting test:**
       - View products list
       - Verify prices display as "1.234.567 ₫" format
  </how-to-verify>
  <resume-signal>Type "approved" or describe issues to fix</resume-signal>
</task>

</tasks>

<verification>
1. Run `dotnet build` - must succeed without errors
2. Run `dotnet ef migrations add AddInventoryEntities` - creates migration
3. Apply migration: `dotnet ef database update`
4. Test product CRUD via browser
5. Test import order flow
6. Verify IMEI validation prevents duplicates
7. Verify audit trail records movements
</verification>

<success_criteria>
- [ ] PROD-01: User can add products (phones, accessories) - Add form with all fields
- [ ] PROD-02: User can edit product information - Edit form pre-populated
- [ ] PROD-03: User can view product list with search/filter - Search by name/SKU, filter by category/brand
- [ ] PROD-04: User can set product prices (purchase, sale) - Price fields with VND format
- [ ] PROD-05: IMEI tracking for phones (unique serial per device) - HasImei toggle, IMEI list per product
- [ ] IMPT-01: User can create import orders from suppliers - Import form with supplier selection
- [ ] IMPT-02: User can add serial IMEI to import orders - IMEI entry on import details
- [ ] IMPT-03: User can view import history - Import list with search/date filter
- [ ] IMPT-04: Import automatically increases inventory - Stock auto-updated on confirm
- [ ] INV-01: User can view current inventory levels - Inventory overview with quantities
- [ ] INV-02: User can view inventory by product - By-product stock details
- [ ] INV-03: User can view IMEI/serial status (available, sold, warranty) - Status filter and badges
- [ ] INV-04: System prevents duplicate IMEI - Unique constraint + validation error
- [ ] INV-05: Audit log for all inventory movements - InventoryMovements table populated
</success_criteria>

<output>
After completion, create `.planning/phases/02-inventory/01-SUMMARY.md`
</output>
