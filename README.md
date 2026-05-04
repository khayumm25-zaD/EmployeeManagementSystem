# Employee Management System - ASP.NET Core Web API

## Project Overview

A comprehensive ASP.NET Core Web API for managing employees with JWT-based authentication and role-based authorization. Built with .NET 8, Entity Framework Core, and SQL Server.

## Features

✅ **RESTful API** - Complete CRUD operations for Employee management
✅ **JWT Authentication** - Secure token-based authentication
✅ **Role-Based Authorization** - Admin and User roles
✅ **Clean Architecture** - Layered architecture (Controllers → Services → Repositories → DbContext)
✅ **Database** - SQL Server with Entity Framework Core
✅ **Validation** - Data Annotations for input validation
✅ **Error Handling** - Global exception handling middleware
✅ **API Documentation** - Swagger UI with JWT support

## Project Structure

```
EmployeeManagementSystem/
├── Controllers/
│   ├── AuthController.cs
│   └── EmployeesController.cs
├── Models/
│   ├── DTOs/
│   │   ├── RegisterRequest.cs
│   │   ├── LoginRequest.cs
│   │   ├── AuthResponse.cs
│   │   ├── EmployeeDto.cs
│   │   └── CreateEmployeeRequest.cs
│   ├── Entities/
│   │   ├── Employee.cs
│   │   └── User.cs
│   └── ApiResponse.cs
├── Data/
│   └── ApplicationDbContext.cs
├── Services/
│   ├── Interfaces/
│   │   ├── IAuthService.cs
│   │   ├── IEmployeeService.cs
│   │   └── ITokenService.cs
│   ├── AuthService.cs
│   ├── EmployeeService.cs
│   └── TokenService.cs
├── Repositories/
│   ├── Interfaces/
│   │   ├── IRepositoryBase.cs
│   │   ├── IEmployeeRepository.cs
│   │   └── IUserRepository.cs
│   ├── RepositoryBase.cs
│   ├── EmployeeRepository.cs
│   └── UserRepository.cs
├── Middleware/
│   └── ExceptionHandlingMiddleware.cs
├── appsettings.json
├── Program.cs
└── README.md
```

## Prerequisites

- **.NET 8 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/8.0)
- **SQL Server** - Local or Azure SQL Database
- **Visual Studio 2022** or **Visual Studio Code**

## Setup Instructions

### 1. Clone the Repository

```bash
git clone https://github.com/khayumm25-zaD/EmployeeManagementSystem.git
cd EmployeeManagementSystem
```

### 2. Configure Database Connection

Edit `appsettings.json` and update the connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=EmployeeManagementDb;Trusted_Connection=true;TrustServerCertificate=true;"
}
```

**For Windows Authentication:**
```
Server=localhost;Database=EmployeeManagementDb;Trusted_Connection=true;TrustServerCertificate=true;
```

**For SQL Authentication:**
```
Server=localhost;Database=EmployeeManagementDb;User Id=sa;Password=YourPassword;TrustServerCertificate=true;
```

### 3. Install Dependencies

```bash
dotnet restore
```

### 4. Apply Database Migrations

```bash
# Add migration
dotnet ef migrations add InitialCreate

# Update database
dotnet ef database update
```

### 5. Run the Application

```bash
dotnet run
```

The API will be available at: `https://localhost:5001`

Swagger UI: `https://localhost:5001/swagger`

## API Endpoints

### Authentication Endpoints

#### 1. Register User

**POST** `/api/auth/register`

**Request:**
```json
{
  "username": "john_doe",
  "email": "john@example.com",
  "password": "Password123!",
  "role": "User"
}
```

**Response (201 Created):**
```json
{
  "success": true,
  "message": "User registered successfully",
  "data": {
    "id": 1,
    "username": "john_doe",
    "email": "john@example.com",
    "role": "User"
  }
}
```

#### 2. Login User

**POST** `/api/auth/login`

**Request:**
```json
{
  "email": "john@example.com",
  "password": "Password123!"
}
```

**Response (200 OK):**
```json
{
  "success": true,
  "message": "Login successful",
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "expiresIn": 3600,
    "username": "john_doe",
    "role": "User"
  }
}
```

### Employee Endpoints

#### 3. Get All Employees

**GET** `/api/employees`

**Headers:**
```
Authorization: Bearer YOUR_JWT_TOKEN
```

**Response (200 OK):**
```json
{
  "success": true,
  "message": "Employees retrieved successfully",
  "data": [
    {
      "id": 1,
      "name": "John Doe",
      "email": "john.doe@company.com",
      "department": "IT",
      "salary": 75000
    }
  ]
}
```

#### 4. Get Employee by ID

**GET** `/api/employees/{id}`

**Response (200 OK):**
```json
{
  "success": true,
  "message": "Employee retrieved successfully",
  "data": {
    "id": 1,
    "name": "John Doe",
    "email": "john.doe@company.com",
    "department": "IT",
    "salary": 75000
  }
}
```

#### 5. Create Employee

**POST** `/api/employees`

