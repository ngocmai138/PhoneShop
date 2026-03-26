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
    - "User can see login page"
    - "User can login with valid credentials"
    - "User can logout from navbar"
    - "Session persists on page refresh"
    - "Admin can view user list"
    - "Admin can create new user"
    - "Admin can edit existing user"
    - "Admin can delete user"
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
      provides: "Navbar with auth state"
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
Implement complete authentication system with ASP.NET Core Identity including login/logout, session persistence, and admin user management.

Purpose: Secure access control foundation for all subsequent features
Output: Working login/logout, persistent sessions, admin user CRUD
</objective>

<context>
@D:\PhoneShop\PhoneShop.csproj
@D:\PhoneShop\Program.cs
@D:\PhoneShop\AGENTS.md

**Stack decisions from research:**
- ASP.NET Core 9.0 + EF Core 9 + SQL Server
- ASP.NET Core Identity for authentication
- Cookie-based session persistence
- Role-based authorization (Admin, Staff roles)
</context>

<tasks>

<task type="auto">
  <name>Task 1: Configure ASP.NET Core Identity with EF Core</name>
  <files>
    - PhoneShop.csproj
    - appsettings.json
    - Data/ApplicationDbContext.cs
    - Models/ApplicationUser.cs
  </files>
  <action>
    **Install NuGet packages:**
    - Microsoft.AspNetCore.Identity.EntityFrameworkCore
    - Microsoft.EntityFrameworkCore.SqlServer
    - Microsoft.EntityFrameworkCore.Design

    **Update PhoneShop.csproj** to add packages via PackageReference:
    ```xml
    <PackageReference Include="Microsoft.AspNetCore.Identity.EntityFrameworkCore" Version="9.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="9.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="9.0.0">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers</IncludeAssets>
    </PackageReference>
    ```

    **Update appsettings.json** to add ConnectionStrings:
    ```json
    "ConnectionStrings": {
      "DefaultConnection": "Server=localhost;Database=PhoneShop;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
    }
    ```

    **Create Data/ApplicationDbContext.cs:**
    - Inherit from IdentityDbContext<ApplicationUser>
    - Add DbSet for custom ApplicationUser
    - Override OnModelCreating to configure Identity tables with Vietnamese naming

    **Create Models/ApplicationUser.cs:**
    - Inherit from IdentityUser
    - Add FullName property (string, max 100)
    - Add CreatedAt property (DateTime)
    - Apply Vietnamese culture for date formatting

    **Update Program.cs:**
    - Add DbContext: builder.Services.AddDbContext<ApplicationDbContext>
    - Add Identity: builder.Services.AddIdentity<ApplicationUser, IdentityRole>
    - Configure cookie: 7-day expiration, sliding expiration, httpOnly
    - Add authentication middleware order (UseAuthentication before UseAuthorization)
  </action>
  <verify>
    <automated>cd D:\PhoneShop && dotnet build</automated>
  </verify>
  <done>Identity packages installed, DbContext created, Program.cs configured with Identity services</done>
</task>

<task type="auto">
  <name>Task 2: Create Login/Logout functionality</name>
  <files>
    - Controllers/AccountController.cs
    - Views/Account/Login.cshtml
    - Views/Shared/_Layout.cshtml
  </files>
  <action>
    **Create Controllers/AccountController.cs:**
    - GET /Account/Login - Return empty LoginViewModel
    - POST /Account/Login - Validate ModelState, FindByEmailAsync, CheckPasswordAsync, SignInManager.PasswordSignInAsync, redirect to /Home/Index on success, return error on failure
    - POST /Account/Logout - SignInManager.SignOutAsync, redirect to /Account/Login
    - Add [AllowAnonymous] attribute to Login actions
    - Add [Authorize] attribute to Logout action

    **Create Views/Account/Login.cshtml:**
    - Model: LoginViewModel with Email, Password properties
    - Bootstrap 5 card layout with form
    - Email input (type="email", required)
    - Password input (type="password", required)
    - "Remember me" checkbox
    - Submit button with loading state
    - Display error message for invalid login
    - Action points to correct POST endpoint

    **Update Views/Shared/_Layout.cshtml:**
    - Add using for Microsoft.AspNetCore.Identity
    - Inject SignInManager<ApplicationUser> and UserManager<ApplicationUser>
    - Show user name + logout button in navbar when authenticated
    - Show login link when not authenticated
    - Wrap protected content with @if (SignInManager.IsSignedIn(User))
  </action>
  <verify>
    <automated>cd D:\PhoneShop && dotnet build</automated>
  </verify>
  <done>Login page renders, credentials validated, session persists via cookie</done>
