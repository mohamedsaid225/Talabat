# Talabat - E-Commerce Web API

A RESTful E-Commerce Backend API built using **ASP.NET Core 8** and C#. The project focuses on backend development, database management, caching, and payment integration.

The Angular frontend used with this project was provided as part of the course and was not developed as part of my work.

## Tech Stack

- **Backend:** ASP.NET Core 8 Web API, C#
- **Database:** Microsoft SQL Server
- **ORM:** Entity Framework Core
- **Caching:** Redis
- **Payment Integration:** Stripe
- **API Documentation:** Swagger / OpenAPI
- **Frontend:** Pre-built Angular application provided by the course

## Architecture

The solution follows a layered architecture and is organized into the following projects:

| Project | Responsibility |
|---|---|
| `Talabat.APIs` | API endpoints, controllers, and application configuration |
| `Talabat.Core` | Domain entities, interfaces, and core abstractions |
| `Talabat.Repository` | Data access, Entity Framework Core, and database operations |
| `Talabat.Service` | Application services and business logic |

## Key Features

- Building RESTful APIs using ASP.NET Core 8.
- Entity Framework Core for database access.
- SQL Server database integration.
- Redis integration for caching.
- Stripe payment integration.
- Layered architecture and separation of concerns.
- API documentation using Swagger.

## Getting Started

### Prerequisites

- .NET 8 SDK
- Microsoft SQL Server
- Redis
- Visual Studio 2022 or a compatible IDE

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/mohamedsaid225/Talabat.git
   ```

2. Navigate to the project directory:

   ```bash
   cd Talabat
   ```

3. Restore NuGet packages:

   ```bash
   dotnet restore
   ```

4. Configure your local application settings using User Secrets or environment variables.

   Required settings may include:
   - SQL Server connection string
   - Redis configuration
   - JWT settings
   - Stripe credentials

   **Never commit actual credentials or secret keys to the repository.**

5. Apply Entity Framework Core migrations if required:

   ```bash
   dotnet ef database update
   ```

6. Run the API:

   ```bash
   dotnet run --project Talabat.APIs/Talabat.APIs.csproj
   ```

7. Open Swagger UI using the local URL displayed in the terminal.

## Payment Integration

The project integrates with Stripe using Payment Intents and webhook handling to process payment events.

Use Stripe test credentials when testing locally.

## Repository

[GitHub Repository](https://github.com/mohamedsaid225/Talabat)

---

**Focus:** Backend Development | ASP.NET Core 8 | C#
