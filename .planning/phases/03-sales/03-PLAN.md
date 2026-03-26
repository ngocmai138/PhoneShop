---
phase: 3
plan: 01
type: standard
autonomous: true
wave: 1
depends_on: [02-inventory]
requirements: [WSAL-01, WSAL-02, WSAL-03, WSAL-04, WSAL-05, RSAL-01, RSAL-02, RSAL-03, RSAL-04, RSAL-05, RSAL-06, RTN-01, RTN-02, RTN-03, RTN-04]
phase_name: Sales Operations
subsystem: Sales
tags: [wholesale, retail, pos, returns, transactions]
---

# Phase 3 Plan: Sales Operations

**Objective:** Implement wholesale and retail sales functionality with IMEI tracking, cash payments, and returns processing.

**Context:** Phase 2 (Inventory & Product Catalog) is complete. System has Products, Categories, Brands, and IMEI tracking.

---

## Success Criteria

1. User can create wholesale orders with quantity-based pricing tiers
2. User can create retail transactions (POS) with product search
3. User can assign IMEI to retail orders for phone products
4. Inventory is atomically deducted when sales are confirmed
5. User can process cash payments and generate receipts/invoices
6. User can process returns with reasons and restore products to inventory

---

## Tasks

### Task 1: Wholesale Order Data Models
**Type:** auto
**Behavior:** Create data models for wholesale orders

Create the following entities:
- `WholesaleOrder` - Main order with customer info, dates, status
- `WholesaleOrderItem` - Line items with product, quantity, unit price
- `WholesalePriceTier` - Quantity-based pricing (e.g., 10-49 units: 95%, 50+: 90%)

**Implementation:** Create Models/WholesaleOrder.cs, WholesaleOrderItem.cs, WholesalePriceTier.cs with proper relationships and foreign keys.

**Verification:** 
- Build succeeds without errors
- All relationships properly defined with virtual ICollection for lazy loading

---

### Task 2: Wholesale Order Controller
**Type:** auto
**Behavior:** Implement wholesale order CRUD operations

Create WholesaleController with:
- Index (list all orders with filtering by date/status)
- Create (new order form with product selection)
- Details (view order with items)
- Edit (update order status - Pending/Confirmed/Shipped/Cancelled)
- Delete (soft delete)

**Implementation:** Controllers/WholesaleController.cs

**Verification:**
- All CRUD endpoints respond correctly
- Model binding works properly

---

### Task 3: Wholesale Order Views
**Type:** auto
**Behavior:** Create Razor views for wholesale order management

Create Views:
- Wholesale/Index.cshtml - List with search/filter
- Wholesale/Create.cshtml - Form with product picker and quantity tiers
- Wholesale/Details.cshtml - Order details with items
- Wholesale/Edit.cshtml - Status update form

