---
phase: 3
plan: 01
subsystem: Sales
tags: [wholesale, retail, pos, returns, transactions]
phase_name: Sales Operations

## Dependency Graph

**Requires:**
- Phase 2 (Inventory & Product Catalog)

**Provides:**
- Wholesale order management
- Retail/POS transactions
- Return processing
- Inventory deduction on sale
- IMEI tracking for retail sales

**Affects:**
- Inventory (stock reduction)
- IMEI (status changes to Sold/Available)
- Financial reports

---

## Tech Stack

**Added:**
- `Models/Entities/WholesaleOrder.cs` - WholesaleOrder, WholesaleOrderItem, WholesalePriceTier entities
- `Models/Entities/RetailTransaction.cs` - RetailTransaction, RetailTransactionItem entities
- `Models/Entities/ReturnRequest.cs` - ReturnRequest, ReturnItem entities
- `Models/Enums/WholesaleOrderStatus.cs` - Order status enum
- `Models/Enums/RetailTransactionStatus.cs` - Retail status + PaymentMethod enums
- `Models/Enums/ReturnStatus.cs` - Return type, status, reason, refund method, item condition enums
- `Controllers/WholesaleController.cs` - CRUD + inventory deduction
- `Controllers/RetailController.cs` - POS + inventory deduction + IMEI tracking
- `Controllers/ReturnsController.cs` - Return processing + inventory restoration

**Patterns:**
- ASP.NET Core MVC with Entity Framework Core
- Repository pattern through DbContext
- ViewModels for complex forms
- AJAX product search in POS
- Inventory movement audit trail

---

## Key Decisions

| Decision | Rationale | Date |
|----------|-----------|------|
| WholesaleOrder without User reference | Simplified for v1 - just store customer name/phone/address | 26-03-2026 |
| Use Sale MovementType for both wholesale/retail | Single movement type simplifies reporting | 26-03-2026 |
| IMEI optional for retail items | Only phones require IMEI, accessories don't | 26-03-2026 |

---

## Key Files Created

### Models/Entities/
- `WholesaleOrder.cs` - Wholesale order with items and pricing tiers
- `RetailTransaction.cs` - Retail transaction with items and payment info
- `ReturnRequest.cs` - Return request with items and processing info

### Models/Enums/
- `WholesaleOrderStatus.cs` - Pending/Confirmed/Shipped/Cancelled/Completed
- `RetailTransactionStatus.cs` - Status + PaymentMethod (Cash/Card/Transfer)
- `ReturnStatus.cs` - ReturnType/ReturnStatus/ReturnReason/RefundMethod/ReturnItemCondition

### Controllers/
- `WholesaleController.cs` - Wholesale order CRUD with inventory deduction on confirm
- `RetailController.cs` - POS with product search, IMEI selection, inventory deduction
- `ReturnsController.cs` - Return processing with inventory restoration

### Views/
- `Views/Wholesale/Index.cshtml, Create.cshtml, Details.cshtml, Edit.cshtml`
- `Views/Retail/Index.cshtml, New.cshtml, AddItem.cshtml, Details.cshtml`
- `Views/Returns/Index.cshtml, Create.cshtml, Details.cshtml, Edit.cshtml, Approve.cshtml, Reject.cshtml`

### Database
- Migration: `AddSalesEntities` - Creates all sales-related tables

---

## Success Criteria Status

| Criterion | Status |
|-----------|--------|
| User can create wholesale orders with quantity-based pricing tiers | ✅ Implemented |
| User can create retail transactions (POS) with product search | ✅ Implemented |
| User can assign IMEI to retail orders for phone products | ✅ Implemented |
| Inventory is atomically deducted when sales are confirmed | ✅ Implemented |
| User can process cash payments and generate receipts | ✅ Implemented |
| User can process returns with reasons and restore inventory | ✅ Implemented |

---

## Deviations from Plan

None - plan executed exactly as written.

---

## Metrics

- **Duration:** ~21 minutes
- **Completed:** 26-03-2026
- **Tasks Completed:** 12/12
- **Files Created:** 20+ entities, controllers, views
- **Database Tables:** 8 new tables

---

*Created: 26-03-2026*
