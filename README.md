# RentGuard Finance
Kelola Keuangan Rental dengan Mudah

## Bootstrap Scope
Initial enterprise foundation only: clean architecture backend, MAUI MVVM mobile skeleton, shared contracts, Docker, and CI bootstrap.

## Folder Structure
- `mobile/` .NET MAUI app foundation
- `backend/` ASP.NET Core Clean Architecture foundation
- `database/` migration and seeder placeholder
- `docker/` containerization assets
- `docs/` architecture documentation

## Run Backend (Local)
1. `dotnet restore backend/src/RentGuard.API/RentGuard.API.csproj`
2. `dotnet run --project backend/src/RentGuard.API/RentGuard.API.csproj`
3. Open `http://localhost:5000/swagger` (dev)

## Run Mobile
1. Open `mobile/src/RentGuard.Mobile` in Visual Studio 2022+ with MAUI workload.
2. Set Android/iOS target and run.

## Docker
1. `docker compose -f docker/docker-compose.yml up --build -d`
2. API: `http://localhost:8080`
3. Health: `http://localhost:8080/health`

## Environment
- Development: `backend/src/RentGuard.API/appsettings.Development.json`
- Production: `backend/src/RentGuard.API/appsettings.Production.json`
