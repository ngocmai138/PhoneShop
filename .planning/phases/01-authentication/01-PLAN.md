---
phase: 01-authentication
plan: 01
type: execute
wave: 1
depends_on: []
files_modified:
  - PhoneShop.csproj
  - Program.cs
  - appsettings.json
  - Data/ApplicationDbContext.cs
  - Models/ApplicationUser.cs
  - Controllers/AccountController.cs
  - Controllers/UsersController.cs
  - Views/Account/Login.cshtml
  - Views/Shared/_Layout.cshtml
  - Views/Users/Index.cshtml
  - Views/Users/Create.cshtml
  - Views/Users/Edit.cshtml
  - Views/Users/Delete.cshtml
autonomous: false
requirements:
  - AUTH-01
  - AUTH-02
  - AUTH-03
  - AUTH-04
must_haves:
  truths:
    - "User có thể xem trang đăng nhập"
    - "User có thể đăng nhập với thông tin hợp lệ"
    - "User có thể đăng xuất từ navbar"
    - "Session được duy trì khi refresh trang"
    - "Admin có thể xem danh sách user"
    - "Admin có thể tạo user mới"
    - "Admin có thể sửa user hiện có"
    - "Admin có thể xóa user"
  artifacts:
    - path: "Data/ApplicationDbContext.cs"
      provides: "Identity database context"
      contains: "IdentityDbContext<ApplicationUser>"
    - path: "Controllers/AccountController.cs"
      provides: "Login/logout endpoints"
      exports: ["GET Login", "POST Login", "POST Logout"]
    - path: "Controllers/UsersController.cs"
      provides: "User management endpoints"
      exports: ["Index", "Create", "Edit", "Delete"]
    - path: "Views/Account/Login.cshtml"
      provides: "Login form UI"
    - path: "Views/Shared/_Layout.cshtml"
      provides: "Navbar với auth state"
      contains: "Login/Logout buttons"
  key_links:
    - from: "Program.cs"
      to: "Data/ApplicationDbContext.cs"
      via: "AddDbContext registration"
      pattern: "builder\\.Services\\.AddDbContext.*ApplicationDbContext"
    - from: "Program.cs"
      to: "Identity services"
      via: "AddIdentity registration"
      pattern: "builder\\.Services\\.AddIdentity"
    - from: "Views/Shared/_Layout.cshtml"
      to: "AccountController"
      via: "Form POST action"
      pattern: "asp-controller=\"Account\".*asp-action=\"Logout\""
    - from: "Controllers/UsersController.cs"
      to: "UserManager<ApplicationUser>"
      via: "Dependency injection"
      pattern: "UserManager<ApplicationUser>"
---

<objective>
Triển khai hệ thống authentication hoàn chỉnh với ASP.NET Core Identity bao gồm login/logout, session persistence, và admin user management.

Purpose: Nền tảng kiểm soát truy cập an toàn cho tất cả các tính năng tiếp theo
Output: Login/logout hoạt động, sessions persis, admin user CRUD
</objective>

<context>
@D:\PhoneShop\PhoneShop.csproj
@D:\PhoneShop\Program.cs
@D:\PhoneShop\AGENTS.md

**Quyết định stack từ research:**
- ASP.NET Core 9.0 + EF Core 9 + SQL Server
- ASP.NET Core Identity cho authentication
- Cookie-based session persistence
- Role-based authorization (Admin, Staff roles)
</context>

<tasks>

