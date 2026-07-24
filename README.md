# RS Warehouse

RS Warehouse is a beginner-friendly billing software project using:

- ASP.NET Core Web API (.NET 8)
- Entity Framework Core (Database First)
- SQL Server
- React + Vite + Axios frontend

## Project Structure

- Controllers/
- Models/
- DTOs/
- Services/
- Data/
- frontend/

## Backend Setup

1. Open terminal in the project root.
2. Update connection string in appsettings.json.
3. Run backend:

   dotnet run

## Frontend Setup

1. Open terminal in frontend folder.
2. Install packages:

   npm install

3. Run frontend:

   npm run dev

## Database First Scaffold Command

Run this command from Package Manager Console when schema changes:

Scaffold-DbContext "Server=YOUR_SERVER;Database=sanitary_project;Trusted_Connection=True;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Context ApplicationDbContext -ContextDir Data -UseDatabaseNames -NoOnConfiguring -Force

## Notes

- No authentication or JWT.
- No repository pattern.
- No interfaces or implementation folders.
- Services are simple and beginner-friendly.
