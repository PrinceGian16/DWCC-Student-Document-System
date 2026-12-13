# DWCC Student Document Request and Release Tracking System

ASP.NET Core MVC / C# / Entity Framework Core / SQLite application with a green-and-white responsive interface.

## Requirements
- .NET 8 SDK
- Internet connection for the Bootstrap CDN on first page load

## Run in Visual Studio Code
1. Extract this ZIP file.
2. Open the `DWCC_Document_System` folder in VS Code.
3. Open Terminal > New Terminal.
4. Run:

```powershell
dotnet restore
dotnet build
dotnet run
```

5. Open the local URL shown in the terminal (usually `https://localhost:7xxx` or `http://localhost:5xxx`).

The SQLite database `dwcc_documents.db` is created automatically on first run and sample document types and accounts are inserted.

## Demo accounts
| Role | Email | Password |
|---|---|---|
| Administrator | admin@dwcc.edu.ph | Admin123! |
| Personnel | personnel@dwcc.edu.ph | Staff123! |
| Student | student@dwcc.edu.ph | Student123! |

Change these demo passwords and remove demo accounts before deploying or using real student information.

## Main functions
- Student dashboard, request submission, request list, request details, status history.
- Personnel request queue, status updates, rejection remarks, ready-for-release and release confirmation.
- Administrator user management, role assignment, account activation/deactivation, document type management.
- Reports with date and status filters and browser printing.
- Manual payment estimate at **₱50.00 per copy**. The app does not connect to PayMongo or any online payment gateway. Actual payment verification remains a manual school-office process.

## Database
SQLite file: `dwcc_documents.db` in the application working directory. The application uses `EnsureCreated()` for first-run setup. If you change model structure during development, back up and remove the local database file to recreate it, or switch to EF Core migrations before preserving real data.

## Notes
- The initial Administrator, Personnel, and Student accounts are demo accounts for testing only.
- The system implements cookie authentication and password hashing using ASP.NET Core's `PasswordHasher`.
- Configure HTTPS, strong unique passwords, backups, and institutional approval before production use.
- The approved project documentation describes the roles, entities, and request workflow. Fees and payment steps are subject to the school's official policies; the ₱50 per-copy value here follows the project's separately selected manual-payment requirement.
