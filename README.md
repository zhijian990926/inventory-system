# 📦 Inventory System

A RESTful inventory management API built with **.NET 8** and **PostgreSQL**, featuring full CRUD for products and categories, pagination, search, and low-stock alerts.

---

## ✨ Features

| Feature | Description |
|---|---|
| **Products CRUD** | Create, read, update, delete products with pagination & search |
| **Categories CRUD** | Manage product categories |
| **Low-Stock Alerts** | `GET /api/products/low-stock` returns all products below their threshold |
| **Swagger UI** | Interactive API docs at `/` (development) |
| **EF Core Migrations** | Code-first DB schema with auto-migrate on startup |

---

## 🛠️ Tech Stack

- **ASP.NET Core 8** Web API
- **Entity Framework Core 8** with `Npgsql` (PostgreSQL provider)
- **Swashbuckle** (Swagger/OpenAPI)
- **PostgreSQL** 14+

---

## 🚀 Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [PostgreSQL 14+](https://www.postgresql.org/download/)

### 1. Clone the repo

```bash
git clone https://github.com/zhijian990926/inventory-system.git
cd inventory-system
```

### 2. Configure the database

Edit `appsettings.json` (or set an environment variable) with your PostgreSQL connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=inventory_db;Username=postgres;Password=YOUR_PASSWORD"
  }
}
```

Or use environment variables (preferred for production):

```bash
export ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=inventory_db;Username=postgres;Password=YOUR_PASSWORD"
```

### 3. Create the database

The app will auto-migrate on first startup in Development mode. To run migrations manually:

```bash
dotnet ef database update
```

### 4. Run the API

```bash
dotnet run
```

Navigate to **http://localhost:5000** to open Swagger UI.

---

## 📡 API Endpoints

### Categories

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/categories` | List all categories |
| `GET` | `/api/categories/{id}` | Get a category by ID |
| `POST` | `/api/categories` | Create a new category |
| `PUT` | `/api/categories/{id}` | Update a category |
| `DELETE` | `/api/categories/{id}` | Delete a category |

### Products

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/products` | List products (paginated, searchable) |
| `GET` | `/api/products/{id}` | Get a product by ID |
| `GET` | `/api/products/low-stock` | Get all products below stock threshold |
| `POST` | `/api/products` | Create a new product |
| `PUT` | `/api/products/{id}` | Update a product |
| `DELETE` | `/api/products/{id}` | Delete a product |

### Query Parameters for `GET /api/products`

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `page` | int | 1 | Page number |
| `pageSize` | int | 20 | Items per page (max 100) |
| `search` | string | — | Search by name, SKU, or description |
| `categoryId` | int | — | Filter by category |

---

## 📁 Project Structure

```
inventory-system/
├── Controllers/
│   ├── CategoriesController.cs
│   └── ProductsController.cs
├── Data/
│   └── AppDbContext.cs
├── DTOs/
│   ├── CategoryDtos.cs
│   └── ProductDtos.cs
├── Models/
│   ├── Category.cs
│   └── Product.cs
├── Services/
│   ├── ICategoryService.cs
│   ├── CategoryService.cs
│   ├── IProductService.cs
│   └── ProductService.cs
├── appsettings.json
├── appsettings.Development.json
├── Program.cs
└── inventory-system.csproj
```

---

## 🗄️ Database Schema

```
categories
├── id (PK)
├── name (unique)
├── description
├── created_at
└── updated_at

products
├── id (PK)
├── name
├── description
├── sku (unique)
├── price
├── quantity
├── low_stock_threshold  ← alert fires when quantity ≤ this value
├── is_active
├── category_id (FK → categories)
├── created_at
└── updated_at
```

---

## 🧪 Example: Create a Product

```bash
curl -X POST http://localhost:5000/api/products \
  -H "Content-Type: application/json" \
  -d '{
    "name": "USB-C Cable",
    "sku": "USBC-001",
    "price": 12.99,
    "quantity": 5,
    "lowStockThreshold": 10,
    "isActive": true,
    "categoryId": 1
  }'
```

---

## 📜 License

MIT