**Implementation:** Views/Wholesale/*.cshtml

**Verification:**
- Views render without errors
- Forms submit correctly

---

### Task 4: Retail/POS Data Models
**Type:** auto
**Behavior:** Create data models for retail transactions

Create entities:
- `RetailTransaction` - Main transaction with customer info, subtotal, tax, total, payment method
- `RetailTransactionItem` - Line items with product, quantity, unit price, IMEI (optional)

**Implementation:** Models/RetailTransaction.cs, RetailTransactionItem.cs

**Verification:**
- Build succeeds
- IMEI is nullable (only for phone products)

---

### Task 5: Retail POS Controller
**Type:** auto
**Behavior:** Implement retail transaction operations

Create RetailController with:
- Index (today's transactions)
- New (POS interface with product search)
- Details (receipt view)
- Search (lookup by transaction ID or IMEI)

**Implementation:** Controllers/RetailController.cs

**Verification:**
- All endpoints respond correctly
- Transaction creation works

---

### Task 6: Retail POS Views
**Type:** auto
**Behavior:** Create POS interface and receipt views

Create Views:
- Retail/Index.cshtml - Today's sales list
- Retail/New.cshtml - POS interface with quick product search
- Retail/Details.cshtml - Receipt/receipt view

**Implementation:** Views/Retail/*.cshtml

**Verification:**
- POS interface is functional
- Receipt displays correctly

---

### Task 7: Inventory Deduction on Sale
**Type:** auto
**Behavior:** Automatically deduct inventory when sales are confirmed

Implement:
- When WholesaleOrder status changes to Confirmed: deduct inventory based on items
- When RetailTransaction is created: deduct inventory for each item
- For phone products: mark specific IMEI as "Sold"
- Transaction should be atomic (all or nothing)

**Implementation:** Modify order confirmation logic in controllers to call inventory service

**Verification:**
- Inventory correctly decreases after sale
- IMEI status changes to "Sold" for phone products
- Transaction rolls back if inventory insufficient

---

### Task 8: Returns Data Models
**Type:** auto
**Behavior:** Create data models for return processing

Create entities:
- `ReturnRequest` - Main return with original transaction, reason, status
- `ReturnItem` - Items being returned with condition notes

**Implementation:** Models/ReturnRequest.cs, ReturnItem.cs

**Verification:**
- Build succeeds
- Relationships properly defined

---

### Task 9: Returns Controller
**Type:** auto
**Behavior:** Implement return processing operations

Create ReturnsController with:
- Index (list all returns)
- Create (new return request from original transaction)
- Details (view return details)
- Approve (process return - restore inventory)
- Reject (reject return request)

**Implementation:** Controllers/ReturnsController.cs

**Verification:**
- All endpoints respond correctly
- Return workflow functions properly

---

### Task 10: Returns Views
**Type:** auto
**Behavior:** Create views for return processing

Create Views:
- Returns/Index.cshtml - List of returns
- Returns/Create.cshtml - New return form with transaction lookup
- Returns/Details.cshtml - Return details
- Returns/Approve.cshtml - Approval confirmation

**Implementation:** Views/Returns/*.cshtml

**Verification:**
- Views render correctly
- Forms submit properly

---

### Task 11: Navigation and Menu Integration
**Type:** auto
**Behavior:** Add sales menu items to navigation

Update Layout to include:
- Wholesale Orders
- Retail/POS
- Returns

**Implementation:** Modify Views/Shared/_Layout.cshtml

**Verification:**
- Menu items appear in navigation
- All links work correctly

---

### Task 12: Overall Verification
**Type:** auto
**Behavior:** Verify complete sales operations functionality

Build and test:
- All CRUD operations work
- Inventory deduction works atomically
- IMEI tracking for retail sales
- Return processing restores inventory

Run full build verification and confirm all success criteria are met.

**Implementation:** Run dotnet build, verify no errors

**Verification:**
- Build succeeds
- All features functional

---

## Output Specification

### Key Files Created

| File | Purpose |
|------|---------|
| Models/WholesaleOrder.cs | Wholesale order entity |
| Models/WholesaleOrderItem.cs | Wholesale line item |
| Models/WholesalePriceTier.cs | Quantity pricing tiers |
| Models/RetailTransaction.cs | Retail transaction entity |
| Models/RetailTransactionItem.cs | Retail line item |
| Models/ReturnRequest.cs | Return request entity |
| Models/ReturnItem.cs | Return item entity |
| Controllers/WholesaleController.cs | Wholesale order CRUD |
| Controllers/RetailController.cs | Retail POS operations |
| Controllers/ReturnsController.cs | Return processing |
| Views/Wholesale/*.cshtml | Wholesale order views |
| Views/Retail/*.cshtml | Retail POS views |
| Views/Returns/*.cshtml | Returns views |

### Database Changes
- New tables: WholesaleOrders, WholesaleOrderItems, WholesalePriceTiers, RetailTransactions, RetailTransactionItems, ReturnRequests, ReturnItems
- Modified: InventoryStock (status column for IMEI)
