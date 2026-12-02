# WMS - Warehouse Management System API

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)

A REST API for running a warehouse: receiving goods from suppliers, placing them in storage locations, handling customer orders, and assigning picking or put-away tasks to warehouse staff. It also provides reports for managers and analysts.

To create this project I used Clean Architecture and CQRS. Writes go through EF Core and reads go through Dapper. Access is controlled by JWT and roles, and the API handles concurrent updates with optimistic concurrency.

## Features
- register a goods receipt (GRN) from JSON or import it from a CSV / XML file
- put received goods into locations that still have free space; whatever doesn't fit becomes a task for a warehouse worker
- create orders and take the products from stock (everything in one transaction, so if one product is missing the whole order fails)
- ship, cancel and return orders
- create warehouse tasks automatically and give each one to the worker with the fewest open tasks
- CRUD with paging for products, locations and stocks
- reports: most profitable products, stock details, low stock, worker performance
- JWT login with roles: Manager, Warehouseman, Analyst, User

<img width="1916" height="1063" alt="obraz" src="https://github.com/user-attachments/assets/358c71ec-0bed-4d2e-86df-d7db23dd6cfa" />


## Tech Stack

| Area | Technologies |
|---|---|
| Framework | .NET 10, ASP.NET Core Web API |
| Database |  SQL Server, EF Core, Dapper |
| Validation |  FluentValidation |
| Auth |  ASP.NET Core Identity + JWT |
| Logging | Serilog |
| File Import | CsvHelper, `System.Xml.Linq` |
| API docs | OpenApi + scalar |
| Mediator | Mediator by martinothamar |
| Mapping | Mapster |
| Tests | xUnit + Moq + Shouldly |

## Architecture

| Project | Responsibility |
|---|---|
| WMS.Core | entities, enums, Result / Error |
| WMS.Application | commands, queries, handlers, validators, pipeline behaviors |
| WMS.Infrastructure | DbContext, migrations, repositories, Identity / JWT, CSV and XML import |
| WMS.Api | controllers, exception handler, OpenAPI |
| WMS.Tests |unit and integration tests |

It's split the Clean Architecture way, so Core doesn't depend on anything. Each feature has its own folder with commands and queries. Commands go through EF Core and a Unit of Work. Queries use Dapper with plain SQL, because for reads it's simpler and faster.

Every request goes through three Mediator behaviors: logging, validation (FluentValidation) and a retry for concurrency conflicts. Handlers don't throw for business errors. They return Result / Result<T>, and the controller turns that into the right HTTP status.

## Concurency

Stocks, products and locations have a rowversion column. GET returns it as an ETag, and PUT expects it back in the If-Match header. If someone else changed the record in the meantime, you get 409 Conflict. For operations that don't come with a version (for example two orders taking the same stock at the same time), the request is retried up to 3 times.

<img width="1919" height="1056" alt="obraz" src="https://github.com/user-attachments/assets/2ee64851-e9af-40a5-b5ad-62052f702fce" />

## Paterns Used

- CQRS: commands write through EF Core and a Unit of Work, queries read with Dapper and plain SQL.
- Pipeline behaviors: every request goes through logging, validation (FluentValidation) and a retry (up to 3 times) on concurrency conflicts.
- Result pattern: handlers return `Result` / `Result<T>` instead of throwing exceptions for business errors.
- Adapter + factory: for CSV / XML import. Adding a new file format only needs a new adapter.

## Full API Documentation

The full API documentation, with all endpoints, request models and the option to test them, is available after you start the app
```bash
https://localhost:7152/scalar/v1
```

## Getting Started

### 1. Clone the repository
```bash
git clone https://github.com/K-SCode/WMS.git
```

### 2. Configure the JWT Key
```bash
dotnet user-secrets set "JwtSettings:Key" "your-very-long-secret-key-at-least-32-chars" --project WMS.Api
```

### 3. Run the API
```bash
dotnet run --project WMS.Api --launch-profile https
```
Migrations run on startup, so you don't need to create the database by hand. In Development the app also creates three test users (`Manager@wms.test`, `Warehouseman@wms.test`, `Analyst@wms.test`), all with the password `Qazwsxedc1!`

## Tests

```bash
dotnet test
```
The project has 51 tests in total. Unit tests cover the main business flows: goods receipt, CSV/XML import, creating and cancelling orders, stock changes, validation and the auth services. Integration tests check concurrency conflicts against a real SQL Server database, so they need SQL Server running (LocalDB by default). They use a separate database called `WMS_IntegrationTests`.
