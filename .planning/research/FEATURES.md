# Feature Research

**Domain:** Mobile Phone Retail POS + Inventory + Reporting System
**Researched:** 2026-03-26
**Confidence:** MEDIUM

> **Research Note:** Information synthesized from Vietnamese POS market analysis (iBOS, PosApp, KiotViet, Viindoo), specialized phone retail POS systems (Cellivo, CellSmart POS, RepairDesk, GoFinicky MobileShop POS), and global POS feature standards. Vietnamese market-specific insights verified via multiple sources.

---

## Feature Landscape

### Table Stakes (Users Expect These)

Features users assume exist. Missing these = product feels incomplete or unusable for Vietnamese phone retail.

| Feature | Why Expected | Complexity | Notes |
|---------|--------------|------------|-------|
| **User Authentication** | Secure access control, staff accountability | LOW | Login/logout, password management, role-based access. Critical for tracking employee actions and preventing fraud. |
| **Product Catalog Management** | Core to all operations | MEDIUM | Support for phones (IMEI-tracked) and accessories (quantity-tracked). Product attributes: brand, model, color, storage, RAM, supplier, cost price, selling price. |
| **Import/Purchase Management** | Stock replenishment | MEDIUM | Record supplier orders, incoming inventory. Link IMEI numbers to purchase orders. Track landing costs (freight, duties). |
| **Retail Sales** | Core transaction type | MEDIUM | Quick checkout, IMEI selection for phones, accessory scanning. Print receipts. Link to customer records. |
| **Wholesale Sales** | Core transaction type | MEDIUM | Separate pricing tiers, bulk quantity support, B2B invoice generation. Often requires different tax treatment. |
| **Cash Payment Handling** | Primary payment method in Vietnam | LOW | Cash collection, change calculation, end-of-day cash reconciliation. |
| **Inventory Tracking** | Stock visibility | MEDIUM | Real-time stock levels, automatic deduction on sale. Low stock alerts. Stock adjustment capability. |
| **Basic Reporting** | Business visibility | MEDIUM | Sales by day/period, inventory status, revenue summaries. Exportable for review. |
| **Receipt/Invoice Printing** | Customer expectation, record-keeping | LOW | Print receipts at point of sale. Crystal Report per requirements. |
| **Data Persistence** | Business continuity | LOW | SQL Server storage, backup capability. |

### Differentiators (Competitive Advantage)

Features that set the product apart. Not required, but valuable for differentiation in Vietnamese market.

| Feature | Value Proposition | Complexity | Notes |
|---------|-------------------|------------|-------|
| **IMEI-Level Phone Tracking** | Every phone uniquely identified, prevents fraud | HIGH | Track each device from import through sale and warranty. Scan IMEI at checkout. Link to customer for warranty claims. Critical for phone retail. |
| **Warranty Management** | Reduces customer service friction | MEDIUM | Track warranty period per device (IMEI), warranty claims, repair history. Warranty expiry alerts. |
| **Repair/Service Management** | Revenue stream beyond sales | HIGH | Job tickets, device check-in/check-out, technician assignment, repair status tracking, parts inventory, cost estimation, customer notifications. |
| **Employee Commission Tracking** | Motivation and accountability | MEDIUM | Track sales by employee, calculate commissions based on configurable rules. Commission reports. Common in Vietnam phone stores. |
| **Cost & Profit Tracking** | Business decision-making | MEDIUM | Track purchase cost, selling price, calculate gross margin per transaction/product. Supports import cost + ancillary costs (shipping, accessories bundled). |
| **Sales by Employee Reports** | Performance management | LOW | Per requirements: report sales by employee. Essential for commission validation and performance review. |
| **Returns Handling** | Customer service, fraud prevention | MEDIUM | Process returns, link to original sale, update inventory. Time-based return policies. IMEI return tracking for phones. |
| **Ancillary Cost Tracking** | Complete cost picture | LOW | Track operating costs beyond COGS: rent, utilities, salaries, marketing. Required for true profit calculation. |

### Anti-Features (Commonly Requested, Often Problematic)

Features that seem good but create problems.

