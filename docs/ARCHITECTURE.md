# RentGuard Finance — Architecture Documentation

## Clean Architecture Dependency Rule

```
                    ┌─────────────────────────────┐
                    │         RentGuard.API        │
                    │  (Controllers, Middleware)   │
                    └──────────────┬──────────────┘
                                   │ depends on
              ┌────────────────────┼────────────────────┐
              │                    │                    │
   ┌──────────▼──────┐  ┌─────────▼──────┐  ┌─────────▼──────┐
   │  RentGuard.     │  │  RentGuard.    │  │  RentGuard.    │
   │  Infrastructure │  │  Persistence   │  │  Shared        │
   │  (JWT, Serilog) │  │  (EF Core, DB) │  │  (DTOs, Wrap.) │
   └──────────┬──────┘  └─────────┬──────┘  └────────────────┘
              │                    │
              └────────┬───────────┘
                       │ depends on
              ┌────────▼───────────┐
              │  RentGuard.        │
              │  Application       │
              │  (MediatR, CQRS)   │
              └────────┬───────────┘
                       │ depends on
              ┌────────▼───────────┐
              │  RentGuard.Domain  │
              │  (Entities, Rules) │
              │  ← NO DEPENDENCIES │
              └────────────────────┘
```

## Data Flow (Command Example)

```
HTTP POST /api/v1/transactions
    │
    ▼
[Controller] → validates route/model binding
    │
    ▼
[MediatR] → dispatches CreateTransactionCommand
    │
    ▼
[LoggingBehavior] → logs request start
    │
    ▼
[ValidationBehavior] → runs FluentValidation
    │
    ▼
[CreateTransactionHandler] → business logic
    │
    ├── IUnitOfWork.Repository<Transaction>.AddAsync()
    │
    ├── IUnitOfWork.SaveChangesAsync()
    │       │
    │       ▼
    │   [ApplicationDbContext] → auto-audit fields
    │       │
    │       ▼
    │   [PostgreSQL] → persisted
    │
    └── Returns Result<TransactionDto>
    │
    ▼
[Controller] → wraps in ApiResponse<T>
    │
    ▼
HTTP 201 Created { succeeded: true, data: {...} }
```

## Mobile Architecture (MVVM)

```
View (XAML)
    │ Data Binding
    ▼
ViewModel (CommunityToolkit.MVVM)
    │ [ObservableProperty] [RelayCommand]
    ▼
Service Layer
    ├── IApiClient → HTTP → Backend API
    ├── IAuthService → JWT management
    ├── ISecureStorageService → Keychain/Keystore
    └── ILocalDatabaseService → SQLite (offline)
```
