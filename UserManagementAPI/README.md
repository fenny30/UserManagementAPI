# User Management API

A comprehensive .NET 8 Web API for managing users with authentication, logging, and validation middleware.

## Features

- **CRUD Operations**: Complete Create, Read, Update, Delete operations for user management
- **JWT Authentication**: Secure token-based authentication system
- **Data Validation**: Comprehensive input validation using Data Annotations
- **Middleware**: Custom logging and exception handling middleware
- **Database**: Entity Framework Core with in-memory database (easily switchable to SQL Server)
- **Swagger/OpenAPI**: Interactive API documentation
- **Error Handling**: Centralized exception handling with proper HTTP status codes

## API Endpoints

### Authentication
- `POST /api/auth/login` - User login and JWT token generation
- `POST /api/auth/validate` - Validate JWT token (requires authentication)

### Users (Requires Authentication)
- `GET /api/users` - Get all users
- `GET /api/users/{id}` - Get user by ID
- `POST /api/users` - Create new user
- `PUT /api/users/{id}` - Update existing user
- `DELETE /api/users/{id}` - Delete user

## Data Models

### User
- Id (int)
- FirstName (string, required, max 50 chars)
- LastName (string, required, max 50 chars)
- Email (string, required, email format, max 100 chars, unique)
- Password (string, required, min 6 chars, max 100 chars)
- PhoneNumber (string, phone format, optional, max 20 chars)
- Department (string, optional, max 50 chars)
- CreatedAt (DateTime)
- UpdatedAt (DateTime?)
- IsActive (bool)

## Getting Started

### Prerequisites
- .NET 8 SDK
- Visual Studio 2022 or VS Code

### Installation

1. Clone the repository
2. Navigate to the project directory
3. Run the application:

```bash
dotnet run
```

The API will be available at `https://localhost:7123` and `http://localhost:5123`.

### Swagger Documentation
Visit `https://localhost:7123/swagger` to explore the API documentation and test endpoints.

## Usage Examples

### Login
```bash
curl -X POST "https://localhost:7123/api/auth/login" \
-H "Content-Type: application/json" \
-d '{
  "email": "john.doe@example.com",
  "password": "Password123!"
}'
```

### Create User
```bash
curl -X POST "https://localhost:7123/api/users" \
-H "Content-Type: application/json" \
-H "Authorization: Bearer YOUR_JWT_TOKEN" \
-d '{
  "firstName": "Alice",
  "lastName": "Wilson",
  "email": "alice.wilson@example.com",
  "password": "Password123!",
  "phoneNumber": "+1234567890",
  "department": "Engineering"
}'
```

### Get All Users
```bash
curl -X GET "https://localhost:7123/api/users" \
-H "Authorization: Bearer YOUR_JWT_TOKEN"
```

## Architecture

The project follows a clean architecture pattern with:

- **Controllers**: Handle HTTP requests and responses
- **Services**: Business logic layer
- **Repositories**: Data access layer
- **Models**: Data transfer objects and entities
- **Middleware**: Cross-cutting concerns (logging, exception handling)
- **Data**: Database context and seeding

## Security Features

- JWT token-based authentication
- Password validation (minimum 6 characters)
- Email uniqueness validation
- Input sanitization and validation
- Secure error handling (no sensitive information exposure)

## Logging

Comprehensive logging is implemented for:
- Request/response tracking with execution time
- Error logging with full exception details
- User action auditing (create, update, delete operations)

## Future Enhancements

- Password hashing with BCrypt
- Role-based authorization
- Email verification
- Password reset functionality
- Rate limiting
- Unit and integration tests
- Database migrations for SQL Server
- Docker containerization

## Project Structure

```
UserManagementAPI/
├── Controllers/
│   ├── AuthController.cs
│   └── UsersController.cs
├── Data/
│   ├── ApplicationDbContext.cs
│   └── DatabaseSeeder.cs
├── Middleware/
│   ├── ExceptionHandlingMiddleware.cs
│   └── LoggingMiddleware.cs
├── Models/
│   └── User.cs
├── Repositories/
│   ├── IUserRepository.cs
│   └── UserRepository.cs
├── Services/
│   ├── IAuthService.cs
│   ├── AuthService.cs
│   ├── IUserService.cs
│   └── UserService.cs
├── Program.cs
├── appsettings.json
├── UserManagementAPI.csproj
└── README.md
```
