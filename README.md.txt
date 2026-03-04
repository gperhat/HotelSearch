


# Hotel Search API  
Production‑grade .NET 8 Web API built with Clean Architecture, CQRS, MediatR, FluentValidation, Serilog, and advanced observability features.

This project implements a hotel search service with distance calculation, paging metadata, validation, logging, and full separation of concerns across Domain, Application, Infrastructure, and API layers.

---

## 🚀 Features

### **Architecture**
- Clean Architecture (Domain → Application → Infrastructure → API)
- CQRS with MediatR (commands + queries)
- Fully testable business logic
- Repository abstraction for persistence

### **API Capabilities**
- CRUD operations for hotels
- Hotel search by geolocation
- Distance calculation (Haversine formula)
- Paging with metadata:
  - `totalCount`
  - `totalPages`
  - `page`
  - `pageSize`
- DTO‑based responses (no domain leakage)

### **Validation & Error Handling**
- FluentValidation for all request models
- Global exception handling middleware
- Consistent error response format
- Automatic 400 responses for invalid input

### **Logging & Observability**
- Serilog with:
  - Console sink
  - File sink (rolling logs)
  - Seq sink (optional)
  - Elasticsearch sink (optional)
- Request logging middleware
- Response logging middleware
- Correlation ID middleware (`X-Correlation-ID`)
- Sensitive data masking:
  - Password
  - Token
  - Email
  - Phone
  - Credit card numbers (regex)
  - IBAN
  - OIB

### **Security**
- Sensitive data never appears in logs
- Masking applied to both request and response bodies
- Safe fallback for malformed JSON

---

## 🧱 Project Structure

```
src/
 ├── HotelSearch.Api               # API layer (controllers, middleware, DTOs)
 ├── HotelSearch.Application       # CQRS, MediatR handlers, validation
 ├── HotelSearch.Domain            # Entities, value objects, domain services
 └── HotelSearch.Infrastructure    # Repository implementations, DI
tests/
 └── HotelSearch.Tests             # Unit tests for CQRS handlers
```

---

## 📡 API Endpoints

### **Hotels**
| Method | Endpoint              | Description |
|--------|------------------------|-------------|
| GET    | `/api/hotels`         | Get all hotels |
| GET    | `/api/hotels/{id}`    | Get hotel by ID |
| POST   | `/api/hotels`         | Create hotel |
| PUT    | `/api/hotels/{id}`    | Update hotel |
| DELETE | `/api/hotels/{id}`    | Delete hotel |

### **Search**
| Method | Endpoint           | Description |
|--------|---------------------|-------------|
| GET    | `/api/search`       | Search hotels by location with paging |

Example request:

```
GET /api/search?latitude=45.1&longitude=15.2&page=1&pageSize=10
```

---

## 🧮 Paging Metadata Example

```json
{
  "items": [
    {
      "id": "…",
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
```

---

## 🛡 Sensitive Data Masking

The logging pipeline automatically masks:

- `"password": "***MASKED***"`
- `"token": "***MASKED***"`
- `"email": "***MASKED***"`
- `"phone": "***MASKED***"`
- Credit card numbers → `************1234`
- IBAN → `*******************0160`
- OIB → `*******8901`

This applies to:
- Request body
- Response body
- Nested JSON objects
- Arrays
- Mixed text content

---

## 🧪 Unit Tests

The project includes unit tests for:

- CreateHotelCommandHandler  
- UpdateHotelCommandHandler  
- SearchHotelsQueryHandler  
- Distance calculation  
- Validation rules  

Run tests:

```bash
dotnet test
```

---

## 🛠 Running the Project

### Restore dependencies

```bash
dotnet restore
```

### Run the API

```bash
dotnet run --project src/HotelSearch.Api
```

API will be available at:

```
https://localhost:5001
http://localhost:5000
```

Swagger UI:

```
/swagger
```

---

## 📊 Optional: Enable Seq Logging

Install Seq:  
https://datalust.co/seq

Then run:

```bash
docker run -d --name seq -p 5341:80 datalust/seq
```

Logs will appear at:

```
http://localhost:5341
```

---

## 🤖 AI Usage

This project was developed with the assistance of Microsoft Copilot for:

- Architecture planning  
- Code generation  
- Refactoring  
- Documentation  
- Validation and logging improvements  

All code was reviewed and validated manually.

---

## 📜 License

MIT License.

---

## 👤 Author

**Goran Perhat**  
Senior Full‑Stack Software Engineer  
C#, ASP.NET Core, Clean Architecture, CQRS, MediatR, Vue.js, TypeScript  
```

