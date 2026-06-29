# ECommerceAPI

A RESTful e-commerce backend built with ASP.NET Core, Entity Framework Core, and SQL Server. Provides authentication, product catalog management, shopping cart, and order processing with role-based access control.

## Features

- **Authentication & Authorization** — JWT-based auth with role-based access control (Customer / Admin)
- **Product catalog** — full CRUD, search, filtering by category and price range, sorting, pagination
- **Categories** — CRUD with soft delete
- **Shopping cart** — add, update, remove items, with live stock validation
- **Orders** — checkout from cart with price snapshotting, stock management, and status tracking
- **Order lifecycle** — enforced status transitions (`Pending → Processing → Shipped → Delivered`, or `Cancelled`) with automatic stock restoration on cancellation
- **User profile** — view and update profile, change password securely
- **Global exception handling** — consistent JSON error responses across the API
- **Automatic validation** — clean `400` responses for invalid request bodies

## Tech stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core (.NET) |
| ORM | Entity Framework Core |
| Database | SQL Server |
| Auth | JWT Bearer tokens |
| Password hashing | BCrypt.Net |
| API docs | Swagger / OpenAPI |

## Project structure

```
ECommerceAPI/
├── Controllers/         # API endpoints (Auth, Product, Category, Cart, Order, User)
├── Services/             # Business logic
├── Interfaces/           # Service contracts
├── DTOs/                 # Request/response data shapes
├── Models/               # EF Core entities
├── Data/                 # AppDbContext
├── Exceptions/           # Custom exception types (NotFound, Conflict, Unauthorized, BadRequest)
├── Middleware/           # Global exception handling middleware
├── Extensions/           # Service registration extension methods
└── Program.cs
```

## Getting started

### Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (8.0 or later)
- SQL Server (LocalDB, Express, or full instance)
- A REST client (Swagger UI is built in, or use Postman)

### Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/<your-username>/ECommerceAPI.git
   cd ECommerceAPI
   ```

2. **Configure the connection string**

   Add your SQL Server connection string in `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=YOUR_SERVER;Database=ECommerceDB;Trusted_Connection=True;TrustServerCertificate=True"
   }
   ```

3. **Configure JWT settings**

   ```json
   "Jwt": {
     "Secret": "your-super-secret-key-min-32-characters!!",
     "Issuer": "ECommerceApp",
     "Audience": "ECommerceUsers"
   }
   ```

4. **Apply migrations**
   ```bash
   dotnet ef database update
   ```

5. **Run the API**
   ```bash
   dotnet run
   ```

6. **Open Swagger UI**

   Navigate to `https://localhost:{port}/swagger` to explore and test the API.

### Promoting a user to Admin

New accounts default to the `Customer` role. To create an admin, register normally, then update the role directly in the database:

```sql
UPDATE Users SET Role = 'Admin' WHERE Email = 'youradmin@example.com'
```

Log in again afterward — tokens issued before the role change won't carry the updated claim.

## API overview

| Resource | Endpoints | Access |
|---|---|---|
| Auth | `POST /api/auth/register`, `POST /api/auth/login` | Public |
| Products | `GET /api/product`, `GET /api/product/search`, `GET /api/product/{id}` | Public |
| Products (write) | `POST/PUT/DELETE /api/product` | Admin |
| Categories | `GET /api/category`, `GET /api/category/{id}` | Public |
| Categories (write) | `POST/PUT/DELETE /api/category` | Admin |
| User | `GET/PUT /api/user/me`, `PUT /api/user/me/password` | Authenticated |
| Cart | `GET/POST/PUT/DELETE /api/cart` | Authenticated |
| Orders | `POST /api/order`, `GET /api/order`, `GET /api/order/{id}` | Authenticated |
| Orders (status) | `PUT /api/order/{id}/status` | Admin |

Full request/response schemas are available in Swagger once the project is running.

## Authentication

After logging in, include the returned JWT in the `Authorization` header of subsequent requests:

```
Authorization: Bearer <your-token-here>
```

In Swagger UI, click the **Authorize** button and paste the token — Swagger will attach `Bearer` automatically.

## Error response format

All errors follow a consistent shape:

```json
{
  "message": "Product not found",
  "statusCode": 404
}
```

| Status | Meaning |
|---|---|
| 400 | Bad request — invalid input or business rule violation |
| 401 | Unauthorized — missing or invalid token |
| 403 | Forbidden — authenticated, but lacks the required role |
| 404 | Not found |
| 409 | Conflict — e.g. duplicate email or category name |
| 500 | Unexpected server error |

## License

This project is for educational purposes.
