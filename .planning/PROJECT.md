# PhoneShop

## What This Is

A comprehensive mobile phone sales management system that handles the full business operations including inventory management, wholesale/retail sales, warranty/repair services, returns handling, and cost tracking. Includes reporting capabilities for agency operations (inventory, outgoing goods) and company-wide reporting (sales by employee, revenue by period).

## Core Value

Enable efficient end-to-end management of mobile phone sales operations from purchase to after-sales service, with clear financial reporting for business decision-making.

## Requirements

### Validated

(None yet — ship to validate)

### Active

- [ ] User authentication (login/logout, account management)
- [ ] Product catalog management (phones, accessories)
- [ ] Import management (supplier orders, incoming inventory)
- [ ] Wholesale sales management
- [ ] Retail sales management
- [ ] Warranty service management
- [ ] Repair service management
- [ ] Returns handling
- [ ] Ancillary cost tracking
- [ ] Agency reports (outgoing goods, inventory levels)
- [ ] Company reports (import/export by product, sales by day/employee)
- [ ] Revenue reports by day/month/year with print capability

### Out of Scope

- Real-time inventory alerts — manual stock checks sufficient for v1
- Customer loyalty programs — add in future phases
- Multi-store/warehouse support — single location only
- Payment gateway integration — cash/check transactions only

## Context

- **Existing project**: ASP.NET Core 9.0 MVC boilerplate already created in D:\PhoneShop
- **Language**: Vietnamese business requirements document provided
- **Scope**: Single-store management, likely targeting small-to-medium phone retail businesses in Vietnam

## Constraints

- **Tech Stack**: C#, ASP.NET Core 9.0, SQL Server, Crystal Report
- **Database**: SQL Server required per requirements
- **Reporting**: Crystal Report for all report designs

## Key Decisions

| Decision | Rationale | Outcome |
|----------|-----------|---------|
| ASP.NET Core 9.0 MVC | Existing boilerplate, supports required features | — Pending |
| SQL Server | Required per project specifications | — Pending |
| Crystal Report | Required for report generation | — Pending |

---
*Last updated: 2026-03-26 after initialization*
