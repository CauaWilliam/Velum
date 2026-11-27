# Velum

[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

Velum is a **family‑care management SaaS** built with **C#** and **.NET 8** following **Clean Architecture** principles. It provides a RESTful API that lets families coordinate caregivers, medication schedules, appointments and other day‑to‑day tasks.

---

## Table of Contents

- [:page_facing_up: Overview](#overview)
- [:building_construction: Architecture](#architecture)
- [:gear: Getting Started](#getting-started)
- [:test_tube: Testing](#testing)
- [:busts_in_silhouette: Contributing](#contributing)
- [:page_with_curl: License](#license)

---

## Overview

Velum enables a primary account holder to:

- **Assign caregivers** to patients (one‑to‑many relationship).
- **Track medications** and special care instructions.
- **Schedule appointments** such as school, medical visits or social activities.
- **Collaborate** with multiple caregivers in real‑time.

The backend is a **REST API** built with **ASP.NET Core**, **Entity Framework Core**, **JWT authentication** and **Argon2** password hashing.

---

## Architecture

The solution is split into four projects that map clean‑architecture layers:

| Project | Responsibility |
|---|---|
| **Velum.API** | **Presentation** – HTTP controllers, middleware, request/response models. |
| **Velum.Application** | **Use‑case / Service** – orchestrates business logic, DTOs, and application‑level interfaces. |
| **Velum.Domain** | **Domain** – entities, value objects, and core business rules. |
| **Velum.Infra** | **Infrastructure** – EF Core DbContext, repository implementations, external services. |

Each layer depends only on the layers **inward** (Domain → Application → API).  This separation makes the codebase testable, maintainable and framework‑agnostic.

---

## Getting Started

### Prerequisites

- **.NET SDK 8.0** (or later) – <https://dotnet.microsoft.com/download>
- **PostgreSQL** – relational DB used by the app.
- **Docker** (optional) – for containerised development.
- **Git** – to clone the repository.

### Installation

```bash
# Clone the repository
git clone <REPO_URL>
cd Velum

# Restore NuGet packages
dotnet restore
```

### Configuration

1. Copy the example environment file:

   ```bash
   cp .env.example .env
   ```

2. Fill in the required values (database credentials, JWT secret, etc.).

3. Set the user‑secrets for the API project (run from the repository root):

   ```bash
   cd Velum.API
   dotnet user-secrets init
   dotnet user-secrets set "JwtSettings:Key" "YOUR_VERY_SECRET_KEY"
   dotnet user-secrets set "JwtSettings:Issuer" "Velum"
   dotnet user-secrets set "JwtSettings:Audience" "Velum"
   dotnet user-secrets set "JwtSettings:AccessTokenExpirationInMinutes" "15"
   dotnet user-secrets set "JwtSettings:RefreshTokenExpirationInDays" "10"
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=HOST;Port=5432;Database=DB_NAME;Username=DB_USER;Password=DB_PASSWORD"
   ```

### Database Migrations

```bash
# Apply migrations (run from repository root)
 dotnet ef database update --project Velum.Infra --startup-project Velum.API
```

### Run the Application

```bash
# From the root folder
 dotnet run --project Velum.API
```

The API will be available at `http://localhost:5128`.

---

## Testing

The solution contains a test project **Velum.Tests** that uses **xUnit** and **Moq**.

```bash
# Run all unit tests
 dotnet test
```

The test suite covers:
- Successful use‑case execution
- Validation of invalid inputs and business‑rule violations
- Repository failure scenarios
- Interaction verification using Moq

---

## Contributing

1. Fork the repository.
2. Create a feature branch (`git checkout -b feat/awesome-feature`).
3. Write code **and** accompanying unit tests.
4. Ensure `dotnet test` passes.
5. Open a Pull Request with a clear description of the change.

Please follow the existing coding conventions and keep the Clean Architecture boundaries intact.

---

## License

This project is licensed under the **MIT License** – see the [LICENSE](LICENSE) file for details.

---

*Happy coding!*