<task type="auto">
  <name>Task 1: Cấu hình ASP.NET Core Identity với EF Core</name>
  <files>
    - PhoneShop.csproj
    - appsettings.json
    - Data/ApplicationDbContext.cs
    - Models/ApplicationUser.cs
  </files>
  <action>
    **Cài đặt NuGet packages:**
    - Microsoft.AspNetCore.Identity.EntityFrameworkCore
    - Microsoft.EntityFrameworkCore.SqlServer
    - Microsoft.EntityFrameworkCore.Design

    **Cập nhật PhoneShop.csproj** để thêm packages qua PackageReference:
    ```xml
    <PackageReference Include="Microsoft.AspNetCore.Identity.EntityFrameworkCore" Version="9.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="9.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="9.0.0">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers</IncludeAssets>
    </PackageReference>
    ```

    **Cập nhật appsettings.json** để thêm ConnectionStrings:
    ```json
    "ConnectionStrings": {
      "DefaultConnection": "Server=localhost;Database=PhoneShop;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
    }
    ```

    **Tạo Data/ApplicationDbContext.cs:**
    - Inherit từ IdentityDbContext<ApplicationUser>
    - Thêm DbSet cho custom ApplicationUser
    - Override OnModelCreating để cấu hình Identity tables với Vietnamese naming

    **Tạo Models/ApplicationUser.cs:**
    - Inherit từ IdentityUser
    - Thêm property FullName (string, max 100)
    - Thêm property CreatedAt (DateTime)
    - Áp dụng Vietnamese culture cho date formatting

    **Cập nhật Program.cs:**
    - Thêm DbContext: builder.Services.AddDbContext<ApplicationDbContext>
    - Thêm Identity: builder.Services.AddIdentity<ApplicationUser, IdentityRole>
    - Cấu hình cookie: 7-day expiration, sliding expiration, httpOnly
    - Thêm authentication middleware order (UseAuthentication trước UseAuthorization)
  </action>
  <verify>
    <automated>cd D:\PhoneShop && dotnet build</automated>
  </verify>
  <done>Identity packages installed, DbContext created, Program.cs configured with Identity services</done>
</task>

<task type="auto">
  <name>Task 2: Tạo chức năng Login/Logout</name>
  <files>
    - Controllers/AccountController.cs
    - Views/Account/Login.cshtml
    - Views/Shared/_Layout.cshtml
  </files>
  <action>
    **Tạo Controllers/AccountController.cs:**
    - GET /Account/Login - Return empty LoginViewModel
    - POST /Account/Login - Validate ModelState, FindByEmailAsync, CheckPasswordAsync, SignInManager.PasswordSignInAsync, redirect to /Home/Index on success, return error on failure
    - POST /Account/Logout - SignInManager.SignOutAsync, redirect to /Account/Login
    - Thêm [AllowAnonymous] attribute vào Login actions
    - Thêm [Authorize] attribute vào Logout action

    **Tạo Views/Account/Login.cshtml:**
    - Model: LoginViewModel với Email, Password properties
    - Bootstrap 5 card layout với form
    - Email input (type="email", required)
    - Password input (type="password", required)
    - "Remember me" checkbox
    - Submit button với loading state
    - Display error message cho invalid login
    - Action points to correct POST endpoint

    **Cập nhật Views/Shared/_Layout.cshtml:**
    - Thêm using cho Microsoft.AspNetCore.Identity
    - Inject SignInManager<ApplicationUser> và UserManager<ApplicationUser>
    - Show user name + logout button in navbar khi authenticated
    - Show login link khi not authenticated
    - Wrap protected content với @if (SignInManager.IsSignedIn(User))
  </action>
  <verify>
    <automated>cd D:\PhoneShop && dotnet build</automated>
  </verify>
  <done>Login page renders, credentials validated, session persists via cookie</done>
</task>

