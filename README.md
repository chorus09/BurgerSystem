# Burger Ordering System REST API

Backend complet ASP.NET Core Web API (.NET 8), organizat în stil Clean Architecture, pregătit pentru PostgreSQL, JWT Auth, Cloudinary, Swagger, FluentValidation, AutoMapper și Serilog.

## Structură

```text
BurgerOrderingSystem.sln
src/
  BurgerOrderingSystem.Api/
  BurgerOrderingSystem.Application/
  BurgerOrderingSystem.Domain/
  BurgerOrderingSystem.Infrastructure/
  BurgerOrderingSystem.Shared/
```

## Ce include

- Clean Architecture + SOLID
- JWT Access + Refresh Tokens
- Role-based authorization: Admin, User, Provider
- BCrypt password hashing
- PostgreSQL + EF Core + Fluent API
- Cloudinary image upload
- Global exception handling middleware
- Swagger cu Bearer auth
- Serilog request/error logging
- FluentValidation pentru DTO-uri
- AutoMapper profiles
- Sample migration inclusă

## Reguli de business implementate

- doar **Admin** poate crea alți admini și vede lista adminilor
- **Provider** poate gestiona doar produsele proprii
- **User** poate crea comenzi
- totalul comenzii se calculează automat
- produsele indisponibile nu pot fi comandate
- `OrderItem` salvează `UnitPrice` și `ProductName` la momentul comenzii
- o comandă conține produse de la un singur provider
- doar providerul aferent comenzii sau adminul poate modifica approval/delivery

## Configurare rapidă

1. Instalează:
   - .NET 8 SDK
   - PostgreSQL
2. Editează `src/BurgerOrderingSystem.Api/appsettings.json`
3. Setează valori reale pentru:
   - `ConnectionStrings:DefaultConnection`
   - `Jwt:SecretKey`
   - `Cloudinary:*`
4. Rulează migrațiile:

```bash
dotnet restore
dotnet ef database update --project src/BurgerOrderingSystem.Infrastructure --startup-project src/BurgerOrderingSystem.Api
```

5. Rulează aplicația:

```bash
dotnet run --project src/BurgerOrderingSystem.Api
```

Swagger:

```text
https://localhost:7058/swagger
```

## Pachete principale

- Microsoft.EntityFrameworkCore
- Npgsql.EntityFrameworkCore.PostgreSQL
- Microsoft.AspNetCore.Authentication.JwtBearer
- AutoMapper
- FluentValidation
- BCrypt.Net-Next
- CloudinaryDotNet
- Serilog.AspNetCore
- Swashbuckle.AspNetCore

## Endpoint-uri

### Auth
- `POST /api/auth/register`
- `POST /api/auth/login`
- `POST /api/auth/refresh`

### Admins
- `POST /api/admins`
- `GET /api/admins`

### Users
- `POST /api/users`
- `GET /api/users`

### Providers
- `POST /api/providers`
- `GET /api/providers`

### Products
- `POST /api/products`
- `GET /api/products`
- `GET /api/products/{id}`
- `PUT /api/products/{id}`
- `DELETE /api/products/{id}`

### Orders
- `POST /api/orders`
- `GET /api/orders`
- `GET /api/orders/{id}`
- `PUT /api/orders/{id}/approval`
- `PUT /api/orders/{id}/delivery`

## Exemple request / response

### Register user

```http
POST /api/auth/register
Content-Type: application/json

{
  "firstName": "Lucia",
  "lastName": "Popa",
  "email": "lucia@example.com",
  "password": "StrongPass1"
}
```

```json
{
  "success": true,
  "message": "User registered successfully.",
  "data": {
    "userId": "9d16fd44-b987-43f3-942b-3a0b7dc48a13",
    "email": "lucia@example.com",
    "role": "User",
    "accessToken": "eyJ...",
    "refreshToken": "Q2Y...",
    "accessTokenExpiresAtUtc": "2026-03-28T12:00:00Z"
  },
  "errors": []
}
```

### Create provider (Admin only)

```http
POST /api/providers
Authorization: Bearer {admin-token}
Content-Type: application/json

{
  "firstName": "Ion",
  "lastName": "Chef",
  "email": "provider@example.com",
  "password": "StrongPass1",
  "companyName": "Burger House"
}
```

### Create product (Provider/Admin)

```http
POST /api/products
Authorization: Bearer {provider-token}
Content-Type: multipart/form-data

name=Double Burger
description=Beef burger with cheddar
price=55.99
isAvailable=true
providerId={providerId}
image=(binary file)
```

### Create order (User only)

```http
POST /api/orders
Authorization: Bearer {user-token}
Content-Type: application/json

{
  "items": [
    {
      "productId": "2bf85c4e-0a12-4055-af13-4330ab0ee7bb",
      "quantity": 2
    }
  ]
}
```

### Error response standard

```json
{
  "success": false,
  "message": "Order creation failed.",
  "errors": [
    "Unavailable products cannot be ordered."
  ]
}
```

## Comenzi EF utile

```bash
dotnet ef migrations add InitialCreate --project src/BurgerOrderingSystem.Infrastructure --startup-project src/BurgerOrderingSystem.Api
dotnet ef database update --project src/BurgerOrderingSystem.Infrastructure --startup-project src/BurgerOrderingSystem.Api
```

## Observații

- `ApplicationDbContextModelSnapshot.cs` este lăsat scurt intenționat pentru livrarea de cod; după rularea `dotnet ef migrations add`, EF va regenera snapshot-ul complet.
- în producție mută secretele în environment variables / secret manager.
- pentru refresh token lookup merită introdus un repository dedicat dacă vrei optimizare suplimentară.
