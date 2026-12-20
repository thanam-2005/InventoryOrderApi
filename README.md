# Inventory & Order Management API

[![GitHub Repo](https://img.shields.io/badge/GitHub-InventoryOrderApi-black?logo=github)](https://github.com/thanam-2005/InventoryOrderApi)

**Repository:** [github.com/thanam-2005/InventoryOrderApi](https://github.com/thanam-2005/InventoryOrderApi)

A RESTful backend API for managing products, inventory, stock levels, and orders. Built using **ASP.NET Core 8, C#, Entity Framework Core, and SQLite**.

The system supports role-based access for Admin and Staff users, secure authentication, automatic stock deduction, and transactional order processing to maintain data consistency.

## Features

- **JWT Authentication:** Secure login using JWT Bearer tokens.
- **Role-Based Authorization:** Separate permissions for Admin and Staff.
- **Product Management:** Admin can create, update, and delete products.
- **Product Listing:** Staff and Admin can view products with pagination and search.
- **Order Management:** Staff and Admin can place and view orders.
- **Transactional Order Processing:** All order items are validated before processing. If any item has insufficient stock, the entire order is rolled back.
- **Automatic Stock Deduction:** Stock quantity is updated automatically after successful orders.
- **Price Snapshot:** Order items retain their original purchase price even if product prices change later.
- **Low-Stock Alerts:** Identify products that have reached their low-stock threshold.
- **Swagger Documentation:** Interactive API documentation for testing endpoints.

## Tech Stack

| Category | Technology |
|---|---|
| Framework | ASP.NET Core 8 |
| Programming Language | C# |
| ORM | Entity Framework Core |
| Database | SQLite |
| Authentication | JWT Bearer |
| Password Hashing | BCrypt |
| API Documentation | Swagger / Swashbuckle |
| Development Tool | Visual Studio / VS Code |

## Project Structure

```text
InventoryOrderApi/
│
├── Controllers/
│   ├── AuthController.cs
│   ├── ProductsController.cs
│   └── OrdersController.cs
│
├── Data/
│   └── AppDbContext.cs
│
├── Models/
│   └── Entities.cs
│
├── Services/
│   └── TokenService.cs
│
├── Program.cs
├── appsettings.json
└── InventoryOrderApi.csproj
```

## Prerequisites

Before running the project, install:

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022 or Visual Studio Code
- Git

## Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/thanam-2005/InventoryOrderApi.git
```

### 2. Navigate to the Project Folder

```bash
cd InventoryOrderApi
```

### 3. Restore Dependencies

```bash
dotnet restore
```

### 4. Run the Application

```bash
dotnet run
```

### 5. Open Swagger UI

Open the following URL in your browser (check the application console for the actual port):

```text
http://localhost:5067/swagger
```

The SQLite database (`inventory.db`) is created automatically on first run if database initialization is configured in the application.

## Default Users

| Username | Password | Role |
|---|---|---|
| admin | Admin@123 | Admin |
| staff | Staff@123 | Staff |

> **Note:** These are demo credentials only. Change them before any real deployment.

## User Roles

| Role | Permissions |
|---|---|
| Admin | Manage products, view products, place orders, view orders |
| Staff | View products, place orders, view orders |

## API Endpoints

### Authentication

| Method | Endpoint | Description | Access |
|---|---|---|---|
| POST | `/api/auth/login` | Login and generate JWT token | Public |
| GET | `/api/auth/me` | Get current user information | Authenticated |

### Products

| Method | Endpoint | Description | Access |
|---|---|---|---|
| GET | `/api/products` | Get products with pagination and search | Admin / Staff |
| GET | `/api/products/{id}` | Get product by ID | Admin / Staff |
| GET | `/api/products/low-stock` | Get low-stock products | Admin / Staff |
| POST | `/api/products` | Create a product | Admin |
| PUT | `/api/products/{id}` | Update a product | Admin |
| DELETE | `/api/products/{id}` | Delete a product | Admin |

### Orders

| Method | Endpoint | Description | Access |
|---|---|---|---|
| POST | `/api/orders` | Place a new order | Admin / Staff |
| GET | `/api/orders` | Get orders with pagination | Admin / Staff |
| GET | `/api/orders/{id}` | Get order details | Admin / Staff |

## Testing with Swagger

1. Run the application.
2. Open Swagger UI.
3. Execute `POST /api/auth/login`.
4. Enter valid Admin or Staff credentials.
5. Copy the generated JWT token.
6. Click the **Authorize** button.
7. Paste the token and authorize.
8. Test the available API endpoints.

## Example API Requests

### Create a Product

**POST** `/api/products`

```json
{
  "name": "Wireless Mouse",
  "sku": "MOU-002",
  "price": 599,
  "stockQuantity": 8,
  "lowStockThreshold": 10
}
```

### Place an Order

**POST** `/api/orders`

```json
{
  "items": [
    {
      "productId": 1,
      "quantity": 2
    },
    {
      "productId": 2,
      "quantity": 5
    }
  ]
}
```

### Stock Validation

If a product does not have sufficient stock, the API rejects the entire order.

Example response:

```json
{
  "message": "Order failed",
  "errors": [
    "Not enough stock for 'Wireless Mouse': need 999, have 6"
  ]
}
```

No stock should be deducted when the transaction fails.

## Database

The project uses SQLite with Entity Framework Core to manage product and order information.

Key database concepts implemented:

- Relational data modelling.
- One-to-many relationships.
- Unique product SKU constraints.
- Entity Framework Core queries.
- Database transactions.
- Stock consistency.

## Security

- JWT-based authentication.
- Role-based authorization.
- BCrypt password hashing.
- Protected API endpoints.
- Secure JWT signing key configuration.

**Important:** Demo credentials and development JWT keys must never be used in production. Store production secrets securely using environment variables or a secret manager.

## What I Learned

Through this project, I gained practical experience in:

- Building RESTful APIs using ASP.NET Core 8.
- Implementing authentication and authorization.
- Working with Entity Framework Core and SQLite.
- Designing relational database models.
- Implementing transactional order processing.
- Handling stock validation and automatic inventory updates.
- Creating searchable and paginated API endpoints.
- Testing APIs using Swagger UI.

## Future Improvements

- Add automated unit and integration tests.
- Implement refresh token functionality.
- Add order cancellation and stock restoration.
- Introduce Docker support.
- Add centralized exception handling and logging.
- Implement concurrent stock update protection.

## Author

**G. Thanalakshmi**

- GitHub: [thanam-2005](https://github.com/thanam-2005)
- LinkedIn: [thanalakshmi-g](https://linkedin.com/in/thanalakshmi-g-aa1055291)

---

⭐ If you find this project useful, consider giving it a star!
