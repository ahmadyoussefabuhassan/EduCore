# EduCore — Education Platform Backend Core

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![Architecture](https://img.shields.io/badge/Architecture-Layered%20Clean%20Separation-0EA5E9)
![CQRS](https://img.shields.io/badge/Pattern-CQRS%20%2B%20MediatR-8B5CF6)

EduCore is a .NET 8 backend-core solution organized into Domain, Application, and Infrastructure class-library projects. The Application project contains use cases for education-platform workflows, while Infrastructure provides persistence and supporting services.

> Repository scope: the current solution contains the Domain, Application, and Infrastructure projects. No runnable API host project appears in the solution's top-level project list, so this README describes the backend core rather than claiming a ready-to-run web API.

## Architecture
- **EduCore.Domain:** domain entities and core business concepts.
- **EduCore.Application:** commands, queries, handlers, validators, and service abstractions.
- **EduCore.Infrastructure:** implementation of persistence, authentication, caching, email, and other external-service integrations.

## Implemented Workflow Areas
The Application source tree includes use cases for:
- Administrators, instructors, and students, including registration, login, profile management, and student activation.
- Categories and course management, including add, update, publish, activate, cancel, and complete workflows.
- Enrollments, attendance, sessions, certificates, payments, and wallets.
- Password recovery and reset-code verification.
- Shared command/query abstractions, validation and logging behaviors, pagination helpers, and domain-event-oriented folders.

## Technology Stack
- .NET 8 and C#
- MediatR 12
- FluentValidation
- Entity Framework Core 8 and SQL Server provider
- Redis via StackExchange.Redis
- BCrypt.Net-Next
- MailKit / MimeKit
- JWT token libraries

## Build
1. Install the .NET 8 SDK.
2. Clone the repository:
   ```bash
   git clone https://github.com/ahmadyoussefabuhassan/EduCore.git
   cd EduCore
   ```
3. Restore packages:
   ```bash
   dotnet restore EduCore.sln
   ```
4. Build the solution:
   ```bash
   dotnet build EduCore.sln
   ```

## Configuration and Security
- Configure database, JWT, email, and Redis settings only in local development configuration or environment variables.
- Never commit production connection strings, signing keys, email credentials, or passwords.
- Add an API host or presentation layer if you intend to expose these application use cases over HTTP.

---
Author: Ahmad Youssef Abu Hassan.
