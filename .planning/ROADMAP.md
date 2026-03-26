# PhoneShop Roadmap

**Project:** PhoneShop - Vietnamese Mobile Phone Sales Management System  
**Granularity:** Coarse (3-5 phases)  
**Created:** 2026-03-26

---

## Phases

- [ ] **Phase 1: Authentication** - Secure user access and account management
- [ ] **Phase 2: Inventory & Product Catalog** - Product management and stock tracking
- [ ] **Phase 3: Sales Operations** - Wholesale, retail, and returns handling
- [ ] **Phase 4: Billing & Reports** - Cost tracking and comprehensive reporting

---

## Phase Details

### Phase 1: Authentication

**Goal:** Users can securely access the system with appropriate access controls

**Depends on:** Nothing (foundation)

**Requirements:** AUTH-01, AUTH-02, AUTH-03, AUTH-04

**Success Criteria** (what must be TRUE):
1. User can log in with valid username/password credentials
2. User session persists across browser refreshes without re-authentication
3. User can log out from any page in the application
4. Administrators can create, edit, and delete user accounts

**Plans:** TBD

---

### Phase 2: Inventory & Product Catalog

**Goal:** Users can manage product catalog and track inventory with IMEI support

**Depends on:** Phase 1 (authentication required for user attribution)

**Requirements:** PROD-01, PROD-02, PROD-03, PROD-04, PROD-05, IMPT-01, IMPT-02, IMPT-03, IMPT-04, INV-01, INV-02, INV-03, INV-04, INV-05

**Success Criteria** (what must be TRUE):
1. User can add, edit, and view products with search/filter capability
2. User can set buy price and sell price for each product
3. User can track phones by unique IMEI serial numbers
4. User can create import orders from suppliers and assign IMEI to orders
5. User can view current stock levels by product and IMEI status
6. System prevents duplicate IMEI entries across all inventory

**Plans:** TBD

---

### Phase 3: Sales Operations

**Goal:** Users can process wholesale and retail sales, handle returns, and manage cash transactions

**Depends on:** Phase 2 (requires product catalog and inventory)

**Requirements:** WSAL-01, WSAL-02, WSAL-03, WSAL-04, WSAL-05, RSAL-01, RSAL-02, RSAL-03, RSAL-04, RSAL-05, RSAL-06, RTN-01, RTN-02, RTN-03, RTN-04

**Success Criteria** (what must be TRUE):
1. User can create wholesale orders with quantity-based pricing tiers
2. User can create retail (POS) transactions with product search
3. User can assign IMEI to retail sales for phone products
4. Inventory is deducted atomically when sales are confirmed
5. User can process cash payments and generate receipts/invoices
6. User can process returns with reasons and restore products to inventory

**Plans:** TBD

---

### Phase 4: Billing & Reports

**Goal:** Users can track ancillary costs and generate comprehensive business reports

**Depends on:** Phase 3 (requires sales transactions for reporting)

**Requirements:** COST-01, COST-02, COST-03, ARPT-01, ARPT-02, ARPT-03, CRPT-01, CRPT-02, CRPT-03, CRPT-04, CRPT-05, CRPT-06, CRPT-07

**Success Criteria** (what must be TRUE):
1. User can record and categorize ancillary costs (rent, utilities, etc.)
2. User can view outgoing goods report for agency operations
3. User can view inventory status report with current stock levels
4. User can view import/export report by product
5. User can view sales reports by day and by employee
6. User can view revenue reports by day, month, and year
7. All reports can be printed or exported

**Plans:** TBD

---

## Progress

| Phase | Plans Complete | Status | Completed |
|-------|----------------|--------|-----------|
| 1. Authentication | 0/1 | Not started | - |
| 2. Inventory & Product Catalog | 0/1 | Not started | - |
| 3. Sales Operations | 0/1 | Not started | - |
| 4. Billing & Reports | 0/1 | Not started | - |

---

## Research Flags

| Phase | Flag | Action |
|-------|------|--------|
| Phase 4 | Reporting Tool | Crystal Reports does NOT support .NET Core. Decision required: FastReport.OpenSource, SSRS2.NETCore, or CrystalReportsRunner proxy |
| Phase 4 | E-Invoice | Vietnamese Decree 70/2025 compliance - research GDT portal requirements |

---

## Dependencies

```
Phase 1 (Authentication)
    │
    ▼
Phase 2 (Inventory & Product Catalog)
    │
    ▼
Phase 3 (Sales Operations)
    │
    ▼
Phase 4 (Billing & Reports)
```

---

*Last updated: 2026-03-26*
