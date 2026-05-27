# 🌿 RentGuard Finance
### *Kelola Keuangan Rental dengan Mudah*

> Enterprise-grade rental finance management system built with .NET MAUI + ASP.NET Core 9 + PostgreSQL

---

## 📋 Table of Contents

- [Architecture Overview](#architecture-overview)
- [Tech Stack](#tech-stack)
- [Project Structure](#project-structure)
- [Prerequisites](#prerequisites)
- [Quick Start (Docker)](#quick-start-docker)
- [Backend Setup (Manual)](#backend-setup-manual)
- [Mobile Setup](#mobile-setup)
- [Environment Variables](#environment-variables)
- [API Documentation](#api-documentation)
- [Architecture Decisions](#architecture-decisions)
- [Next Phase](#next-phase)

---

## 🏗️ Architecture Overview

```
┌─────────────────────────────────────────────────────────────┐
│                    .NET MAUI Mobile App                      │
│         (MVVM + CommunityToolkit + Offline-First)           │
└─────────────────────┬───────────────────────────────────────┘
                       │ HTTPS / REST API
┌─────────────────────▼───────────────────────────────────────┐
│                  ASP.NET Core 9 Web API                      │
│              (Clean Architecture + JWT Auth)                 │
│  ┌──────────┐ ┌────────────┐ ┌──────────┐ ┌─────────────┐  │
│  │  Domain  │ │Application │ │Infrastruc│ │ Persistence │  │
│  │ Entities │ │MediatR/CQRS│ │ture JWT  │ │  EF Core    │  │
│  │ Events   │ │Validation  │ │ Serilog  │ │  UnitOfWork │  │
│  └──────────┘ └────────────┘ └──────────┘ └──────────┬──┘  │
└──────────────────────────────────────────────────────┼──────┘
                                                        │
┌──────────────────────────────────────────────────────▼──────┐
│                    PostgreSQL 16                              │
│              (UUID, Audit Log, Extensions)                   │
└─────────────────────────────────────────────────────────────┘
```

---

## 🛠️ Tech Stack

| Layer | Technology |
|-------|-----------|
| **Mobile** | .NET MAUI 9, CommunityToolkit.MVVM, SQLite |
| **Backend** | ASP.NET Core 9, Clean Architecture |
| **ORM** | Entity Framework Core 9, Npgsql |
| **Database** | PostgreSQL 16 |
| **Auth** | JWT Bearer + Refresh Token |
| **Validation** | FluentValidation |
| **Mediator** | MediatR 12 |
| **Mapping** | AutoMapper 13 |
| **Logging** | Serilog (Console + File) |
| **Docs** | Swagger / OpenAPI |
| **Container** | Docker + Docker Compose |
| **CI/CD** | GitHub Actions |

---

## 📁 Project Structure

```
rentguard-finance/
├── 📱 mobile/
│   └── src/
│       └── RentGuard.Mobile/
│           ├── Features/
│           │   ├── Auth/          # Login, Register
│           │   ├── Dashboard/     # Financial summary
│           │   ├── Vehicles/      # Fleet management
│           │   ├── Transactions/  # Income/Expense
│           │   └── Reports/       # Analytics
│           ├── Services/
│           │   ├── Api/           # HTTP client
│           │   ├── Auth/          # JWT + SecureStorage
│           │   ├── Local/         # SQLite offline
│           │   └── Sync/          # Offline sync queue
│           ├── Themes/            # Color, Typography, Spacing
│           ├── Helpers/           # BaseViewModel
│           └── Converters/        # Value converters
│
├── 🔧 backend/
│   ├── RentGuard.sln
│   └── src/
│       ├── RentGuard.API/         # Controllers, Middleware, Swagger
│       ├── RentGuard.Application/ # MediatR, FluentValidation, AutoMapper
│       ├── RentGuard.Domain/      # Entities, Interfaces, Events
│       ├── RentGuard.Infrastructure/ # JWT, Serilog, Services
│       ├── RentGuard.Persistence/ # EF Core, Repository, UnitOfWork
│       └── RentGuard.Shared/      # DTOs, Wrappers, Constants
│
├── 🗄️ database/
│   ├── migrations/                # EF Core migrations (generated)
│   ├── seeds/                     # Data seeders
│   └── scripts/
│       └── init.sql               # PostgreSQL initialization
│
├── 🐳 docker/
│   ├── Dockerfile.backend
│   ├── docker-compose.yml
│   ├── docker-compose.dev.yml
│   └── .env.example
│
├── 📚 docs/                       # Architecture docs
└── 🔄 .github/workflows/          # CI/CD pipelines
```

---

## ✅ Prerequisites

| Tool | Version | Install |
|------|---------|---------|
| .NET SDK | 9.0+ | [dotnet.microsoft.com](https://dotnet.microsoft.com/download) |
| .NET MAUI | 9.0+ | `dotnet workload install maui` |
| Docker | 24.0+ | [docker.com](https://www.docker.com/get-started) |
| Docker Compose | 2.20+ | Included with Docker Desktop |
| PostgreSQL | 16+ | Via Docker (recommended) |

---

## 🚀 Quick Start (Docker)

### 1. Clone & Configure

```bash
git clone https://github.com/your-org/rentguard-finance.git
cd rentguard-finance

# Copy environment template
cp docker/.env.example docker/.env

# Edit .env with your values (especially JWT_SECRET_KEY)
nano docker/.env
```

### 2. Start All Services

```bash
# Production mode
cd docker
docker compose up -d

# Development mode (with hot reload)
docker compose -f docker-compose.yml -f docker-compose.dev.yml up -d
```

### 3. Verify Services

```bash
# Check all containers are running
docker compose ps

# View API logs
docker compose logs -f api

# Test API health
curl http://localhost:5000/health
curl http://localhost:5000/api/v1/health/ping
```

### 4. Access Swagger UI

Open: **http://localhost:5000/api-docs**

---

## 🔧 Backend Setup (Manual)

### 1. Install Dependencies

```bash
cd backend
dotnet restore RentGuard.sln
```

### 2. Configure Database

```bash
# Start PostgreSQL (Docker)
docker run -d \
  --name rentguard_postgres \
  -e POSTGRES_DB=rentguard_dev \
  -e POSTGRES_USER=rentguard_user \
  -e POSTGRES_PASSWORD=dev_password_123 \
  -p 5432:5432 \
  postgres:16-alpine
```

### 3. Apply Migrations

```bash
cd src/RentGuard.API

# Install EF Core tools (if not installed)
dotnet tool install --global dotnet-ef

# Create initial migration
dotnet ef migrations add InitialCreate \
  --project ../RentGuard.Persistence \
  --startup-project .

# Apply migrations
dotnet ef database update \
  --project ../RentGuard.Persistence \
  --startup-project .
```

### 4. Run the API

```bash
# Development
dotnet run --project src/RentGuard.API --environment Development

# Or with watch (hot reload)
dotnet watch run --project src/RentGuard.API
```

API will be available at:
- **HTTP**: http://localhost:5000
- **Swagger**: http://localhost:5000/api-docs
- **Health**: http://localhost:5000/health

---

## 📱 Mobile Setup

### 1. Install MAUI Workloads

```bash
# Install all MAUI workloads
dotnet workload install maui

# Or specific platforms
dotnet workload install maui-android
dotnet workload install maui-ios
```

### 2. Configure API URL

Edit `mobile/src/RentGuard.Mobile/AppConfig.cs`:

```csharp
#if DEBUG
// Android emulator: 10.0.2.2 maps to host localhost
public const string ApiBaseUrl = "http://10.0.2.2:5000/api/v1/";

// iOS simulator: use your machine's IP
// public const string ApiBaseUrl = "http://192.168.1.x:5000/api/v1/";
#endif
```

### 3. Run on Android

```bash
cd mobile/src/RentGuard.Mobile

# List available devices
dotnet build -t:Run -f net9.0-android

# Or via Visual Studio / Rider with Android emulator
```

### 4. Run on iOS (macOS only)

```bash
dotnet build -t:Run -f net9.0-ios \
  /p:RuntimeIdentifier=iossimulator-x64
```

---

## 🔐 Environment Variables

| Variable | Required | Description |
|----------|----------|-------------|
| `POSTGRES_DB` | Yes | Database name |
| `POSTGRES_USER` | Yes | Database user |
| `POSTGRES_PASSWORD` | Yes | Database password |
| `JWT_SECRET_KEY` | **Yes** | Min 32 chars random string |
| `JWT_ISSUER` | No | Default: `RentGuardAPI` |
| `JWT_AUDIENCE` | No | Default: `RentGuardClient` |
| `JWT_ACCESS_EXPIRY` | No | Minutes, default: `60` |
| `JWT_REFRESH_EXPIRY` | No | Days, default: `30` |
| `API_PORT` | No | Default: `5000` |
| `ASPNETCORE_ENVIRONMENT` | No | `Development`/`Production` |

---

## 📖 API Documentation

### Base URL
```
http://localhost:5000/api/v1
```

### Available Endpoints (Bootstrap Phase)

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| `GET` | `/health/ping` | API status & version | No |
| `GET` | `/health` | Full health check | No |
| `GET` | `/health/live` | Liveness probe | No |

> More endpoints will be added in Phase 2 (Auth, Vehicles, Transactions, Reports)

---

## 🏛️ Architecture Decisions

### Clean Architecture Layers

```
Domain → Application → Infrastructure/Persistence → API
```

- **Domain**: Pure C# — no framework dependencies. Entities, interfaces, domain events.
- **Application**: Business logic via MediatR CQRS. FluentValidation pipeline. AutoMapper.
- **Infrastructure**: Cross-cutting concerns — JWT, Serilog, email, external services.
- **Persistence**: EF Core + PostgreSQL. Generic repository + Unit of Work.
- **API**: Thin controllers. Delegates to MediatR. Global exception handler.
- **Shared**: DTOs, constants, response wrappers shared across layers.

### Key Patterns

| Pattern | Implementation |
|---------|---------------|
| CQRS | MediatR Commands/Queries |
| Repository | `IRepository<T>` + `GenericRepository<T>` |
| Unit of Work | `IUnitOfWork` coordinates transactions |
| Result Pattern | `Result<T>` — no exception-based flow control |
| API Response | `ApiResponse<T>` — consistent response shape |
| Soft Delete | `AuditableEntity.IsDeleted` + global query filter |
| Audit Trail | Auto-populated `CreatedBy/UpdatedBy` via `ICurrentUserService` |
| Domain Events | `IDomainEvent` + MediatR `INotification` |

---

## 🔄 Docker Commands

```bash
# Start all services
docker compose -f docker/docker-compose.yml up -d

# Stop all services
docker compose -f docker/docker-compose.yml down

# Stop and remove volumes (⚠️ deletes database data)
docker compose -f docker/docker-compose.yml down -v

# View logs
docker compose -f docker/docker-compose.yml logs -f api
docker compose -f docker/docker-compose.yml logs -f postgres

# Rebuild API image
docker compose -f docker/docker-compose.yml build api --no-cache

# Access PostgreSQL shell
docker exec -it rentguard_postgres psql -U rentguard_user -d rentguard_db

# Check health
docker compose -f docker/docker-compose.yml ps
```

---

## 🗺️ Next Recommended Phase

### Phase 2: Authentication Module
- [ ] User entity + UserRole
- [ ] Register / Login / Logout endpoints
- [ ] Refresh token rotation
- [ ] Biometric auth preparation (MAUI)
- [ ] Role-based authorization attributes

### Phase 3: Core Business Modules
- [ ] Vehicle/Fleet management
- [ ] Customer management
- [ ] Rental transaction CRUD
- [ ] Payment recording

### Phase 4: Financial Reports
- [ ] Income/Expense summary
- [ ] Monthly/yearly reports
- [ ] PDF export
- [ ] Dashboard analytics

### Phase 5: Offline Sync
- [ ] SQLite local schema
- [ ] Sync queue implementation
- [ ] Conflict resolution strategy
- [ ] Background sync service

---

## 👥 Team

Built with ❤️ for Indonesian rental businesses.

**RentGuard Finance** — *Kelola Keuangan Rental dengan Mudah*

---

*Bootstrap Phase Complete — Stop here and await Phase 2 approval.*