</task>

<task type="auto">
  <name>Task 3: Create User Management (Admin only)</name>
  <files>
    - Controllers/UsersController.cs
    - Views/Users/Index.cshtml
    - Views/Users/Create.cshtml
    - Views/Users/Edit.cshtml
    - Views/Users/Delete.cshtml
  </files>
  <action>
    **Create Controllers/UsersController.cs:**
    - Add [Authorize(Roles = "Admin")] attribute
    - GET /Users/Index - List all users using UserManager, show Email, FullName, LockoutStatus
    - GET /Users/Create - Return empty CreateUserViewModel
    - POST /Users/Create - Validate ModelState, CreateAsync with password, redirect to Index or show errors
    - GET /Users/Edit/{id} - Get user by Id, return EditUserViewModel
    - POST /Users/Edit/{id} - Update Email, FullName via UpdateAsync
    - GET /Users/Delete/{id} - Get user, return DeleteUserViewModel
    - POST /Users/Delete/{id} - DeleteAsync, redirect to Index
    - Add [ValidateAntiForgeryToken] to all POST actions
    - Prevent deletion of currently logged-in user

    **Create Views/Users/Index.cshtml:**
    - Bootstrap table with columns: Email, Full Name, Status, Actions
    - Status shows "Locked" or "Active" badge
    - Action buttons: Edit (pencil icon), Delete (trash icon)
    - Search/filter by email (optional enhancement)
    - "Create New User" button at top

    **Create Views/Users/Create.cshtml:**
    - Bootstrap form card
    - Email input (type="email", required, unique validation message)
    - Password input (type="password", required, min 6 chars)
    - Confirm Password input (type="password", required, compare validation)
    - Full Name input (maxlength 100)
    - Role dropdown: Admin, Staff (or use role checkboxes)
    - Submit + Cancel buttons
    - Display validation errors

    **Create Views/Users/Edit.cshtml:**
    - Bootstrap form card
    - Hidden Id field
    - Email input (readonly - cannot change email)
    - Full Name input (maxlength 100)
    - Lock/Unlock checkbox (for locking problematic users)
    - Role selection
    - Submit + Cancel buttons

    **Create Views/Users/Delete.cshtml:**
    - Confirmation card
    - Display user Email and Full Name
    - Warning message: "This action cannot be undone"
    - Confirm + Cancel buttons
    - [HttpPost] Delete action with anti-forgery validation
  </action>
  <verify>
    <automated>cd D:\PhoneShop && dotnet build</automated>
  </verify>
  <done>Admin can list, create, edit, and delete users. Non-admin users cannot access user management.</done>
</task>

<task type="checkpoint:human-verify" gate="blocking">
  <what-built>Complete authentication system with login/logout and user management</what-built>
  <how-to-verify>
    1. **Login test:**
       - Visit /Account/Login
       - Login with default admin account (if created via seed) or first created user
       - Verify redirect to Home/Index
       - Verify user name appears in navbar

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
  <resume-signal>Type "approved" or describe issues to fix</resume-signal>
</task>

</tasks>

<verification>
1. Run `dotnet build` - must succeed without errors
2. Run `dotnet ef migrations add InitialIdentity` - creates migration
3. Apply migration to create Identity tables in database
4. Test login/logout flow manually via browser
5. Test user management CRUD via admin account
</verification>

<success_criteria>
- [ ] AUTH-01: User can login with valid username/password - Login form accepts credentials, validates against database, redirects on success
- [ ] AUTH-02: User can logout from any page - Logout button in navbar works, clears session
- [ ] AUTH-03: Session persists on browser refresh - Cookie authentication configured, sliding expiration works
- [ ] AUTH-04: Admin can create/edit/delete users - Full CRUD operations functional with role-based authorization
</success_criteria>

<output>
After completion, create `.planning/phases/01-authentication/01-SUMMARY.md`
</output>
