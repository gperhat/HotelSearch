README.md

# Hotel Search API

Production-ready **.NET 8 Web API** built using **Clean Architecture**, **CQRS**, and modern observability and security practices.

This project implements a hotel search service with geolocation-based ranking, paging, validation, structured logging, and full separation of concerns across Domain, Application, Infrastructure, and API layers.

---

## 🏗 Architecture

The solution follows **Clean Architecture principles**:

Domain → Application → Infrastructure → API

### Key Design Patterns & Principles

- Clean Architecture
- CQRS with MediatR (Commands & Queries)
- SOLID principles
- Repository abstraction (persistence-agnostic design)
- DTO-based API contracts (no domain leakage)
- Fully testable business logic

The system is designed to allow easy introduction of a persistent storage layer (e.g., EF Core) without modifying domain logic.

---

## 🚀 API Capabilities

### Hotel Management
- Create hotel
- Update hotel
- Delete hotel
- Get hotel by ID
- Get all hotels

### Hotel Search
- Search by current geolocation
- Distance calculation (Haversine formula)
- Sorted by:
  1. Price (ascending)
  2. Distance (ascending)
- Paging support with metadata

---

## 📡 API Endpoints

### Hotels

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/hotels` | Get all hotels |
| GET | `/api/hotels/{id}` | Get hotel by ID |
| POST | `/api/hotels` | Create hotel |
| PUT | `/api/hotels/{id}` | Update hotel |
| DELETE | `/api/hotels/{id}` | Delete hotel |

### Search

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/search` | Search hotels by location |

Example:

GET /api/search?latitude=45.1&longitude=15.2&page=1&pageSize=10

---

## 🧮 Paging Response Example

```json
{
  "items": [
    {
      "id": "guid",
      "name": "Hotel A",
      "price": 120,
      "distanceInKm": 1.4
    }
  ],
  "totalCount": 42,
  "totalPages": 5,
  "page": 1,
  "pageSize": 10
}

✅ Validation & Error Handling

FluentValidation for all commands and queries
Global exception handling middleware
Consistent error response structure
Automatic 400 responses for invalid input
Defensive programming throughout the application

📊 Logging & Observability

Powered by Serilog with support for:
Console sink
Rolling file logs
Seq (optional)
Elasticsearch (optional)
Middleware
Request logging
Response logging
Correlation ID (X-Correlation-ID)
Structured JSON logs

🔐 Security & Data Protection

Sensitive data is automatically masked in logs.
Masked fields include:
password
token
email
phone
Credit card numbers (regex-based masking)
IBAN
OIB
Masking applies to:
Request bodies
Response bodies
Nested JSON structures
Arrays
Mixed text content
Malformed JSON safely falls back without breaking logging.


🧪 Unit Testing

The solution includes unit tests for:
CreateHotelCommandHandler
UpdateHotelCommandHandler
SearchHotelsQueryHandler
Distance calculation logic
Validation rules


Run tests:
dotnet test


Project Structure
src/
 ├── HotelSearch.Api
 ├── HotelSearch.Application
 ├── HotelSearch.Domain
 └── HotelSearch.Infrastructure

tests/
 └── HotelSearch.Tests


 Running the Project

 Restore dependencies
 dotnet restore

 Run the API
 dotnet run --project src/HotelSearch.Api


Swagger available at:
https://localhost:7143/swagger


📈 Optional: Enable Seq Logging

Install Seq:

https://datalust.co/seq

Run:

docker run -d --name seq -p 5341:80 datalust/seq


Access logs at:

http://localhost:5341

🤖 AI Usage

AI tools (Microsoft Copilot) were used to assist with:

Architectural planning
Initial scaffolding
Refactoring suggestions
Documentation drafting
Logging and validation improvements
All generated code was manually reviewed, refactored, and validated.

📜 License

MIT License

👤 Author

Goran Perhat
Senior Full-Stack Software Engineer
C#, ASP.NET Core, Clean Architecture, CQRS, MediatR, Vue.js, TypeScript


