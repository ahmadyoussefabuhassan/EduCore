# EduCore — Education Platform Backend Core

EduCore is a .NET 8 solution containing three class-library projects: Domain, Application and Infrastructure. It is a reusable backend core for education workflows; it does not currently contain an ASP.NET Core API host project in the solution.

## Responsibilities
- **Domain:** entities, domain abstractions, errors, results, repositories and business concepts.
- **Application:** commands, queries, handlers, validators and use cases for administrators, super administrators, instructors, students, categories, courses, attendance, enrollments, sessions, certificates, payments, wallets and password recovery.
- **Infrastructure:** implementations for persistence and external integrations such as JWT, OTP, refresh tokens, caching, email and password hashing.

## Technology
- .NET 8, C#
- MediatR and FluentValidation
- Entity Framework Core and SQL Server
- Redis (StackExchange.Redis)
- MailKit / MimeKit
- JWT and BCrypt.Net-Next

## Build
### Requirements
- .NET 8 SDK
- Visual Studio 2022 or .NET CLI

### Steps
1. Clone:
   ```bash
   git clone https://github.com/ahmadyoussefabuhassan/EduCore.git
   cd EduCore
   ```
2. Restore and build:
   ```bash
   dotnet restore EduCore.sln
   dotnet build EduCore.sln
   ```

## Running the project
This repository contains class libraries only, not a runnable web host or executable. After building, reference the Application and Infrastructure projects from an API or worker host, register their dependency injection modules, and supply the required database, JWT, Redis and email configuration.

---

Maintainer: Ahmad Youssef Abu Hassan.
