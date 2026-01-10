# Internal Tool API

Minimal ASP.NET Core Web API built with .NET 8.

## Tech Stack
- ASP.NET Core (.NET 8)
- Entity Framework Core
- SQLite
- Minimal APIs
- Swagger / OpenAPI

## Features
- Health check endpoint
- CRUD operations for Employee entity
- SQLite database with EF Core
- Swagger UI for API testing

## Endpoints
- GET `/`
- GET `/api/employees`
- POST `/api/employees`
- DELETE `/api/employees/{id}`

## Notes
This project is created for learning and demonstration purposes.  
Business logic and internal company projects are not included due to confidentiality.

---

## How to run
```bash
dotnet restore
dotnet run --urls "http://localhost:5190"