| Feature | Why Requested | Why Problematic | Alternative |
|---------|---------------|-----------------|-------------|
| **Real-time Inventory Alerts** | Proactive stock management | Creates notification fatigue, requires constant monitoring. Manual stock checks sufficient for single-store. | Stock reports on demand. Add alerts only if users request after launch. |
| **Multi-Store Support** | Business expansion | Significant complexity increase. Data sync, permission management, consolidated reporting. Out of scope per requirements. | Design for future multi-store but implement single-store only. |
| **Payment Gateway Integration** | Modern payment acceptance | PCI compliance complexity, transaction fees, integration maintenance. Cash/check only per requirements. | Support cash/check. Consider e-wallet QR codes (VNPay, MoMo, ZaloPay) as future phase. |
| **Customer Loyalty Programs** | Retention and repeat business | Adds complexity to every transaction. May not be used by single-store SME. | Track customer purchase history instead. Add loyalty as future phase. |
| **Real-time Cloud Sync** | Access from anywhere | Internet dependency, sync conflicts, infrastructure cost. Single-store can run locally. | Local-first with manual backup. Cloud sync as future feature. |
| **Complex Tiered Pricing** | Volume discounts, promotions | Rules complexity, edge cases, configuration overhead. | Simple percentage or fixed discount for v1. |
| **Automated Reordering** | Avoid stockouts | Requires supplier integration, demand forecasting, minimum viable data. Manual purchase orders sufficient. | Purchase order generation on demand. |

## Feature Dependencies

```
[User Authentication]
    └──required for──> [All Business Operations]

[Product Catalog]
    └──required for──> [Import Management]
    └──required for──> [Retail Sales]
    └──required for──> [Wholesale Sales]
    └──required for──> [Inventory Tracking]

[Import Management]
    └──feeds──> [Inventory Tracking]
    └──links to──> [Product Catalog (IMEI assignment)]

[Retail Sales]
    └──requires──> [Product Catalog]
    └──requires──> [Inventory Tracking]
    └──updates──> [Inventory (deduct)]
    └──generates──> [Sales Reports]

[Wholesale Sales]
    └──requires──> [Product Catalog]
    └──requires──> [Inventory Tracking]
    └──has──> [Separate Pricing Tier]

[Inventory Tracking]
    └──required by──> [Agency Reports (outgoing goods, stock levels)]
    └──required by──> [Basic Reports (stock status)]

[Returns Handling]
    └──requires──> [Original Sale Record]
    └──restores──> [Inventory]
    └──requires──> [IMEI Tracking (for phones)]

[Warranty Management]
    └──links to──> [Sold Device (IMEI)]
    └──links to──> [Customer Record]
    └──may create──> [Repair Job]

[Repair/Service Management]
    └──separate workflow from──> [Sales]
    └──uses──> [Product Catalog (parts)]
    └──tracks──> [Technician Performance]

[Sales by Employee]
    └──requires──> [User Authentication (employee identification)]
    └──required by──> [Employee Commission Tracking]

[Cost Tracking]
    └──feeds──> [Profit Reports]
    └──requires──> [Import Records]
    └──includes──> [Ancillary Cost Entry]

[Revenue Reports]
    └──aggregates──> [Sales Transactions]
    └──filters──> [By Day/Month/Year]
    └──requires──> [Cost Data]
```

### Dependency Notes

- **Sales requires Product Catalog and Inventory:** Every sale must reference existing products and update stock. These three are tightly coupled.
- **IMEI Tracking enhances Sales and Inventory:** Provides device-level specificity but adds complexity. Consider making IMEI optional for accessories.
- **Warranty links Sales to Repair:** Warranty claims come from sold devices. Repair jobs may create warranty records.
- **Employee tracking requires Authentication:** Staff must log in to attribute sales to individuals for commission.
- **Reports aggregate transactional data:** Clean transaction recording enables all reporting features.

## MVP Definition

### Launch With (v1)

Minimum viable product — what's needed to validate the concept for Vietnamese single-store phone retailer.

