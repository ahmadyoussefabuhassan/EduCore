# EduCore — Education Platform Backend Core

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet)
![CQRS](https://img.shields.io/badge/Pattern-CQRS%20%2B%20MediatR-0284C7?style=for-the-badge)
![Data](https://img.shields.io/badge/Data-EF%20Core%20%7C%20Redis-0F766E?style=for-the-badge)

EduCore is a reusable **.NET 8 backend core** for education workflows. The solution contains Domain, Application and Infrastructure class libraries. It currently does **not** include an ASP.NET Core API host or executable application, so it is built as a foundation to be consumed by a host project.

## 📌 Table of Contents
- [Overview](#-overview)
- [Architecture](#-architecture)
- [Capabilities](#-capabilities)
- [Technology Stack](#-technology-stack)
- [Build](#-build)
- [Integration Notes](#-integration-notes)

## 🏛️ Architecture

| Project | Responsibility |
|---|---|
| **EduCore.Domain** | Entities, domain abstractions, errors, result types, repository contracts and business concepts. |
| **EduCore.Application** | Commands, queries, handlers, validators, service abstractions and use cases. |
| **EduCore.Infrastructure** | Implementations for persistence, authentication, OTP, refresh tokens, cache, email and password hashing. |

**Dependency direction:** Host / API → Application → Domain. Infrastructure implements application and domain abstractions.

## ✨ Capabilities Found in the Application Layer

| Module | Examples |
|---|---|
| Administration | Admin and super-admin login, registration and profile operations. |
| Instructors | Registration, login, profile updates and queries. |
| Students | Registration, login, profile operations and activation state. |
| Courses | Add, update details, update price and date range, publish, activate, cancel and complete. |
| Categories | Add, update, delete, list and retrieve. |
| Education Operations | Attendance, enrollments, sessions and certificates. |
| Finance | Payments and wallets. |
| Account Security | Forgot-password, reset-code verification and password changes. |

## 🧰 Technology Stack

| Category | Technology |
|---|---|
| Runtime | .NET 8, C# |
| Mediator | MediatR 12 |
| Validation | FluentValidation |
| ORM | Entity Framework Core 8 |
| Database Provider | SQL Server |
| Cache | Redis via StackExchange.Redis |
| Email | MailKit, MimeKit |
| Password Hashing | BCrypt.Net-Next |
| Authentication Libraries | JWT / Microsoft IdentityModel |

## 🚀 Build

### Prerequisites
- .NET 8 SDK
- Visual Studio 2022 or .NET CLI

### Clone and Build

~~~bash
git clone https://github.com/ahmadyoussefabuhassan/EduCore.git
cd EduCore
dotnet restore EduCore.sln
dotnet build EduCore.sln
~~~

A successful build validates the class libraries; it does not start a web server.

## 🔌 Integration Notes

To use EduCore in an executable application:
1. Create or connect an API / worker host project.
2. Reference the Application, Domain and Infrastructure projects.
3. Register the dependency-injection modules provided by the libraries.
4. Supply SQL Server, Redis, JWT, email and other required configuration through secure configuration providers.
5. Add controllers / endpoints and host-specific authentication and authorization policies.
6. Add integration tests for persistence, identity, caching and messaging behavior.

## 🔐 Configuration and Security

Never commit database credentials, JWT signing keys, SMTP passwords, OTP secrets or Redis credentials. Use environment variables, user-secrets or a dedicated secret manager.

---

**Maintainer:** Ahmad Youssef Abu Hassan
