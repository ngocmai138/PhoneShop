# Requirements: PhoneShop

**Defined:** 2026-03-26
**Core Value:** Enable efficient end-to-end management of mobile phone sales operations from purchase to after-sales service, with clear financial reporting for business decision-making.

## v1 Requirements

### Authentication

- [ ] **AUTH-01**: User can log in with username/password
- [ ] **AUTH-02**: User can log out from any page
- [ ] **AUTH-03**: User session persists across browser refresh
- [ ] **AUTH-04**: User account management (create, edit, delete users)

### Product Catalog

- [ ] **PROD-01**: User can add products (phones, accessories)
- [ ] **PROD-02**: User can edit product information
- [ ] **PROD-03**: User can view product list with search/filter
- [ ] **PROD-04**: User can set product pricing (buy price, sell price)
- [ ] **PROD-05**: IMEI tracking for phones (unique serial number per device)

### Import Management

- [ ] **IMPT-01**: User can create import orders from suppliers
- [ ] **IMPT-02**: User can add IMEI serials to import orders
- [ ] **IMPT-03**: User can view import history
- [ ] **IMPT-04**: Import increases inventory automatically

### Inventory

- [ ] **INV-01**: User can view current stock levels
- [ ] **INV-02**: User can view stock by product
- [ ] **INV-03**: User can view IMEI/serial status (available, sold, warranty)
- [ ] **INV-04**: System prevents duplicate IMEI entries
- [ ] **INV-05**: Audit trail for all inventory movements

### Wholesale Sales

- [ ] **WSAL-01**: User can create wholesale orders
- [ ] **WSAL-02**: User can search products and add to wholesale order
- [ ] **WSAL-03**: Wholesale price applied based on quantity tiers
- [ ] **WSAL-04**: Inventory deducted atomically on wholesale order confirm
- [ ] **WSAL-05**: User can print/export wholesale invoice

### Retail Sales

- [ ] **RSAL-01**: User can create retail (POS) transactions
- [ ] **RSAL-02**: User can scan/search products for retail sale
- [ ] **RSAL-03**: User can assign IMEI to retail sale (for phones)
- [ ] **RSAL-04**: Receipt/invoice generated for retail transaction
- [ ] **RSAL-05**: Retail transaction updates inventory atomically
- [ ] **RSAL-06**: User can process cash payments

### Returns

- [ ] **RTN-01**: User can process product returns
- [ ] **RTN-02**: Return reasons captured and tracked
- [ ] **RTN-03**: Returned products restored to inventory
- [ ] **RTN-04**: User can view returns history

### Ancillary Costs

- [ ] **COST-01**: User can record ancillary costs (rent, utilities, etc.)
- [ ] **COST-02**: Costs categorized for reporting
- [ ] **COST-03**: User can view cost history

### Agency Reports

- [ ] **ARPT-01**: User can view outgoing goods report
- [ ] **ARPT-02**: User can view inventory status report
- [ ] **ARPT-03**: Reports can be printed

### Company Reports

- [ ] **CRPT-01**: User can view import/export by product report
- [ ] **CRPT-02**: User can view sales by day report
- [ ] **CRPT-03**: User can view sales by employee report
- [ ] **CRPT-04**: User can view revenue report by day
- [ ] **CRPT-05**: User can view revenue report by month
- [ ] **CRPT-06**: User can view revenue report by year
- [ ] **CRPT-07**: Reports can be printed

## v2 Requirements

### Warranty & Service

- **WARR-01**: User can create warranty claims
- **WARR-02**: User can track warranty status
- **WARR-03**: User can manage repair service orders
- **WARR-04**: Warranty claims linked to original sale (via IMEI)

### Customer Management

- **CUST-01**: User can manage customer database
- **CUST-02**: Customer purchase history tracked
- **CUST-03**: Customer contact information stored

### Employee Management

- **EMPM-01**: User can manage employee records
- **EMPM-02**: Employee commission tracking
- **EMPM-03**: Sales attribution to employees

### E-Invoice Compliance

- **EINV-01**: Integration with Vietnamese tax authority (GDT)
- **EINV-02**: Real-time e-invoice transmission
- **EINV-03**: E-invoice validation and status tracking

## Out of Scope

| Feature | Reason |
|---------|--------|
| Multi-store/warehouse support | Single location per requirements |
| Payment gateway integration | Cash transactions only for v1 |
| Online store/e-commerce | Physical retail store focus |
| Mobile app | Web interface sufficient |
| Real-time inventory alerts | Manual stock checks for v1 |
| Customer loyalty programs | Add in future phases |

## Traceability

| Requirement | Phase | Status |
|-------------|-------|--------|
| AUTH-01 | Phase 1 | Pending |
| AUTH-02 | Phase 1 | Pending |
| AUTH-03 | Phase 1 | Pending |
| AUTH-04 | Phase 1 | Pending |
| PROD-01 | Phase 2 | Pending |
| PROD-02 | Phase 2 | Pending |
| PROD-03 | Phase 2 | Pending |
| PROD-04 | Phase 2 | Pending |
| PROD-05 | Phase 2 | Pending |
| IMPT-01 | Phase 2 | Pending |
| IMPT-02 | Phase 2 | Pending |
| IMPT-03 | Phase 2 | Pending |
| IMPT-04 | Phase 2 | Pending |
| INV-01 | Phase 2 | Pending |
| INV-02 | Phase 2 | Pending |
| INV-03 | Phase 2 | Pending |
| INV-04 | Phase 2 | Pending |
| INV-05 | Phase 2 | Pending |
| WSAL-01 | Phase 3 | Pending |
| WSAL-02 | Phase 3 | Pending |
| WSAL-03 | Phase 3 | Pending |
| WSAL-04 | Phase 3 | Pending |
| WSAL-05 | Phase 3 | Pending |
| RSAL-01 | Phase 3 | Pending |
| RSAL-02 | Phase 3 | Pending |
| RSAL-03 | Phase 3 | Pending |
| RSAL-04 | Phase 3 | Pending |
| RSAL-05 | Phase 3 | Pending |
| RSAL-06 | Phase 3 | Pending |
| RTN-01 | Phase 3 | Pending |
| RTN-02 | Phase 3 | Pending |
| RTN-03 | Phase 3 | Pending |
| RTN-04 | Phase 3 | Pending |
| COST-01 | Phase 4 | Pending |
| COST-02 | Phase 4 | Pending |
| COST-03 | Phase 4 | Pending |
| ARPT-01 | Phase 4 | Pending |
| ARPT-02 | Phase 4 | Pending |
| ARPT-03 | Phase 4 | Pending |
| CRPT-01 | Phase 4 | Pending |
| CRPT-02 | Phase 4 | Pending |
| CRPT-03 | Phase 4 | Pending |
| CRPT-04 | Phase 4 | Pending |
| CRPT-05 | Phase 4 | Pending |
| CRPT-06 | Phase 4 | Pending |
| CRPT-07 | Phase 4 | Pending |

**Coverage:**
- v1 requirements: 41 total
- Mapped to phases: 41
- Unmapped: 0 ✓

---
*Requirements defined: 2026-03-26*
*Last updated: 2026-03-26 after research synthesis*
