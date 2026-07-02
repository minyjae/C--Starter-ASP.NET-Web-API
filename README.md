# C# ASP.NET Core Clean Architecture Starter

A production-ready starter template for ASP.NET Core Web API using Clean Architecture.
Includes JWT authentication, BCrypt password hashing, FluentValidation, EF Core with PostgreSQL, and Swagger.

## Architecture

```
Starter.Domain          -- Entities, interfaces, enums. Zero external dependencies.
Starter.Application     -- Services, DTOs, validators, service interfaces.
Starter.Infrastructure  -- EF Core DbContext, repositories, JwtService, PasswordHasher.
Starter.WebAPI          -- Controllers, middleware, Program.cs.
```

Dependency rule: **Domain <- Application <- (Infrastructure, WebAPI)**

Infrastructure and WebAPI both depend on Application (via interfaces), but never on each other.

```
Starter.sln
  Starter.Domain/
    Entities/
      User.cs                  Entity with private constructor + static Create method
    Interfaces/
      IUserRepository.cs       Repository contract (Domain defines it; Infrastructure implements it)
    Enums/
      UserRole.cs
  Starter.Application/
    DTOs/
      AuthDto.cs               RegisterDto, LoginDto, AuthResponseDto
    Interfaces/
      IAuthService.cs
      IJwtService.cs
      IPasswordHasher.cs
    Services/
      AuthService.cs           Orchestrates repo + hasher + jwt
    Validators/
      RegisterValidator.cs     FluentValidation
      LoginValidator.cs
    DependencyInjection.cs     AddApplication() extension method
  Starter.Infrastructure/
    Data/
      AppDbContext.cs          EF Core DbContext (Users only)
      AppDbContextFactory.cs   Design-time factory for EF CLI tools
    Repositories/
      UserRepository.cs
    Services/
      JwtService.cs            HS256, 7-day tokens
      PasswordHasher.cs        BCrypt wrapper
    DependencyInjection.cs     AddInfrastructure() extension method
  Starter.WebAPI/
    Controllers/
      AuthController.cs        POST /api/auth/register, POST /api/auth/login
    Middleware/
      ExceptionHandlingMiddleware.cs   Global exception -> HTTP status mapping
    Program.cs
    appsettings.json
    .env.example
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (for PostgreSQL)

## Quick Start

### 1. Clone and set up environment variables

```bash
git clone <your-repo-url>
cd C#-Starter/Starter.WebAPI
cp .env.example .env
# Edit .env and fill in your values
```

### 2. Start PostgreSQL with Docker

```bash
# From the repo root
docker compose up -d
```

### 3. Apply EF Core migrations

```bash
cd Starter.WebAPI
dotnet ef database update
```

### 4. Run the API

```bash
dotnet run
```

The API starts on `http://localhost:8080`.
Swagger UI is available at `http://localhost:8080/swagger` in Development mode.

## Environment Variables

Copy `Starter.WebAPI/.env.example` to `Starter.WebAPI/.env` and set:

| Variable             | Description                                               | Example                                         |
|----------------------|-----------------------------------------------------------|-------------------------------------------------|
| `POSTGRES_CONNECTION`| ADO.NET connection string for PostgreSQL                  | `Host=localhost;Port=5432;Database=starter_db;Username=postgres;Password=secret` |
| `DATABASE_URL`       | URI-format alternative (Railway/Render)                   | `postgresql://postgres:secret@localhost:5432/starter_db` |
| `JWT_SECRET`         | Secret key for HS256 signing (min 32 chars recommended)   | `a_long_random_secret_string`                   |
| `ADMIN_USERNAME`     | Username for the seeded admin account (default: `admin`)  | `admin`                                         |
| `ADMIN_PASSWORD`     | Password for the seeded admin account                     | `Admin@123456`                                  |
| `PORT`               | HTTP port the API listens on (default: `8080`)            | `8080`                                          |
| `FRONTEND_URL`       | Allowed CORS origin (default: `http://localhost:4200`)    | `http://localhost:3000`                         |
| `POSTGRES_USER`      | PostgreSQL username (used by docker-compose)              | `postgres`                                      |
| `POSTGRES_PASSWORD`  | PostgreSQL password (used by docker-compose)              | `secret`                                        |
| `POSTGRES_DB`        | PostgreSQL database name (used by docker-compose)         | `starter_db`                                    |
| `PGADMIN_DEFAULT_EMAIL`    | pgAdmin login email                               | `admin@example.com`                             |
| `PGADMIN_DEFAULT_PASSWORD` | pgAdmin login password                            | `pgadmin`                                       |
| `PGADMIN_PORT`       | Host port for pgAdmin UI (default: `5050`)                | `5050`                                          |

## API Endpoints

| Method | Path                   | Auth     | Description                   |
|--------|------------------------|----------|-------------------------------|
| POST   | `/api/auth/register`   | Public   | Register a new user           |
| POST   | `/api/auth/login`      | Public   | Login and receive a JWT token |

### Register

```http
POST /api/auth/register
Content-Type: application/json

{
  "username": "alice",
  "password": "secret123"
}
```

Response `200 OK`:
```json
{ "token": "<jwt>" }
```

### Login

```http
POST /api/auth/login
Content-Type: application/json

{
  "username": "alice",
  "password": "secret123"
}
```

Response `200 OK`:
```json
{ "token": "<jwt>" }
```

### Using the token

Pass the token as a Bearer header on protected endpoints:

```
Authorization: Bearer <jwt>
```

## Error Handling

`ExceptionHandlingMiddleware` converts exceptions to HTTP responses:

| Exception type            | HTTP status |
|---------------------------|-------------|
| `ValidationException`     | 400         |
| `ArgumentException`       | 400         |
| `KeyNotFoundException`    | 404         |
| `InvalidOperationException` | 400       |
| `UnauthorizedAccessException` | 401     |
| Anything else             | 500         |

All error responses follow this shape:
```json
{ "error": "...", "statusCode": 400 }
```

## Adding a New Feature

Follow these steps to stay within Clean Architecture boundaries:

1. **Domain** — add an entity in `Starter.Domain/Entities/`, an interface in `Starter.Domain/Interfaces/`.
2. **Application** — add a service interface in `Starter.Application/Interfaces/`, implement it in `Starter.Application/Services/`, add DTOs and validators.
3. **Infrastructure** — implement the repository in `Starter.Infrastructure/Repositories/`, register it in `AddInfrastructure()`.
4. **WebAPI** — add a controller in `Starter.WebAPI/Controllers/`, register the service in `AddApplication()`.
5. **Migrate** — run `dotnet ef migrations add <Name>` then `dotnet ef database update`.

## EF Core Migrations

```bash
# From Starter.WebAPI/
dotnet ef migrations add InitialCreate
dotnet ef database update

# Rollback last migration
dotnet ef migrations remove
```

## Key Packages

| Package                                          | Version  | Purpose                         |
|--------------------------------------------------|----------|---------------------------------|
| `BCrypt.Net-Next`                                | 4.2.0    | Password hashing                |
| `DotNetEnv`                                      | 3.2.0    | Load `.env` files               |
| `FluentValidation.DependencyInjectionExtensions` | 12.1.1   | Input validation                |
| `Microsoft.AspNetCore.Authentication.JwtBearer`  | 10.0.8   | JWT Bearer authentication       |
| `Microsoft.EntityFrameworkCore`                  | 10.0.8   | ORM                             |
| `Npgsql.EntityFrameworkCore.PostgreSQL`          | 10.0.1   | PostgreSQL EF Core provider     |
| `Swashbuckle.AspNetCore`                         | 10.1.7   | Swagger / OpenAPI UI            |
