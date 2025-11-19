FamilyTree Full Project (Skeleton)
=================================

This package contains a ready-to-fill skeleton for the FamilyTree project:

- backend/  -> ASP.NET Core 8 Web API (Code-First ready)
- frontend/ -> Angular 17 skeleton (dev server at port 4500)

What I prepared:
- Backend configured to listen on http://localhost:5400
- CORS allows http://localhost:4500
- appsettings.json contains connection string for LocalDB (change for SQL Server)
- Services, Controllers, Models and DbContext in place
- Frontend has `npm start` script to run Angular dev server on port 4500

Next steps you should run locally:
1. Backend:
   - `cd backend`
   - `dotnet restore`
   - `dotnet tool install --global dotnet-ef` (if not installed)
   - `dotnet ef migrations add InitialCreate`
   - `dotnet ef database update`
   - `dotnet run` (will run on http://localhost:5400)

2. Frontend:
   - `cd frontend`
   - `npm install`
   - `npm start` (will run on http://localhost:4500)

I can now:
- Fill complete controllers and frontend pages (login, dashboard, family tree)
- Add EF migrations and seed data
- Implement JWT auth end-to-end and Angular auth interceptor
- Implement tree UI with drag/drop

Tell me which piece to build next and I'll generate full code for it.
