# 🍕 Alex Home Food API

[![.NET](https://img.shields.io/badge/.NET-9.0-blue.svg)](https://dotnet.microsoft.com/)
[![Entity Framework](https://img.shields.io/badge/Entity%20Framework-9.0.8-green.svg)](https://docs.microsoft.com/en-us/ef/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-Database-orange.svg)](https://www.microsoft.com/en-us/sql-server)
[![JWT](https://img.shields.io/badge/JWT-Authentication-red.svg)](https://jwt.io/)
[![Swagger](https://img.shields.io/badge/Swagger-API%20Docs-brightgreen.svg)](https://swagger.io/)

A full-featured **ASP.NET Core Web API** for a food delivery system built with **Clean Architecture** principles. This project demonstrates modern .NET development practices including JWT authentication, Entity Framework Core, repository pattern, and comprehensive API documentation.

## ✨ Features

### 🔐 Authentication & Authorization

- **JWT Bearer Token** authentication
- **Role-based authorization** (Admin, User roles)
- **Secure password hashing** using BCrypt
- **User registration** and login endpoints
- **Token-based session management**

### 👥 User Management

- Complete **CRUD operations** for users
- **Profile management** with secure access control
- **Email validation** and duplicate prevention
- **Role assignment** and management
- **User address management** with primary address support

### 🍔 Food Catalog Management

- **CRUD operations** for food items
- **Food categories** support
- **Image URL** management for food items
- **Availability status** tracking
- **Price management** with decimal precision

### 📦 Order Management

- **Complete order lifecycle** management
- **Order status tracking** (Pending, Processing, Delivered, etc.)
- **Order items** with quantity and pricing
- **User-specific order history**
- **Date range filtering** for orders
- **Order details** with full item breakdown

### 🏠 Address Management

- **Multiple addresses** per user
- **Primary address** designation
- **Address CRUD operations**
- **Delivery address** integration with orders

### 📚 API Documentation

- **Interactive Swagger UI** with JWT authentication
- **OpenAPI 3.0** specification
- **Try-it-out** functionality for all endpoints
- **Model schemas** and validation rules

## 🏗️ Architecture

This project follows **Clean Architecture** principles with clear separation of concerns:

```
📁 Alex Home Food.API/           # 🌐 Presentation Layer
├── Controllers/                 # REST API Controllers
├── Program.cs                   # Application startup & configuration
├── appsettings.json            # Configuration settings
└── Properties/launchSettings.json

📁 Alex Home Food.Business/      # 🔧 Business Logic Layer
├── Interfaces/                  # Service contracts
└── Implementations/             # Business logic implementation

📁 Alex Home Food.Data/          # 💾 Data Access Layer
├── Context/AppDbContext.cs      # Entity Framework DbContext
├── Repositories/                # Repository pattern implementation
├── UnitOfWork/                  # Unit of Work pattern
├── Migrations/                  # Database migrations
└── DataAccessExtensions.cs     # Dependency injection setup

📁 Alex Home Food.DTOs/          # 📝 Data Transfer Objects
└── DTOs/                        # Request/Response models

📁 Alex Home Food.Entity/        # 🗃️ Domain Models
├── User/                        # User-related entities
├── Food/                        # Food-related entities
└── Order/                       # Order-related entities
```

## 🛠️ Technologies & Packages

### Core Framework

- **.NET 9.0** - Latest .NET framework
- **ASP.NET Core 9.0** - Web API framework
- **Entity Framework Core 9.0.8** - ORM for database operations
- **SQL Server** - Primary database

### Security & Authentication

- **Microsoft.AspNetCore.Authentication.JwtBearer 9.0.8** - JWT authentication
- **BCrypt.Net-Next 4.0.3** - Password hashing

### Documentation & Development

- **Swashbuckle.AspNetCore 9.0.4** - Swagger/OpenAPI documentation
- **Microsoft.AspNetCore.OpenApi 9.0.7** - OpenAPI support

## 🚀 Getting Started

### Prerequisites

- **.NET 9.0 SDK** or later
- **SQL Server** (LocalDB, Express, or Full)
- **Visual Studio 2022** or **Visual Studio Code** (recommended)

### Installation & Setup

1. **Clone the repository**

   ```bash
   git clone https://github.com/islammohmed/Alex-Home-Food.git
   cd Alex-Home-Food
   ```

2. **Configure the database connection**

   Update the connection string in `Alex Home Food.API/appsettings.json`:

   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=.;Database=HomeFoodDb;Trusted_Connection=True;Encrypt=False;MultipleActiveResultSets=true"
     }
   }
   ```

3. **Configure JWT settings**

   Update JWT configuration in `appsettings.json`:

   ```json
   {
     "Jwt": {
       "Key": "YourSuperSecretJwtSigningKey2024!@#$%^&*()",
       "Issuer": "https://localhost:7121",
       "Audience": "https://localhost:7121"
     }
   }
   ```

4. **Restore packages**

   ```bash
   dotnet restore
   ```

5. **Apply database migrations**

   ```bash
   dotnet ef database update --project "Alex Home Food.Data" --startup-project "Alex Home Food.API"
   ```

6. **Build the solution**

   ```bash
   dotnet build
   ```

7. **Run the application**

   ```bash
   dotnet run --project "Alex Home Food.API"
   ```

8. **Access the API**
   - **Swagger UI**: [https://localhost:7121/swagger](https://localhost:7121/swagger) or [http://localhost:5250/swagger](http://localhost:5250/swagger)
   - **API Base URL**: `https://localhost:7121/api` or `http://localhost:5250/api`

## 📡 API Endpoints

### 🔐 Authentication (`/api/auth`)

| Method | Endpoint    | Description       | Auth Required |
| ------ | ----------- | ----------------- | ------------- |
| POST   | `/register` | Register new user | ❌            |
| POST   | `/login`    | User login        | ❌            |
| GET    | `/profile`  | Get user profile  | ✅            |
| POST   | `/logout`   | User logout       | ✅            |

### 👤 Users (`/api/user`)

| Method | Endpoint         | Description                 | Auth Required |
| ------ | ---------------- | --------------------------- | ------------- |
| GET    | `/`              | Get all users               | ✅ Admin      |
| GET    | `/{id}`          | Get user by ID              | ✅            |
| GET    | `/profile`       | Get current user profile    | ✅            |
| GET    | `/email/{email}` | Get user by email           | ✅ Admin      |
| POST   | `/`              | Create new user             | ✅ Admin      |
| PUT    | `/{id}`          | Update user                 | ✅            |
| PUT    | `/profile`       | Update current user profile | ✅            |
| DELETE | `/{id}`          | Delete user                 | ✅ Admin      |

### 🍔 Food (`/api/food`)

| Method | Endpoint | Description          | Auth Required |
| ------ | -------- | -------------------- | ------------- |
| GET    | `/`      | Get all food items   | ❌            |
| GET    | `/{id}`  | Get food item by ID  | ❌            |
| POST   | `/`      | Create new food item | ✅            |
| PUT    | `/{id}`  | Update food item     | ✅            |
| DELETE | `/{id}`  | Delete food item     | ✅            |

### 📦 Orders (`/api/order`)

| Method | Endpoint           | Description             | Auth Required |
| ------ | ------------------ | ----------------------- | ------------- |
| GET    | `/`                | Get all orders          | ✅            |
| GET    | `/{id}`            | Get order by ID         | ✅            |
| GET    | `/{id}/details`    | Get order with items    | ✅            |
| GET    | `/my-orders`       | Get current user orders | ✅            |
| GET    | `/status/{status}` | Get orders by status    | ✅            |
| POST   | `/`                | Create new order        | ✅            |
| PUT    | `/{id}`            | Update order            | ✅            |
| PATCH  | `/{id}/status`     | Update order status     | ✅            |
| DELETE | `/{id}`            | Delete order            | ✅            |

### 🏠 User Addresses (`/api/useraddress`)

| Method | Endpoint                   | Description                | Auth Required |
| ------ | -------------------------- | -------------------------- | ------------- |
| GET    | `/my-addresses`            | Get current user addresses | ✅            |
| GET    | `/{id}`                    | Get address by ID          | ✅            |
| GET    | `/my-primary-address`      | Get primary address        | ✅            |
| POST   | `/`                        | Create new address         | ✅            |
| PUT    | `/{id}`                    | Update address             | ✅            |
| DELETE | `/{id}`                    | Delete address             | ✅            |
| PATCH  | `/my-primary-address/{id}` | Set primary address        | ✅            |

## 🔒 Security Features

- **🔐 JWT Authentication**: Secure token-based authentication
- **🛡️ Password Security**: BCrypt hashing with salt
- **👮 Role-based Authorization**: Admin and User roles
- **🚫 Data Protection**: Users can only access their own data
- **✅ Input Validation**: Comprehensive model validation
- **🛑 Error Handling**: Structured error responses
- **📝 Audit Trail**: Comprehensive logging

## 🗄️ Database Schema

The application uses **Entity Framework Core** with **Code-First** approach. Key entities:

- **Users**: User accounts and authentication
- **UserRoles**: Role management
- **UserAddresses**: User delivery addresses
- **Food**: Food items catalog
- **FoodCategories**: Food categorization
- **Orders**: Order management
- **OrderItems**: Order line items

## 🧪 Testing the API

### Using Swagger UI

1. Navigate to the Swagger UI at `https://localhost:7121/swagger`
2. Click **"Authorize"** button
3. Register a new user or login with existing credentials
4. Copy the JWT token from the login response
5. Enter `Bearer {your-token}` in the authorization field
6. Test any endpoint with the **"Try it out"** feature

### Sample API Calls

**Register a new user:**

```bash
curl -X POST "https://localhost:7121/api/auth/register" \
  -H "Content-Type: application/json" \
  -d "{
    \"name\": \"John Doe\",
    \"email\": \"john@example.com\",
    \"password\": \"SecurePass123!\"
  }"
```

**Login:**

```bash
curl -X POST "https://localhost:7121/api/auth/login" \
  -H "Content-Type: application/json" \
  -d "{
    \"email\": \"john@example.com\",
    \"password\": \"SecurePass123!\"
  }"
```

## 🛠️ Development

### Adding New Features

1. **Entity**: Add new entity in `Alex Home Food.Entity`
2. **Migration**: Run `dotnet ef migrations add YourMigrationName`
3. **Repository**: Implement repository in `Alex Home Food.Data/Repositories`
4. **Service**: Add business logic in `Alex Home Food.Business`
5. **DTO**: Create DTOs in `Alex Home Food.DTOs`
6. **Controller**: Implement API endpoints in `Alex Home Food.API/Controllers`

### Code Style

- Follow **C# naming conventions**
- Use **async/await** for all database operations
- Implement proper **error handling** and **logging**
- Add **XML documentation** for public APIs
- Follow **SOLID principles**

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

1. **Fork** the repository
2. **Create** your feature branch (`git checkout -b feature/AmazingFeature`)
3. **Commit** your changes (`git commit -m 'Add some AmazingFeature'`)
4. **Push** to the branch (`git push origin feature/AmazingFeature`)
5. **Open** a Pull Request

## 📄 License

This project is licensed under the **MIT License** - see the [LICENSE](LICENSE) file for details.

## 👨‍💻 Author

**Islam Mohammed**

- GitHub: [@islammohmed](https://github.com/islammohmed)

## 🙏 Acknowledgments

- ASP.NET Core Team for the excellent framework
- Entity Framework Core Team for the powerful ORM
- Swagger/OpenAPI for API documentation tools
- The .NET Community for continuous inspiration

---
