# Project Management API

Backend .NET Developer technical assessment: a small Project and Task Management API using ASP.NET Core Web API, Entity Framework Core, SQL Server, JWT authentication, and Clean Architecture.

## Technologies

- .NET 9
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- JWT Bearer Authentication
- Swagger / OpenAPI

## Architecture

The solution follows Clean Architecture with four projects:

- `ProjectManagement.Domain`: entities, enums, constants, and repository interfaces.
- `ProjectManagement.Application`: DTOs, service interfaces, business services, validation, exceptions, and response wrapper.
- `ProjectManagement.Infrastructure`: EF Core DbContext, configurations, repositories, password hashing, JWT service, and migrations.
- `ProjectMangement_Task`: API project containing controllers, middleware, dependency injection, Swagger, and application startup.

## Features

- Register user
- Login user
- JWT token generation
- Create, read, update, and delete projects for the authenticated user
- Create tasks inside projects
- Get tasks by project
- Update task status
- Delete tasks
- Global exception handling
- Generic API response wrapper
- Role-based authorization with `User` role

## Database

Connection string location:

```text
ProjectMangement_Task/appsettings.json
```

Configured SQL Server database:

```text
Server=Zone-CAI-0118\SQLEXPRESS08;Database=ProjectMangement_DB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;
```

## Run the Project

Restore packages:

```bash
dotnet restore
```

Apply database migrations:

```bash
dotnet ef database update --project ProjectManagement.Infrastructure --startup-project ProjectMangement_Task
```

Run the API:

```bash
dotnet run --project ProjectMangement_Task
```

Open Swagger:

```text
https://localhost:7270/swagger
```

## Main Endpoints

Authentication:

```http
POST /api/auth/register
POST /api/auth/login
```

Projects:

```http
POST   /api/projects
GET    /api/projects
GET    /api/projects/{id}
PUT    /api/projects/{id}
DELETE /api/projects/{id}
```

Tasks:

```http
POST   /api/projects/{projectId}/tasks
GET    /api/projects/{projectId}/tasks
PATCH  /api/tasks/{taskId}/status
DELETE /api/tasks/{taskId}
```

## Example Requests

Register:

```json
{
  "fullName": "Mohamed Ahmed",
  "email": "mohamed@example.com",
  "password": "Password123"
}
```

Login:

```json
{
  "email": "mohamed@example.com",
  "password": "Password123"
}
```

Create project:

```json
{
  "name": "Backend Assessment",
  "description": "Project management API"
}
```

Create task:

```json
{
  "title": "Create API endpoints",
  "description": "Implement project and task endpoints",
  "dueDate": "2026-07-01T12:00:00Z",
  "priority": "High"
}
```

Update task status:

```json
{
  "status": "Completed"
}
```

## Enum Values

Task priority:

- `Low`
- `Medium`
- `High`

Task status:

- `ToDo`
- `InProgress`
- `Completed`

## Important Notes

- The database migration files are included under `ProjectManagement.Infrastructure/Migrations`.
- Swagger is configured and supports JWT Bearer authorization.
- Use the `Authorize` button in Swagger and paste the JWT token returned from login.
- All project and task operations require authentication.
- Each user can access only their own projects and tasks.
