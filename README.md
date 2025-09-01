# Task Manager - Clean Architecture Demo

A comprehensive task management application demonstrating clean architecture principles using .NET 9, TypeScript, and modern development practices including Domain-Driven Design (DDD) and Command Query Responsibility Segregation (CQRS).

## 🏗️ Architecture Overview

This application follows Clean Architecture principles with clear separation of concerns across multiple layers:

### Backend Architecture (.NET 9)

```
┌─────────────────────────────────────────────────────────────┐
│                        API Layer                            │
│  Controllers, Middleware, Configuration, Swagger/OpenAPI   │
└─────────────────────────────────────────────────────────────┘
                                │
┌─────────────────────────────────────────────────────────────┐
│                   Application Layer                         │
│     CQRS Commands/Queries, Handlers, DTOs, Validation      │
└─────────────────────────────────────────────────────────────┘
                                │
┌─────────────────────────────────────────────────────────────┐
│                     Domain Layer                            │
│    Entities, Value Objects, Domain Events, Repositories    │
└─────────────────────────────────────────────────────────────┘
                                │
┌─────────────────────────────────────────────────────────────┐
│                 Infrastructure Layer                        │
│   EF Core, Database Context, Repository Implementations    │
└─────────────────────────────────────────────────────────────┘
```

### Frontend Architecture (TypeScript + React)

- **React 18** with TypeScript for type safety
- **Tailwind CSS** for styling
- **shadcn/ui** components for consistent UI
- **Service layer** for API communication
- **Custom hooks** for state management

## 🚀 Features

### Core Functionality
- ✅ Create, read, update, and delete tasks
- ✅ Task status management (Todo, In Progress, Done, Cancelled)
- ✅ Priority levels (Low, Medium, High, Critical)
- ✅ Due date tracking with overdue detection
- ✅ Task search and filtering
- ✅ Real-time statistics dashboard

### Technical Features
- ✅ **Clean Architecture** with proper layer separation
- ✅ **Domain-Driven Design** with rich domain models
- ✅ **CQRS** pattern for command and query separation
- ✅ **Domain Events** for decoupled business logic
- ✅ **FluentValidation** for input validation
- ✅ **AutoMapper** for object mapping
- ✅ **Entity Framework Core** with migrations
- ✅ **Swagger/OpenAPI** documentation
- ✅ **Unit and Integration Tests**
- ✅ **Docker containerization**
- ✅ **PostgreSQL** database support

## 🛠️ Technology Stack

### Backend
- **.NET 9** - Latest .NET framework
- **ASP.NET Core** - Web API framework
- **Entity Framework Core** - ORM with PostgreSQL support
- **MediatR** - CQRS and mediator pattern implementation
- **FluentValidation** - Input validation
- **AutoMapper** - Object-to-object mapping
- **Swagger/OpenAPI** - API documentation

### Frontend
- **React 18** - UI library
- **TypeScript** - Type-safe JavaScript
- **Vite** - Build tool and dev server
- **Tailwind CSS** - Utility-first CSS framework
- **shadcn/ui** - Modern UI components
- **Lucide React** - Icon library

### Database & Infrastructure
- **PostgreSQL** - Primary database
- **SQLite** - Development database
- **Docker** - Containerization
- **Docker Compose** - Multi-container orchestration

### Testing
- **xUnit** - Testing framework
- **FluentAssertions** - Assertion library
- **Moq** - Mocking framework
- **Microsoft.AspNetCore.Mvc.Testing** - Integration testing