<task type="auto">
  <name>Task 3: Tạo User Management (Admin only)</name>
  <files>
    - Controllers/UsersController.cs
    - Views/Users/Index.cshtml
    - Views/Users/Create.cshtml
    - Views/Users/Edit.cshtml
    - Views/Users/Delete.cshtml
  </files>
  <action>
    **Tạo Controllers/UsersController.cs:**
    - Thêm [Authorize(Roles = "Admin")] attribute
    - GET /Users/Index - List all users sử dụng UserManager, show Email, FullName, LockoutStatus
    - GET /Users/Create - Return empty CreateUserViewModel
    - POST /Users/Create - Validate ModelState, CreateAsync với password, redirect to Index hoặc show errors
    - GET /Users/Edit/{id} - Get user by Id, return EditUserViewModel
    - POST /Users/Edit/{id} - Update Email, FullName via UpdateAsync
    - GET /Users/Delete/{id} - Get user, return DeleteUserViewModel
    - POST /Users/Delete/{id} - DeleteAsync, redirect to Index
    - Thêm [ValidateAntiForgeryToken] vào tất cả POST actions
    - Prevent deletion của currently logged-in user

    **Tạo Views/Users/Index.cshtml:**
    - Bootstrap table với columns: Email, Full Name, Status, Actions
    - Status shows "Locked" or "Active" badge
    - Action buttons: Edit (pencil icon), Delete (trash icon)
    - Search/filter by email (optional enhancement)
    - "Create New User" button at top

    **Tạo Views/Users/Create.cshtml:**
    - Bootstrap form card
    - Email input (type="email", required, unique validation message)
    - Password input (type="password", required, min 6 chars)
    - Confirm Password input (type="password", required, compare validation)
    - Full Name input (maxlength 100)
    - Role dropdown: Admin, Staff (hoặc sử dụng role checkboxes)
    - Submit + Cancel buttons
    - Display validation errors

    **Tạo Views/Users/Edit.cshtml:**
    - Bootstrap form card
    - Hidden Id field
    - Email input (readonly - không thể change email)
    - Full Name input (maxlength 100)
    - Lock/Unlock checkbox (cho locking problematic users)
    - Role selection
    - Submit + Cancel buttons

    **Tạo Views/Users/Delete.cshtml:**
    - Confirmation card
    - Display user Email and Full Name
    - Warning message: "This action cannot be undone"
    - Confirm + Cancel buttons
    - [HttpPost] Delete action với anti-forgery validation
  </action>
  <verify>
    <automated>cd D:\PhoneShop && dotnet build</automated>
  </verify>
  <done>Admin có thể list, create, edit, và delete users. Non-admin users không thể access user management.</done>
</task>

<task type="checkpoint:human-verify" gate="blocking">
  <what-built>Complete authentication system với login/logout và user management</what-built>
  <how-to-verify>
    1. **Login test:**
       - Truy cập /Account/Login
       - Đăng nhập với default admin account (nếu đã tạo via seed) hoặc first created user
       - Verify redirect to Home/Index
       - Verify user name xuất hiện in navbar

    2. **Session persistence test:**
       - Refresh browser page
       - Verify still logged in (no redirect to login)

    3. **Logout test:**
       - Click logout button in navbar
       - Verify redirect to login page
       - Try accessing /Users/Index
       - Verify redirect to login (not authorized)

    4. **User management test (Admin):**
       - Create new user via /Users/Create
       - Edit user via /Users/Edit/{id}
       - Delete user via /Users/Delete/{id}
       - Verify all operations work correctly

    5. **Authorization test:**
       - Log in as non-admin user
       - Try accessing /Users/Index
       - Verify access denied
  </how-to-verify>
  <resume-signal>Type "approved" hoặc describe issues to fix</resume-signal>
</task>

</tasks>

<verification>
1. Chạy `dotnet build` - phải thành công không có lỗi
2. Chạy `dotnet ef migrations add InitialIdentity` - tạo migration
3. Apply migration để tạo Identity tables in database
4. Test login/logout flow manually qua browser
5. Test user management CRUD qua admin account
</verification>

<success_criteria>
- [ ] AUTH-01: User có thể login với username/password hợp lệ - Login form accepts credentials, validates against database, redirects on success
- [ ] AUTH-02: User có thể logout từ bất kỳ trang nào - Logout button in navbar works, clears session
- [ ] AUTH-03: Session được duy trì khi refresh browser - Cookie authentication configured, sliding expiration works
- [ ] AUTH-04: Admin có thể create/edit/delete users - Full CRUD operations functional with role-based authorization
</success_criteria>

<output>
Sau khi hoàn thành, tạo `.planning/phases/01-authentication/01-SUMMARY.md`
</output>
