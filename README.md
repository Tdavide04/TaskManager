# TaskManager

A task management web application built with **ASP.NET Core 8 MVC**, **Entity Framework Core** and **MySQL**.  
Developed as a portfolio project to demonstrate backend development skills in the .NET ecosystem.

---

## Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core 8 MVC |
| ORM | Entity Framework Core 8 + Pomelo |
| Database | MySQL 8 |
| Authentication | Cookie Authentication + BCrypt |
| Frontend | Razor Views + Bootstrap 5 |

---

## Features

- **Authentication** — Register and Login with cookie-based auth and BCrypt password hashing. No ASP.NET Identity — implemented from scratch using Claims.
- **Task Management** — Full CRUD with status (`Todo`, `InProgress`, `Completed`, `Cancelled`), priority (`Low`, `Medium`, `High`), due date and category assignment.
- **Category Management** — Full CRUD for categories. Three default categories (Work, Personal, Study) are automatically created on registration.
- **Data Isolation** — Each user can only access their own tasks and categories. Enforced at the repository level via `userId` filtering.

---

## Architecture & Design Decisions

The project follows the **Repository Pattern** with a generic `IRepository<T>` base interface extended by entity-specific interfaces. Controllers depend on abstractions rather than concrete implementations, keeping the data access layer decoupled from business logic.

Authentication is handled via **ASP.NET Core Cookie Authentication**. After login, user identity is stored in an encrypted cookie using Claims — no session, no ASP.NET Identity overhead. Passwords are always hashed with BCrypt before being persisted.

`Status` and `Priority` are C# enums stored as strings in the database via EF Core's `HasConversion<string>()`, trading a small amount of storage for significantly better readability when inspecting data directly.

A dedicated `ViewModels` layer (`LoginViewModel`, `RegisterViewModel`) keeps form validation separate from the domain models, avoiding over-posting and handling form-specific logic like `ConfirmPassword` cleanly.

---

## Security

- Passwords hashed with **BCrypt** (never stored in plain text)
- All POST forms protected against **CSRF** via `[ValidateAntiForgeryToken]`
- All routes requiring authentication protected with `[Authorize]`
- Database credentials excluded from version control via `.gitignore`