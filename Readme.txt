# Task Management API

A clean, DDD-style ASP.NET Core 8 REST API for managing tasks with JWT authentication, Redis caching, and background processing.

---

## Tech Stack

- **.NET 8** / ASP.NET Core Web API
- **PostgreSQL** (via EF Core + Npgsql)
- **Redis** (StackExchange.Redis + IDistributedCache)
- **JWT Authentication** (Microsoft.AspNetCore.Authentication.JwtBearer)
- **BCrypt** password hashing
- **Swagger / OpenAPI** with JWT support
- **Docker & Docker Compose**

---

## Project Structure (DDD-style)

```
TaskManagement/
├── src/
│   ├── TaskManagement.Domain/          # Entities, Enums, Repository interfaces
│   │   ├── Users/
│   │   │   ├── User.cs
│   │   │   └── IUserRepository.cs
│   │   ├── Tasks/
│   │   │   ├── TaskItem.cs
│   │   │   └── ITaskRepository.cs
│   │   └── Common/BaseEntity.cs
│   │
│   ├── TaskManagement.Application/     # Business logic, Services, DTOs, Interfaces
│   │   ├── Users/
│   │   │   ├── UserService.cs
│   │   │   └── DTOs/UserDtos.cs
│   │   ├── Tasks/
│   │   │   ├── TaskService.cs
│   │   │   └── DTOs/TaskDtos.cs
│   │   └── Common/
│   │       ├── Result.cs
│   │       ├── IPasswordHasher.cs
│   │       ├── IJwtService.cs
│   │       ├── ICacheService.cs
│   │       └── ITaskQueue.cs
│   │
│   ├── TaskManagement.Infrastructure/  # EF Core, Redis, JWT, BCrypt, Background worker
│   │   ├── Persistence/
│   │   │   ├── AppDbContext.cs
│   │   │   ├── UserRepository.cs
│   │   │   ├── TaskRepository.cs
│   │   │   ├── Configurations/
│   │   │   ├── Migrations/
│   │   │   └── Seeders/DatabaseSeeder.cs
│   │   ├── Redis/RedisCacheService.cs
│   │   ├── Identity/
│   │   │   ├── JwtService.cs
│   │   │   └── BcryptPasswordHasher.cs
│   │   └── BackgroundServices/
│   │       ├── InMemoryTaskQueue.cs
│   │       └── TaskProcessingWorker.cs
│   │
│   └── TaskManagement.API/             # Controllers, Middleware, Extensions
│       ├── Controllers/
│       │   ├── AuthController.cs
│       │   ├── UsersController.cs
│       │   ├── AdminController.cs
│       │   └── TasksController.cs
│       ├── Middleware/ExceptionHandlingMiddleware.cs
│       ├── Extensions/ServiceExtensions.cs
│       └── Program.cs
│
├── docker/Dockerfile
├── docker-compose.yml
└── README.md
```

---

## Setup & Running

### Option 1 — Docker Compose (Recommended)

```bash
docker-compose up --build
```

The API will be available at **http://localhost:5000**  
Swagger UI will open at **http://localhost:5000** (root)

### Option 2 — Manual Setup

**Prerequisites:**
- .NET 8 SDK
- PostgreSQL 15+
- Redis 7+

**Steps:**

1. Clone / unzip the project
2. Update connection strings in `src/TaskManagement.API/appsettings.json`
3. Run the API:

```bash
cd src/TaskManagement.API
dotnet run
```

EF Core migrations run automatically on startup via `database.MigrateAsync()`.

---

## Seeded Admin Credentials

| Field    | Value               |
|----------|---------------------|
| Email    | admin@example.com   |
| Password | Admin@123           |

The admin is seeded automatically on first startup.

---

## API Endpoints

### Authentication (public)
| Method | Route              | Description               |
|--------|--------------------|---------------------------|
| POST   | /api/auth/register | Register new user         |
| POST   | /api/auth/login    | Login, receive JWT token  |

### User Profile (authenticated)
| Method | Route           | Description                |
|--------|-----------------|----------------------------|
| GET    | /api/users/me   | Get current user profile   |

### Admin — User Management (Admin role only)
| Method | Route                  | Description         |
|--------|------------------------|---------------------|
| GET    | /api/admin/users       | List all users      |
| POST   | /api/admin/users       | Create a new user   |
| DELETE | /api/admin/users/{id}  | Soft-delete a user  |

### Tasks (authenticated, own tasks only)
| Method | Route                        | Description                              |
|--------|------------------------------|------------------------------------------|
| POST   | /api/tasks                   | Create a task (queues background job)    |
| GET    | /api/tasks                   | Get all tasks (sorted by priority, date) |
| GET    | /api/tasks/{id}              | Get task by ID (Redis cached)            |
| PATCH  | /api/tasks/{id}/status       | Update task status (invalidates cache)   |

---

## Business Logic

- **Duplicate prevention**: Cannot create two tasks with the same title on the same day for the same user.
- **Sort order**: Tasks returned sorted by priority (High → Medium → Low) then by creation date (oldest first).

---

## Redis Caching

- `GET /api/tasks/{id}` checks Redis first. On miss, loads from DB and caches for 10 minutes.
- `PATCH /api/tasks/{id}/status` invalidates the cache entry for that task.

---

## Background Processing

On task creation, the task ID is enqueued into an `InMemoryTaskQueue` (a `ConcurrentQueue<Guid>`).  
A `TaskProcessingWorker` (ASP.NET `BackgroundService`) polls the queue every 500ms. When it picks up a task ID, it simulates a 1-second delay, then transitions the task from `Pending` → `InProgress`.

---

## Authentication Flow

1. Register via `POST /api/auth/register`
2. Login via `POST /api/auth/login` → receive JWT
3. In Swagger: click **Authorize**, enter `Bearer <your_token>`
4. All `/api/tasks` and `/api/users/me` endpoints are protected
5. `/api/admin/*` endpoints additionally require the `Admin` role

---

## Assumptions

- Soft delete is used for users (`IsDeleted` flag), so data is never permanently removed.
- The background worker simulates processing by moving a task from `Pending` to `InProgress` after ~1 second.
- JWT tokens expire after 24 hours (configurable via `Jwt:ExpiresInHours`).
- Task priority values: `Low`, `Medium`, `High`.
- Task status values: `Pending`, `InProgress`, `Done`.
- Admin can create users with any role (User or Admin).

---

## Optional Bonuses Implemented

- ✅ Global exception handling middleware
- ✅ Docker & Docker Compose support
- ✅ Soft delete for users
- ✅ Clean structured logging via `ILogger`