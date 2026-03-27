# Lộ Trình: PhoneShop

**Dự án:** PhoneShop - Hệ Thống Quản Lý Bán Hàng Điện Thoại Di Động Việt Nam  
**Độ chi tiết:** Thô (3-5 giai đoạn)  
**Tạo:** 26-03-2026

---

## Phases

- [x] **Phase 1: Authentication** - Truy cập người dùng an toàn và quản lý tài khoản ✅
- [x] **Phase 2: Inventory & Product Catalog** - Quản lý sản phẩm và theo dõi tồn kho ✅
- [x] **Phase 3: Sales Operations** - Bán buôn, bán lẻ và xử lý đổi trả ✅
- [ ] **Phase 4: Billing & Reports** - Theo dõi chi phí và báo cáo kinh doanh toàn diện

---

## Phase Details

### Phase 1: Authentication

**Goal:** Người dùng có thể truy cập hệ thống một cách an toàn với kiểm soát truy cập phù hợp

**Depends on:** Không có (nền tảng)

**Requirements:** AUTH-01, AUTH-02, AUTH-03, AUTH-04

**Success Criteria** (điều kiện phải ĐÚNG):
1. Người dùng có thể đăng nhập với tên đăng nhập/mật khẩu hợp lệ
2. Phiên người dùng được duy trì khi làm mới trình duyệt mà không cần đăng nhập lại
3. Người dùng có thể đăng xuất từ bất kỳ trang nào trong ứng dụng
4. Quản trị viên có thể tạo, sửa và xóa tài khoản người dùng

**Plans:** 1/1 completed
- [x] 01-PLAN.md — Complete authentication with ASP.NET Core Identity (login/logout/user management) ✅

---

### Phase 2: Inventory & Product Catalog

**Goal:** Người dùng có thể quản lý danh mục sản phẩm và theo dõi tồn kho với hỗ trợ IMEI

**Depends on:** Phase 1 (yêu cầu xác thực để gán người dùng)

**Requirements:** PROD-01, PROD-02, PROD-03, PROD-04, PROD-05, IMPT-01, IMPT-02, IMPT-03, IMPT-04, INV-01, INV-02, INV-03, INV-04, INV-05

**Status:** ✅ COMPLETED (26-03-2026)

**Success Criteria** (điều kiện phải ĐÚNG):
1. Người dùng có thể thêm, sửa và xem sản phẩm với khả năng tìm kiếm/lọc ✅
2. Người dùng có thể đặt giá mua và giá bán cho mỗi sản phẩm ✅
3. Người dùng có thể theo dõi điện thoại bằng số serial IMEI duy nhất ✅
4. Người dùng có thể tạo đơn nhập hàng từ nhà cung cấp và gán IMEI cho đơn hàng ✅
5. Người dùng có thể xem mức tồn kho hiện tại theo sản phẩm và trạng thái IMEI ✅
6. Hệ thống ngăn chặn trùng lặp IMEI trong toàn bộ kho hàng ✅

**Plans:** 1/1 completed
- [x] 01-PLAN.md — Inventory & Product Catalog với IMEI tracking ✅

---

### Phase 3: Sales Operations

**Goal:** Người dùng có thể xử lý bán buôn và bán lẻ, xử lý đổi trả và quản lý giao dịch tiền mặt

**Depends on:** Phase 2 (yêu cầu danh mục sản phẩm và kho hàng)

**Requirements:** WSAL-01, WSAL-02, WSAL-03, WSAL-04, WSAL-05, RSAL-01, RSAL-02, RSAL-03, RSAL-04, RSAL-05, RSAL-06, RTN-01, RTN-02, RTN-03, RTN-04

**Status:** ✅ COMPLETED (26-03-2026)

**Success Criteria** (điều kiện phải ĐÚNG):
1. Người dùng có thể tạo đơn hàng bán buôn với các bậc giá theo số lượng ✅
2. Người dùng có thể tạo giao dịch bán lẻ (POS) với tìm kiếm sản phẩm ✅
3. Người dùng có thể gán IMEI cho đơn bán lẻ cho sản phẩm điện thoại ✅
4. Kho hàng được trừ nguyên tử khi bán hàng được xác nhận ✅
5. Người dùng có thể xử lý thanh toán tiền mặt và tạo biên nhận/hóa đơn ✅
6. Người dùng có thể xử lý đổi trả với lý do và khôi phục sản phẩm vào kho ✅

**Plans:** 1/1 completed
- [x] 01-PLAN.md — Sales Operations với wholesale, retail POS, và returns ✅

---

### Phase 4: Billing & Reports

**Goal:** Người dùng có thể theo dõi chi phí phụ và tạo báo cáo kinh doanh toàn diện

**Depends on:** Phase 3 (yêu cầu giao dịch bán hàng cho báo cáo)

**Requirements:** COST-01, COST-02, COST-03, ARPT-01, ARPT-02, ARPT-03, CRPT-01, CRPT-02, CRPT-03, CRPT-04, CRPT-05, CRPT-06, CRPT-07

**Success Criteria** (điều kiện phải ĐÚNG):
1. Người dùng có thể ghi nhận và phân loại chi phí phụ (tiền thuê, điện nước, v.v.)
2. Người dùng có thể xem báo cáo hàng xuất cho hoạt động đại lý
3. Người dùng có thể xem báo cáo tình trạng tồn kho với mức tồn kho hiện tại
4. Người dùng có thể xem báo cáo nhập/xuất theo sản phẩm
5. Người dùng có thể xem báo cáo bán hàng theo ngày và theo nhân viên
6. Người dùng có thể xem báo cáo doanh thu theo ngày, tháng và năm
7. Tất cả báo cáo có thể được in hoặc xuất

**Plans:** 1/1 planned
- [ ] 04-PLAN.md — Chi phí phụ và báo cáo kinh doanh (Expense CRUD, Agent Reports, Company Reports)

---

## Progress

| Phase | Plans Complete | Status | Completed |
|-------|----------------|--------|-----------|
| 1. Authentication | 1/1 | ✅ Hoàn thành | ✅ 26-03-2026 |
| 2. Inventory & Product Catalog | 1/1 | ✅ Hoàn thành | ✅ 26-03-2026 |
| 3. Sales Operations | 1/1 | ✅ Hoàn thành | ✅ 26-03-2026 |
| 4. Billing & Reports | 0/1 | Chưa bắt đầu | - |

---

## Research Flags

| Phase | Flag | Action |
|-------|------|--------|
| Phase 4 | Reporting Tool | Crystal Reports không hỗ trợ .NET Core. Cần quyết định: FastReport.OpenSource, SSRS2.NETCore, hoặc CrystalReportsRunner proxy |
| Phase 4 | E-Invoice | Tuân thủ Nghị định 70/2025 của Việt Nam - cần nghiên cứu yêu cầu cổng Tổng cục Thuế |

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

*Cập nhật lần cuối: 26-03-2026*
