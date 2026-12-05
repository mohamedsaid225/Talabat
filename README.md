# Talabat - E-Commerce Web API

A RESTful E-Commerce Web API built using **ASP.NET Core 8**, following a layered architecture. The project provides backend services for an online shopping application, with integrations for Angular, SQL Server, Redis, and Stripe.

## Tech Stack

- **Backend:** ASP.NET Core 8 Web API, C#
- **Frontend:** Angular
- **Database:** Microsoft SQL Server
- **ORM:** Entity Framework Core
- **Caching:** Redis
- **Payment Integration:** Stripe
- **API Documentation:** Swagger / OpenAPI
- **Architecture:** Layered Architecture

## Architecture

The solution is organized into the following projects:

| Project | Responsibility |
|---|---|
| `Talabat.APIs` | API endpoints, controllers, and application configuration |
| `Talabat.Core` | Domain entities, interfaces, and core business abstractions |
| `Talabat.Repository` | Data access, Entity Framework Core, and database operations |
| `Talabat.Service` | Application services and business logic |

## Key Features

- RESTful API development using ASP.NET Core 8.
- Entity Framework Core for database access.
- SQL Server database integration.
- Redis integration for caching.
- Stripe payment integration.
- Separation of concerns through a layered architecture.
- API documentation using Swagger.

## Getting Started

### Prerequisites

Make sure you have the following installed:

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

4. Configure your application settings.

   Add your local database connection string, Redis configuration, JWT settings, and Stripe credentials using User Secrets or environment variables.

   **Do not commit actual credentials or secret keys to the repository.**

5. Apply Entity Framework Core migrations if required:

   ```bash
   dotnet ef database update
   ```

6. Run the API:

   ```bash
   dotnet run --project Talabat.APIs/Talabat.APIs.csproj
   ```

7. Open the Swagger UI using the local URL displayed in the terminal.

## Payment Integration

The project integrates with Stripe to support payment processing through Payment Intents and webhook handling.

Use Stripe test credentials when testing payment functionality locally.

## Repository

[GitHub Repository](https://github.com/mohamedsaid225/Talabat)

---

**Developed as a backend project using ASP.NET Core 8.**