**Headers:**
```
Authorization: Bearer YOUR_JWT_TOKEN
Role: Admin (Required)
```

**Request:**
```json
{
  "name": "Jane Smith",
  "email": "jane.smith@company.com",
  "department": "HR",
  "salary": 65000
}
```

**Response (201 Created):**
```json
{
  "success": true,
  "message": "Employee created successfully",
  "data": {
    "id": 2,
    "name": "Jane Smith",
    "email": "jane.smith@company.com",
    "department": "HR",
    "salary": 65000
  }
}
```

#### 6. Update Employee

**PUT** `/api/employees/{id}`

**Headers:**
```
Authorization: Bearer YOUR_JWT_TOKEN
Role: Admin (Required)
```

**Request:**
```json
{
  "name": "Jane Smith Updated",
  "email": "jane.updated@company.com",
  "department": "IT",
  "salary": 70000
}
```

**Response (200 OK):**
```json
{
  "success": true,
  "message": "Employee updated successfully",
  "data": {
    "id": 2,
    "name": "Jane Smith Updated",
    "email": "jane.updated@company.com",
    "department": "IT",
    "salary": 70000
  }
}
```

#### 7. Delete Employee

**DELETE** `/api/employees/{id}`

**Headers:**
```
Authorization: Bearer YOUR_JWT_TOKEN
Role: Admin (Required)
```

**Response (200 OK):**
```json
{
  "success": true,
  "message": "Employee deleted successfully",
  "data": null
}
```

## Error Responses

### 400 Bad Request
```json
{
  "success": false,
  "message": "Validation failed",
  "errors": [
    "Email is required",
    "Salary must be greater than 0"
  ]
}
```

### 401 Unauthorized
```json
{
  "success": false,
  "message": "Unauthorized",
  "data": null
}
```

### 403 Forbidden
```json
{
  "success": false,
  "message": "Access denied. Admin role required.",
  "data": null
}
```

### 404 Not Found
```json
{
  "success": false,
  "message": "Employee not found",
  "data": null
}
```

### 500 Internal Server Error
```json
{
  "success": false,
  "message": "An error occurred while processing your request",
  "data": null
}
```

## Testing with Postman

1. **Register a User**
   - POST to `/api/auth/register`
   - Use role: "Admin" for full access

2. **Login**
   - POST to `/api/auth/login`
   - Copy the JWT token from response

3. **Set Authorization**
   - In Postman, go to "Authorization" tab
   - Select "Bearer Token"
   - Paste the JWT token

4. **Test Employee Endpoints**
   - Create, Read, Update, Delete employees

## Key Technologies

- **Framework**: ASP.NET Core 8
- **Database**: SQL Server with Entity Framework Core
- **Authentication**: JWT (JSON Web Tokens)
- **Validation**: Data Annotations
- **Documentation**: Swagger/OpenAPI
- **Dependency Injection**: Built-in ASP.NET Core DI

## Security Features

✅ Password hashing using BCrypt
✅ JWT token-based authentication
✅ Role-based access control (RBAC)
✅ Global exception handling
✅ Input validation
✅ Secure API endpoints

## Database Schema

### Users Table
```sql
CREATE TABLE [Users] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [Username] NVARCHAR(100) NOT NULL UNIQUE,
    [Email] NVARCHAR(100) NOT NULL UNIQUE,
    [PasswordHash] NVARCHAR(MAX) NOT NULL,
    [Role] NVARCHAR(50) NOT NULL,
    [CreatedAt] DATETIME2 NOT NULL
);
```

### Employees Table
```sql
CREATE TABLE [Employees] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [Name] NVARCHAR(100) NOT NULL,
    [Email] NVARCHAR(100) NOT NULL UNIQUE,
    [Department] NVARCHAR(100) NOT NULL,
    [Salary] DECIMAL(18,2) NOT NULL,
    [CreatedAt] DATETIME2 NOT NULL,
    [UpdatedAt] DATETIME2
);
```

## Troubleshooting

### Connection String Issues
- Ensure SQL Server is running
- Verify server name and credentials
- Check `TrustServerCertificate=true` for local development

### Migration Issues
```bash
# Remove last migration
dotnet ef migrations remove

# Reapply migrations
dotnet ef database update
```

### Port Already in Use
```bash
# Run on different port
dotnet run --urls "https://localhost:5002"
```

## Best Practices Used

1. **Separation of Concerns** - Each layer has specific responsibilities
2. **Dependency Injection** - Loose coupling between components
3. **DTOs** - Data transfer objects for API communication
4. **Repository Pattern** - Abstraction for data access
5. **Global Exception Handling** - Centralized error management
6. **Input Validation** - Data Annotations for consistency
7. **Security** - JWT, password hashing, role-based access

## Interview Tips

1. Explain the layered architecture and why it's important
2. Discuss JWT authentication flow
3. Explain repository pattern benefits
4. Talk about dependency injection advantages
5. Mention global exception handling benefits
6. Discuss role-based authorization implementation
7. Explain Entity Framework Core usage

## License

MIT License

## Support

For issues or questions, please create an issue in the repository.
