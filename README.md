# TaskManagerApi

A RESTful Web API built with ASP.NET Core for managing users, categories, and daily tasks with authentication and role-based access.

## Tech Stack
- .NET / ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- JWT Authentication
- Swagger / OpenAPI

## Database Design
![Database ERD](docs/erd.png)

The schema consists of three main tables: `Users`, `Categories`, and `TaskItems`. Deleting a user cascades to their categories and tasks, while the relationship between `Categories` and `TaskItems` uses `Restrict` delete behavior to avoid multiple cascade paths in SQL Server.

## User Stories
- As a user, I want to register a new account and log in to receive a JWT token.
- As a user, I want to create, view, update, and delete my own task categories.
- As a user, I want to create a task with a title, optional description, status, priority, optional due date, and category.
- As a user, I want to view my tasks and filter them by status, priority, or category.
- As a user, I want to update task details, change task status, or delete a task.
- As an admin, I want to manage users and oversee system access.