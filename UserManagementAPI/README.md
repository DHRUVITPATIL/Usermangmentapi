# 🧑‍💻 User Management API

A **.NET 8 Web API** built with ASP.NET Core that provides full CRUD operations for managing users.

---

## ✅ Features

| Requirement | Implementation |
|---|---|
| CRUD endpoints | `GET`, `POST`, `PUT`, `DELETE` on `/api/users` |
| Input validation | Data Annotations on models + duplicate email check |
| Logging middleware | `RequestLoggingMiddleware` — logs method, path, status, elapsed time |
| Authentication middleware | `ApiKeyAuthMiddleware` — validates `X-Api-Key` header |
| Swagger UI | Available at `/swagger` |
| In-memory DB | Entity Framework Core (swap to SQL Server for production) |

---

## 🚀 Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)

### Run the project

```bash
git clone <your-repo-url>
cd UserManagementAPI
dotnet restore
dotnet run
```

The API will start at `https://localhost:5001` (or `http://localhost:5000`).  
Open Swagger UI at: **http://localhost:5000/swagger**

---

## 🔐 Authentication

All endpoints require the API key header:

```
X-Api-Key: supersecretkey123
```

> Change this value in `appsettings.json` → `ApiSettings:ApiKey`.

---

## 📋 API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/users` | Get all users |
| `GET` | `/api/users/{id}` | Get user by ID |
| `POST` | `/api/users` | Create a new user |
| `PUT` | `/api/users/{id}` | Update an existing user |
| `DELETE` | `/api/users/{id}` | Delete a user |

---

## 📦 Example Requests

### Create a User (POST)

```json
POST /api/users
X-Api-Key: supersecretkey123

{
  "firstName": "Jane",
  "lastName": "Smith",
  "email": "jane@example.com",
  "password": "Jane@1234",
  "role": "User"
}
```

### Update a User (PUT)

```json
PUT /api/users/1
X-Api-Key: supersecretkey123

{
  "firstName": "Jane Updated",
  "role": "Moderator"
}
```

---

## 🛡️ Validation Rules

- `FirstName` / `LastName`: required, 2–50 characters
- `Email`: required, valid email format, must be unique
- `Password`: required, 8+ characters, must include uppercase, lowercase, and a digit
- `Role`: must be one of `Admin`, `User`, `Moderator`

---

## 🏗️ Project Structure

```
UserManagementAPI/
├── Controllers/
│   └── UsersController.cs       # CRUD endpoints
├── Data/
│   └── AppDbContext.cs          # EF Core DB context + seed data
├── Middleware/
│   ├── RequestLoggingMiddleware.cs   # Logs all HTTP requests
│   └── ApiKeyAuthMiddleware.cs       # API key authentication
├── Models/
│   └── User.cs                  # User model + DTOs + data annotations
├── Services/
│   ├── IUserService.cs          # Service interface
│   └── UserService.cs           # Business logic
├── Program.cs                   # App entry point + DI setup
├── appsettings.json
└── UserManagementAPI.csproj
```

---

## 🤖 GitHub Copilot Usage

GitHub Copilot was used to assist with:
- Generating boilerplate for middleware `InvokeAsync` methods
- Suggesting EF Core query patterns
- Debugging null-reference warnings in DTO mapping
- Auto-completing Data Annotation attributes

---

## 📝 GitHub Repository Setup

```bash
git init
git add .
git commit -m "Initial commit: User Management API"
git branch -M main
git remote add origin https://github.com/<your-username>/UserManagementAPI.git
git push -u origin main
```
