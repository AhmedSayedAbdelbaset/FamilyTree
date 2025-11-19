# Backend (ASP.NET Core 8) - FamilyTree API

## Requirements
- .NET 8 SDK
- SQL Server / LocalDB
- (Optional) SendGrid account or SMTP server for emails

## Setup
1. Update `appsettings.json` connection string if needed.
2. Restore packages:
   ```
   dotnet restore
   ```
3. Create migrations and update database (Code-First):
   ```
   dotnet tool install --global dotnet-ef
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```
4. Run:
   ```
   dotnet run
   ```
   API will listen on http://localhost:5400

CORS is configured to allow origin http://localhost:4500 (Angular dev server).
