# CampusConnect

CampusConnect is an ASP.NET Core MVC directory for university staff to register students, search the directory, and maintain student profiles and photos.

## Technologies

- .NET 10 / ASP.NET Core MVC
- Entity Framework Core 10
- SQLite
- Razor views, responsive CSS, and unobtrusive validation

## Requirements

- .NET 10 SDK
- Entity Framework Core CLI (`dotnet-ef` 10.x) for migration commands

Install the EF CLI if it is not already available:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.15
```

## Installation and database setup

From the project directory:

```powershell
dotnet restore
dotnet ef database update
dotnet run
```

The SQLite connection is configured in `appsettings.json`. The database file (`campusconnect.db`) is created in the application content directory. On startup, the application applies pending EF Core migrations without dropping existing data. The initial migration creates the student table, including the nullable `ProfileImagePath` column.

To create a new migration after changing the data model:

```powershell
dotnet ef migrations add DescriptiveMigrationName
dotnet ef database update
```

Open the local URL printed by `dotnet run`. No example students are inserted automatically; dashboard totals reflect the records actually in the database.

## Main functionality

- Dashboard with database-backed student, specialty, and profile-photo totals.
- Student create, details, edit, and confirmed-delete flows.
- Server-side search by first name, last name, or specialty.
- Five records per page, with numbered, previous, and next navigation that preserves the search.
- Kazakh-language responsive dashboard and profile pages.

## Profile image security

- Only `.jpg`, `.jpeg`, and `.png` extensions with matching JPEG/PNG MIME types are accepted.
- Empty files and files over 2 MiB are rejected; the uploaded bytes are checked for JPEG or PNG signatures.
- Files receive a GUID filename and are stored under `App_Data/ProfileImages`, outside `wwwroot`.
- The database stores a relative path. A controller action resolves only expected GUID image names and serves images with an explicit image content type and `nosniff`.
- Edit keeps the previous picture when no new upload is supplied. A replacement is saved and committed before the previous file is removed.
- Create and edit forms are protected by antiforgery validation; uploaded files are never executed.

## Application screenshots

The `screenshots/` directory contains real browser captures of the running application:

1. `01-dashboard.png` — database-backed dashboard.
2. `02-student-search.png` — matching student search.
3. `03-empty-results.png` — search with no matching students.
4. `04-page-one.png` and `05-page-two.png` — first and second result pages.
5. `06-profile-avatar.png` — profile with an uploaded image.
6. `07-invalid-extension.png` and `08-file-size-validation.png` — server-side upload errors.
