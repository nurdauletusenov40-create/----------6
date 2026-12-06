# Bug Fix Report

## Issue 1: Identity migration creation failed

**Problem description:** EF Core migration generation failed for `AppDbContext` with an Identity passkey key error.

**Root cause:** `AppDbContext.OnModelCreating` overrode Identity model configuration and did not call `base.OnModelCreating(modelBuilder)`.

**Solution:** Added the base Identity model configuration before configuring the `Student` entity.

**Files modified:** `Data/AppDbContext.cs`

**Verification:** `dotnet ef migrations add AddIdentityAndAdminRoles` completed successfully, and `dotnet ef database update --context AppDbContext` applied the migration without deleting existing Student records.

## Issue 2: Student administration lacked authentication and role protection

**Problem description:** The original application allowed unauthenticated users to view protected student pages, and create/edit/delete actions were not restricted by a role.

**Root cause:** The application had no ASP.NET Core Identity registration/login pipeline and no authorization attributes on the student controller.

**Solution:** Added `ApplicationUser`, Identity services, account login/registration/logout views, cookie configuration, and `[Authorize]`/`[Authorize(Roles = "Admin")]` attributes. Admin-only navigation and action links are now hidden from students.

**Files modified:** `Program.cs`, `Models/ApplicationUser.cs`, `ViewModels/AuthViewModels.cs`, `Controllers/AccountController.cs`, `Controllers/StudentsController.cs`, `Views/Account/*`, `Views/Shared/_Layout.cshtml`, `Views/Students/Index.cshtml`, `Views/Students/Details.cshtml`.

**Verification:** Automated test T03 confirmed `/Students` redirects an anonymous request to `/Account/Login`; direct controller authorization protects create/edit/delete actions.

## Issue 3: Published clean environment had no migrated database

**Problem description:** The first run of the published output failed at startup because the publish folder had no SQLite database and therefore lacked Identity tables.

**Root cause:** SQLite databases are intentionally excluded from source control and were not copied into the clean publish directory.

**Solution:** The migrated database was copied to the publish folder for clean-environment verification, and deployment documentation requires an explicit database location plus manual migration.

**Files modified:** No application source was changed for this issue; `publish/campusconnect.db` is a generated, ignored deployment artifact.

**Verification:** The second published-application process started successfully and returned HTTP 200 from `/` in Production mode.