## 📋 Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Node.js 18+](https://nodejs.org/)
- [Docker & Docker Compose](https://docs.docker.com/get-docker/)
- [Git](https://git-scm.com/)

## 🚀 Quick Start

### Option 1: Docker Compose (Recommended)

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd TaskManager
   ```

2. **Start the application**
   ```bash
   docker-compose up --build
   ```

3. **Access the application**
   - API: http://localhost:5000
   - Swagger UI: http://localhost:5000/swagger
   - Database: PostgreSQL on localhost:5432

### Option 2: Local Development

#### Backend Setup

1. **Navigate to the project root**
   ```bash
   cd TaskManager
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Update database**
   ```bash
   dotnet ef database update --project src/TaskManager.Infrastructure --startup-project src/TaskManager.API
   ```

4. **Run the API**
   ```bash
   dotnet run --project src/TaskManager.API
   ```

   The API will be available at https://localhost:7000 or http://localhost:5000

#### Frontend Setup

1. **Navigate to frontend directory**
   ```bash
   cd frontend/task-manager-frontend
   ```

2. **Install dependencies**
   ```bash
   pnpm install
   ```

3. **Start development server**
   ```bash
   pnpm run dev --host
   ```

   The frontend will be available at http://localhost:5173

## 🧪 Running Tests

### Backend Tests
```bash
# Run all tests
dotnet test

# Run specific test project
dotnet test tests/TaskManager.Domain.Tests
dotnet test tests/TaskManager.Application.Tests
dotnet test tests/TaskManager.API.Tests

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"
```

### Frontend Tests
```bash
cd frontend/task-manager-frontend
pnpm test
```

## 📁 Project Structure

```
TaskManager/
├── src/
│   ├── TaskManager.API/              # Web API layer
│   │   ├── Controllers/              # API controllers
│   │   ├── Program.cs               # Application entry point
│   │   └── appsettings.json         # Configuration
│   ├── TaskManager.Application/      # Application layer
│   │   ├── Features/                # CQRS commands/queries
│   │   ├── DTOs/                    # Data transfer objects
│   │   ├── Mappings/                # AutoMapper profiles
│   │   └── Common/                  # Shared application logic
│   ├── TaskManager.Domain/           # Domain layer
│   │   ├── Entities/                # Domain entities
│   │   ├── Events/                  # Domain events
│   │   ├── Enums/                   # Domain enumerations
│   │   ├── Repositories/            # Repository interfaces
│   │   └── Common/                  # Base classes
│   └── TaskManager.Infrastructure/   # Infrastructure layer
│       ├── Data/                    # EF Core context & configurations
│       └── Repositories/            # Repository implementations
├── tests/
│   ├── TaskManager.Domain.Tests/     # Domain layer tests
│   ├── TaskManager.Application.Tests/ # Application layer tests
│   └── TaskManager.API.Tests/        # API integration tests
├── frontend/
│   └── task-manager-frontend/        # React TypeScript frontend
│       ├── src/
│       │   ├── components/          # React components
│       │   ├── services/            # API services
│       │   ├── types/               # TypeScript types
│       │   └── hooks/               # Custom React hooks
│       └── public/                  # Static assets
├── docker-compose.yml               # Docker Compose configuration
├── Dockerfile                       # Docker image definition
└── README.md                        # This file
```

## 🔧 Configuration

### Database Configuration

The application supports both PostgreSQL (production) and SQLite (development):

**appsettings.json** (SQLite - Development)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=taskmanager.db"
  }
}
```

**Environment Variables** (PostgreSQL - Production)
```bash
ConnectionStrings__DefaultConnection="Host=localhost;Database=taskmanager;Username=taskmanager;Password=taskmanager123"
```

### Environment Variables

| Variable | Description | Default |
|----------|-------------|---------|
| `ASPNETCORE_ENVIRONMENT` | Environment (Development/Production) | Development |
| `ASPNETCORE_URLS` | URLs to bind to | http://+:5000 |
| `ConnectionStrings__DefaultConnection` | Database connection string | SQLite connection |

## 📚 API Documentation

When running the application, visit `/swagger` to access the interactive API documentation.

### Key Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/tasks` | Get all tasks |
| GET | `/api/tasks/{id}` | Get task by ID |
| POST | `/api/tasks` | Create new task |
| PUT | `/api/tasks/{id}` | Update task |
| PATCH | `/api/tasks/{id}/status` | Update task status |
| DELETE | `/api/tasks/{id}` | Delete task |

## 🏛️ Architecture Principles

### Clean Architecture Benefits
- **Independence**: Business logic is independent of frameworks, UI, and databases
- **Testability**: Business rules can be tested without UI, database, or external services
- **UI Independence**: UI can change without changing business rules
- **Database Independence**: Business rules are not bound to the database
- **External Agency Independence**: Business rules don't know about external interfaces

### Domain-Driven Design (DDD)
- **Rich Domain Models**: Entities contain business logic and invariants
- **Domain Events**: Decoupled communication between bounded contexts
- **Repository Pattern**: Abstraction over data access
- **Value Objects**: Immutable objects representing domain concepts

### CQRS (Command Query Responsibility Segregation)
- **Commands**: Operations that change state
- **Queries**: Operations that return data
- **Handlers**: Process commands and queries
- **Separation**: Different models for reading and writing

## 🔍 Key Design Patterns

1. **Repository Pattern** - Data access abstraction
2. **Mediator Pattern** - Decoupled request/response handling
3. **Domain Events** - Decoupled domain logic communication
4. **Factory Pattern** - Object creation abstraction
5. **Strategy Pattern** - Algorithm encapsulation
6. **Specification Pattern** - Business rule encapsulation

## 🚀 Deployment

### Docker Deployment

The application includes Docker support for easy deployment:

```bash
# Build and run with Docker Compose
docker-compose up --build -d

# Scale the API service
docker-compose up --scale api=3

# View logs
docker-compose logs -f api

# Stop services
docker-compose down
```

### Production Considerations

1. **Environment Variables**: Configure production settings
2. **Database Migrations**: Run migrations in production
3. **Logging**: Configure structured logging
4. **Health Checks**: Monitor application health
5. **Security**: Implement authentication and authorization
6. **Performance**: Add caching and optimization
7. **Monitoring**: Add application performance monitoring

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

### Development Guidelines

- Follow Clean Architecture principles
- Write unit tests for new features
- Use conventional commit messages
- Update documentation for API changes
- Ensure Docker builds successfully

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- Clean Architecture by Robert C. Martin
- Domain-Driven Design by Eric Evans
- CQRS pattern by Greg Young
- .NET Community for excellent tooling and libraries

---

**Built with ❤️ using Clean Architecture principles**

