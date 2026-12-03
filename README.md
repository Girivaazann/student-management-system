# Student Management — ADO.NET
Open StudentManagement.API.sln in Visual Studio 2022 with .NET 8 SDK. Existing SQL Server connection and user-secrets ID are retained. For a fresh database run Database/setup.sql in SSMS; it does not replace existing tables or procedures. Adjust DefaultConnection in appsettings.json for your server. In Developer PowerShell from the solution folder run:

```powershell
$bytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$key = [Convert]::ToBase64String($bytes)
$rng.Dispose()
dotnet user-secrets set 'Jwt:Key' $key --project StudentManagement.API
```

Run HTTPS profile (F5), open https://localhost:7168/ . Swagger is at /swagger. Internet access is required for AngularJS CDN. Register a student account. For local development only, an authorized database administrator can promote a dedicated registered teacher account using `UPDATE dbo.Users SET RoleId=(SELECT RoleId FROM dbo.Roles WHERE RoleName='Teacher') WHERE Email='your-teacher@example.com';` in StudentManagementDB_ADONET. Log in again after role changes. Never expose the JWT key or tokens.

## Verification
Teacher can list, add, edit and delete students. Student can list/read records only. Unauthenticated API requests should return 401; student writes should return 403. Existing xUnit tests: `dotnet test` (integration tests require configured SQL Server). Frontend: cd FrontendTests, npm install, npm test (Chrome required). The supplied old coverage report was removed because it predates these changes. No new coverage or runtime success is claimed. AngularJS is legacy and used here for the assignment.

## Architecture
AngularJS controllers and services call ASP.NET Core controllers using HTTP and JWT. Controllers call services, which validate inputs and delegate to ADO.NET repositories. SQL commands use typed parameters. Public registration assigns Student role only. Teacher-only write authorization is enforced server-side, not just in the UI.