- [ ] **User Authentication** — Required for all operations. Login/logout, role-based permissions (owner/admin vs. staff).
- [ ] **Product Catalog** — Manage phones (with IMEI) and accessories. Basic attributes: name, brand, model, cost, price, stock quantity.
- [ ] **Import Management** — Record incoming inventory from suppliers. Assign IMEI numbers to imported phones.
- [ ] **Retail Sales** — Point-of-sale checkout with IMEI selection for phones, receipt printing. Cash payment handling.
- [ ] **Wholesale Sales** — B2B sales with separate pricing. Customer selection (business customers).
- [ ] **Inventory Tracking** — Real-time stock levels, automatic deduction on sale, manual adjustment capability.
- [ ] **Returns Handling** — Process returns, restore inventory, link to original sale.
- [ ] **Basic Reporting** — Sales summary (day/period), inventory status, outgoing goods report.
- [ ] **Revenue Reports** — Revenue by day, month, year. Print capability via Crystal Report.

### Add After Validation (v1.x)

Features to add once core is working and users request them.

- [ ] **Warranty Management** — Track warranty period per device, claim processing. *Trigger: Users report difficulty tracking warranty claims.*
- [ ] **Employee Commission Tracking** — Sales attribution to employees, commission calculation. *Trigger: Users ask about staff performance or commission.*
- [ ] **Cost & Profit Tracking** — Detailed cost tracking including ancillary costs, margin reports. *Trigger: Users need profit analysis beyond simple revenue.*
- [ ] **Sales by Employee Reports** — Performance reports per staff member. *Trigger: Multiple staff and need performance visibility.*

### Future Consideration (v2+)

Features to defer until product-market fit is established.

- [ ] **Repair/Service Management** — Job tickets, technician assignment, parts tracking. High complexity, requires dedicated workflow design.
- [ ] **Customer Management (CRM)** — Customer profiles, purchase history, contact info. Builds on basic transaction records.
- [ ] **Loyalty Programs** — Points, rewards, promotions. Adds complexity to all transactions.
- [ ] **Multi-Store Support** — Expand to multiple locations. Requires significant architectural changes.
- [ ] **Payment Gateway Integration** — Card/e-wallet payments. PCI compliance, integration complexity.
- [ ] **Cloud Sync / Remote Access** — Access from anywhere. Infrastructure and sync complexity.
- [ ] **Low Stock Alerts** — Automated notifications. Requires user notification preferences and thresholds.

## Feature Prioritization Matrix

| Feature | User Value | Implementation Cost | Priority |
|---------|------------|---------------------|----------|
| User Authentication | HIGH | LOW | P1 |
| Product Catalog | HIGH | MEDIUM | P1 |
| Import Management | HIGH | MEDIUM | P1 |
| Retail Sales | HIGH | MEDIUM | P1 |
| Wholesale Sales | HIGH | MEDIUM | P1 |
| Inventory Tracking | HIGH | MEDIUM | P1 |
| Returns Handling | MEDIUM | MEDIUM | P1 |
| Basic Reporting | HIGH | LOW | P1 |
| Revenue Reports (Day/Month/Year) | HIGH | MEDIUM | P1 |
| Receipt Printing (Crystal Report) | HIGH | LOW | P1 |
| IMEI-Level Phone Tracking | HIGH | HIGH | P1 |
| Warranty Management | MEDIUM | MEDIUM | P2 |
| Employee Commission Tracking | MEDIUM | MEDIUM | P2 |
| Cost & Profit Tracking | MEDIUM | MEDIUM | P2 |
| Sales by Employee Reports | MEDIUM | LOW | P2 |
| Repair/Service Management | MEDIUM | HIGH | P3 |
| Customer Management | LOW | MEDIUM | P3 |
| Loyalty Programs | LOW | MEDIUM | P3 |
| Multi-Store Support | LOW | HIGH | P3 |
| Payment Gateway | LOW | HIGH | P3 |

**Priority key:**
- P1: Must have for launch
- P2: Should have, add when possible
- P3: Nice to have, future consideration

## Competitor Feature Analysis

