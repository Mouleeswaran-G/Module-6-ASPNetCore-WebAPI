# Module 6 – ASP.NET Core and REST API Development
## Simple Student Directory API

### Requirements
- .NET 10 SDK
- Any API client (Swagger UI, Postman, or curl)

### Run
```bash
dotnet run --project StudentDirectoryApi
```

Use the HTTP/HTTPS URL printed by the application, followed by `/api/students`.

### Endpoints

| Method | Route | Result |
|---|---|---|
| GET | `/api/students` | Returns all students |
| GET | `/api/students/{id}` | Returns one student or 404 |
| POST | `/api/students` | Adds a student; returns 201 |
| DELETE | `/api/students/{id}` | Deletes a student or returns 404 |

### Sample POST body
```json
{
  "id": 4,
  "name": "Kavin",
  "department": "Computer Science"
}
```

### Note
The assignment specifically requests a static in-memory list inside the controller. Data remains available only while the application process is running and resets when the application restarts.