| Feature | KiotViet (Vietnam) | PosApp (Vietnam) | iBOS (Vietnam) | Cellivo/SumCloud (Phone-specific) | Our Approach |
|---------|-------------------|------------------|-----------------|----------------------------------|--------------|
| **Core POS** | Standard retail POS | Standard retail POS | Enterprise POS | Phone-specific POS | Focus on phone retail workflow |
| **IMEI Tracking** | Basic (optional) | Basic | Yes | **Core feature** | First-class IMEI support for phones |
| **Warranty Management** | Basic | Basic | Yes | **Yes, with alerts** | Include with expiry tracking |
| **Repair Tracking** | No | No | Optional module | **Core feature** | Defer to v2 (high complexity) |
| **Employee Commission** | Yes | Yes | Yes | **Yes** | Include in v1 |
| **Multi-Branch** | Yes | Yes | Yes | Limited | Single-store only for v1 |
| **Vietnamese Language** | Native | Native | Native | English | Native (critical for market) |
| **Local Payment** | MoMo, ZaloPay, VNPay | MoMo, ZaloPay, VNPay | Multiple | Limited | Cash/check only v1 |
| **E-Invoice (Vietnam Tax)** | Yes | Yes | Yes | No | Defer (complex compliance) |
| **Cost/Profit Tracking** | Basic | Basic | Yes | Yes | Include in v1 |
| **Reporting** | Standard | Standard | Advanced | Yes | Match requirements (Crystal Report) |

### Key Differentiators for PhoneShop

1. **Phone-Centric Design** — Unlike general Vietnamese POS (KiotViet, PosApp), PhoneShop is built for phone retailers from the ground up. IMEI tracking is first-class, not an add-on.

2. **IMEI + Sales + Warranty Integration** — Competitors like Cellivo separate these. PhoneShop integrates them: IMEI at import → sale → warranty → repair (v2).

3. **Vietnamese SME Focus** — Unlike international phone POS (RepairDesk, CellSmart), PhoneShop is built for Vietnamese business practices, Vietnamese language, and local reporting requirements (Crystal Report).

4. **Commission-First** — Vietnamese phone stores commonly use commission-based compensation. PhoneShop includes commission tracking in v1, where competitors often make it complex or paid-add-on.

## Sources

### Market Research
- [iBOS - Top 15+ POS Software in Vietnam (2025)](https://ibos.io/top-15-pos-software-in-vietnam/) — Market overview, competitive landscape
- [PosApp - Streamline Your Business](https://posapp.vn/en/) — Feature analysis, Vietnamese market requirements
- [6WResearch - Vietnam POS Software Market](https://www.6wresearch.com/industry-report/vietnam-pos-software-market) — Market size and trends
- [Vietnam Touch Screen POS Systems Market (LinkedIn)](https://www.linkedin.com/pulse/vietnam-touch-screen-pos-systems-market-scope-application-vfzqc) — Market projections

### Phone-Specific POS
- [SumCloud POS - Mobile Store POS Software](https://www.sumcloudpos.com/mobile-store-pos-software.html) — IMEI tracking, warranty management features
- [Cellivo - Cloud POS for Phone Shop](https://cellivo.com/) — Repair management, IMEI tracking
- [CellSmart POS - IMEI Tracking](https://www.cellsmartpos.com/blog/imei-tracking-inventory-management-software) — IMEI best practices
- [GoFinicky MobileShop POS](https://www.yuvaasoft.com/gofinicky_mobileshop_pos/) — Phone retail workflow
- [MobiBiz POS - 10 Must-Have Features](https://darkorange-ibis-837209.hostingersite.com/10-must-have-pos-features-for-mobile-phone-retailers/) — Feature checklist
- [Phoneo - Top 9 Features](https://seller.phoneo.in/blogs/b4/top-mobile-shop-software-features-2025) — Mobile shop software requirements

### Repair Management
- [RepairDesk - Wireless Retail & Repair](https://www.repairdesk.co/wireless-repair-shop-software/) — Repair POS features
- [CellStore - Repair Management](https://www.cellstoredev.com/features.php) — Repair workflow features

### Commission Tracking
- [STORIS - Commission Management](https://www.storis.com/educational-content/sales-team-commission-management/) — Commission calculation approaches
- [iQmetrix - Employee Commission](https://www.iqmetrix.com/interconnected-commerce/workforce-productivity/employee-commission-and-incentives) — Commission tracking patterns

### General POS
- [VTI - Best POS System Vietnam](https://vti.com.vn/choose-your-best-pos-system) — POS selection criteria
- [ClockGoGo - Best POS Vietnam 2026](https://www.clockgogo.com/blog/top-10-best-pos-system-vietnam-2026) — Market overview
- [Gitnux - Best Cell Phone Store POS 2026](https://gitnux.org/best/cell-phone-store-pos-software/) — Competitor comparison

---

*Feature research for: PhoneShop - Vietnamese Mobile Phone Retail POS*
*Researched: 2026-03-26*
