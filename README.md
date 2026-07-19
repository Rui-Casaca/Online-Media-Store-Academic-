# MyMEDIA

A full-stack media marketplace built on **.NET 8**, **ASP.NET Core** and **Blazor** — a single REST API consumed by three different front-ends (Blazor Server web app, Blazor Server back-office, and a .NET MAUI Blazor Hybrid app) that share the same UI component libraries.

Customers browse a catalog of media products (movies, series, music, books, games...), manage a cart and favorites, and place orders. Suppliers manage their own product catalog and view their sales. Employees and administrators run the back-office: approving new suppliers/employees, managing categories, delivery methods and orders.

> Originally built as a academic project (ISEC — Instituto Superior de Engenharia de Coimbra, Web Programming course). Domain text (entity names, validation messages, UI copy) is in Portuguese; this document and the codebase's technical naming (namespaces, folders) are in English.

## Table of Contents

- [Key Features](#key-features)
- [Tech Stack](#tech-stack)
- [Solution Structure](#solution-structure)
- [Architecture](#architecture)
  - [Project Dependency Graph](#project-dependency-graph)
  - [Backend Architecture](#backend-architecture)
  - [Domain Model](#domain-model)
  - [Authentication, Roles & Approval Workflow](#authentication-roles--approval-workflow)
  - [API Overview](#api-overview)
- [Requirements](#requirements)
- [Getting Started](#getting-started)
  - [1. Clone & Restore](#1-clone--restore)
  - [2. Configure Secrets](#2-configure-secrets)
  - [3. Create & Seed the Database](#3-create--seed-the-database)
  - [4. Run the Applications](#4-run-the-applications)
  - [5. Demo Credentials](#5-demo-credentials)
- [Configuration Reference](#configuration-reference)
- [Troubleshooting](#troubleshooting)
- [Known Limitations & Design Trade-offs](#known-limitations--design-trade-offs)
- [Possible Improvements](#possible-improvements)
- [License](#license)

## Key Features

**Storefront (client-facing)**
- Product catalog with categories/subcategories, carousels, and "listing-only" (non-purchasable/showcase) products
- Shopping cart and favorites, both server-persisted per account
- Checkout flow with order history, payment confirmation and cancellation (with automatic restock)
- Client and supplier self-registration, gated behind a staff-approval workflow

**Supplier tools**
- Manage own product catalog (create/edit/delete, stock, pricing, promotions)
- Sales dashboard built from historical order line items

**Back-office (Admin)**
- CRUD management for categories, products, delivery methods
- Grid-based management for clients, suppliers, employees and orders, backed by `QuickGrid`
- Role-based approval flows: promote a pending employee, activate a pending supplier

**Platform**
- JWT-based authentication (usable both as a bearer header and as an HttpOnly cookie), backing a Swagger-documented REST API
- Server-computed pricing (platform fee % + VAT) — never trusted from the client
- Shared Blazor UI components reused identically across a server web app and a native/desktop MAUI Hybrid app

## Tech Stack

| Layer | Technology |
|---|---|
| Runtime | .NET 8 |
| Backend API | ASP.NET Core Web API, JWT Bearer authentication, Swagger / Swashbuckle |
| Back-office | Blazor Server, ASP.NET Core Identity (cookie auth), `QuickGrid` |
| Web front-end | Blazor Server |
| Native/desktop front-end | .NET MAUI Blazor Hybrid |
| Shared UI | Razor Class Libraries (RCL) |
| Data access | Entity Framework Core 8 (Code First + Migrations) |
| Database | SQL Server (LocalDB for local development) |
| Auth store | ASP.NET Core Identity (`IdentityUser`-derived `ApplicationUser`) |

## Solution Structure

| Project | Type | Purpose |
|---|---|---|
| `MyMedia.Api` | ASP.NET Core Web API | REST backend: auth, catalog, cart, favorites, orders, sales. Owns the EF Core model used by the storefront. |
| `MyMedia.Admin` | Blazor Server | Back-office app. Owns the EF Core Migrations and seeds the database (roles, admin account, demo catalog) on startup. |
| `MyMedia.Web` | Blazor Server | Public storefront web app, consumes `MyMedia.Api` over HTTP. |
| `MyMedia.Hybrid` | .NET MAUI Blazor Hybrid | Native/desktop storefront app, reuses the same Razor components as `MyMedia.Web`. |
| `MyMedia.Rcl.ApiClient` | Razor Class Library | Typed HTTP client for `MyMedia.Api` (`ApiService`), DTOs, session/local-storage helpers. No project references — the base layer. |
| `MyMedia.Rcl.Common` | Razor Class Library | Shared storefront UI: layout/shell, navigation, filters, and all client/supplier-facing pages (login, register, cart, orders, favorites, product/sales management). |
| `MyMedia.Rcl.Products` | Razor Class Library | Product browsing components (category/product carousels). |

## Architecture

### Project Dependency Graph

```mermaid
graph LR
    ApiClient["MyMedia.Rcl.ApiClient<br/>(DTOs, ApiService, session)"]
    Products["MyMedia.Rcl.Products<br/>(carousels)"]
    Common["MyMedia.Rcl.Common<br/>(pages, layout, filters)"]
    Web["MyMedia.Web<br/>(Blazor Server)"]
    Hybrid["MyMedia.Hybrid<br/>(.NET MAUI Blazor Hybrid)"]
    Api["MyMedia.Api<br/>(ASP.NET Core Web API)"]
    Admin["MyMedia.Admin<br/>(Blazor Server back-office)"]
    DB[(SQL Server)]

    Products --> ApiClient
    Common --> ApiClient
    Common --> Products
    Web --> Common
    Web --> Products
    Hybrid --> Common
    Hybrid --> Products

    Web -. HTTP/JWT .-> Api
    Hybrid -. HTTP/JWT .-> Api
    Api --> DB
    Admin --> DB
```

`MyMedia.Admin` is intentionally self-contained: it does not reference any RCL and does not call the API — it talks to the database directly through its own EF Core model, and owns the schema migrations (see [Known Limitations](#known-limitations--design-trade-offs) for why `Api` and `Admin` each keep their own copy of the EF Core model).

### Backend Architecture

`MyMedia.Api` follows a fairly standard layered structure:

- **Controllers** (`Controllers/`) — one per aggregate (`Auth`, `Utilizadores`, `Produtos`, `Categorias`, `Carrinhos`, `Encomendas`, `Favoritos`, `Vendas`), routed under `api/[controller]`.
- **DTOs** (`DTO/`) — split by intent: `Requests` (inbound payloads), `Responses` (e.g. token responses), `Shared` (bidirectional, e.g. `ProdutoDTO`), `Views` (read-only projections, e.g. order line history).
- **Repositories** (`Repositories/Interfaces` / `Implementations`) — one repository per aggregate root, registered in DI.
- **Data** (`Data/`) — `ApplicationDbContext` (EF Core `IdentityDbContext<ApplicationUser>`), `Entities/`, `Enums/`, `Helpers/` (role & status constants).

Pricing is always computed server-side: `PrecoFinal = PrecoBase × (1 + PercentagemPlataforma / 100) × 1.23` (23% VAT), so a client can never influence the final price.

### Domain Model

| Entity | Purpose |
|---|---|
| `Produto` | A media product for sale/rent: price, stock, platform fee, flags for promotions/best-sellers/rental/listing-only, linked to a `Categoria`, `ModoEntrega` and a `Fornecedor` (supplier). |
| `Categoria` | Product category, supports a self-referencing parent/subcategory tree. |
| `ModoEntrega` | Delivery method (e.g. postal, in-store pickup, digital download). |
| `CarrinhoCompras` | One cart line (client + product + quantity). |
| `Favorito` | A client's favorited product. |
| `Encomenda` | An order: delivery address, status, payment flags, owning client, delivery method. |
| `EncomendaItem` | An order line — snapshots the product name/category/price *at order time*, so historical orders stay accurate even if the product is later edited or removed. |

There is no separate `Cliente`/`Fornecedor` table — both are just `ApplicationUser` rows differentiated by a `Tipo` (`UserType.Cliente` / `UserType.Fornecedor`) plus ASP.NET Identity role membership. `ApplicationUser` also carries Portuguese-specific validation: mobile numbers (`^9\d{8}$`), postal codes (`^\d{4}-\d{3}$`), and a custom `[validarNIF]` attribute implementing the real Portuguese tax-ID (NIF) checksum algorithm.

### Authentication, Roles & Approval Workflow

Five roles exist: `Administrador`, `Funcionario`, `FuncionarioPendente`, `Fornecedor`, `Cliente`. Every self-registered account starts in a `Pendente` state and must be activated by staff before it can log in — the same pattern is used for both suppliers and employees:

```mermaid
stateDiagram-v2
    [*] --> Pendente: self-register (Cliente / Fornecedor)<br/>or sign up in Admin (Funcionario)
    Pendente --> Activo: Admin/Funcionario approves
    Activo --> Inactivo: Admin disables account
    Inactivo --> Activo: Admin re-enables
    Pendente --> [*]: rejected / deleted
```

- **Cliente / Fornecedor** — created via `POST /api/Auth/register(-cliente|-fornecedor)`. Login (`/api/Auth/login`, `/api/Auth/login-fornecedor`) rejects the wrong account `Tipo` and requires `Estado == Activo`. Suppliers are activated by an Administrador/Funcionario from the Admin back-office (`/utilizador/gereFornecedores`).
- **Funcionario** — self-registers *inside the Admin app itself* (the standard ASP.NET Identity scaffolded register page), starting in role `FuncionarioPendente`. Only an `Administrador` can promote them to `Funcionario` (`/utilizador/gereUtilizadores`).
- **Administrador** — seeded on first run (see [Demo Credentials](#5-demo-credentials)); not self-registrable.

JWT tokens (HMAC-SHA256, 8h expiry) are issued on login and returned both in the response body and as an `HttpOnly`/`Secure`/`SameSite=Lax` cookie (`MyMedia.AccessToken`), so the same auth scheme works for header-based clients (MAUI Hybrid) and cookie-based browser sessions (Web) alike — `Program.cs` wires a `JwtBearerEvents.OnMessageReceived` fallback that reads the cookie when no `Authorization` header is present.

### API Overview

All routes are under `api/[controller]` and JWT-protected unless noted `AllowAnonymous`.

| Controller | Endpoints | Notes |
|---|---|---|
| `Auth` | `POST /register`, `/register-cliente`, `/register-fornecedor`, `/login`, `/login-fornecedor`, `/logout` | All anonymous. Issues the JWT + auth cookie. |
| `Utilizadores` | `GET /me`, `PUT /me`, `GET /{id}/estado` | Own-profile management. |
| `Produtos` | `GET /cliente`, `GET /cliente/listagens` *(anonymous)*, `GET /{id}` *(anonymous)*, `GET /meus`, `POST /`, `PUT /{id}`, `DELETE /{id}` | Write endpoints require role `Fornecedor` + an `Activo` account; delete is blocked once a product has been ordered. |
| `Categorias` | `GET /` *(anonymous)* | Flat category list, ordered. |
| `Carrinhos` | `GET /`, `POST /`, `DELETE /{produtoId}`, `PUT /{produtoId}/quantidade`, `DELETE /limpar` | Role `Cliente`. |
| `Encomendas` | `GET /`, `POST /`, `POST /{id}/pagar`, `POST /{id}/cancelar` | Role `Cliente`. Creating an order decrements stock and snapshots prices; cancelling restocks. |
| `Favoritos` | `GET /`, `POST /{produtoId}`, `DELETE /{produtoId}` | Role `Cliente`. |
| `Vendas` | `GET /meus` | Role `Fornecedor`. Sales history derived from order line items. |

Full interactive documentation is available via Swagger UI at `/swagger` when running `MyMedia.Api` in Development.

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server LocalDB (installed with Visual Studio's *ASP.NET and web development* workload) or any reachable SQL Server instance
- To build/run `MyMedia.Hybrid`: the [.NET MAUI workload](https://learn.microsoft.com/dotnet/maui/get-started/installation) (`dotnet workload install maui`) — not required for the API, Admin or Web projects
- An IDE such as Visual Studio 2022 (17.8+) or JetBrains Rider; VS Code works for the non-MAUI projects

## Getting Started

### 1. Clone & Restore

```bash
git clone <repository-url>
cd MyMEDIA
dotnet restore
```

### 2. Configure Secrets

Every checked-in `appsettings.json` ships with **local-development-only placeholder values** (a non-secret JWT signing key, `localhost` issuer/audience). They work out of the box for running the solution locally, but you should override them for anything beyond a local demo, using [.NET user-secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets):

```bash
cd MyMedia.Api
dotnet user-secrets set "JWT:Key" "<a long random string>"

cd ../MyMedia.Admin
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your connection string>"
```

Both `MyMedia.Api` and `MyMedia.Admin` **must point at the same database** — they each define their own `ApplicationDbContext`/`ApplicationUser` against the same schema (see [Known Limitations](#known-limitations--design-trade-offs)).

### 3. Create & Seed the Database

`MyMedia.Admin` owns the EF Core Migrations and applies them automatically on startup — it also seeds the Identity roles, a demo admin account, a demo supplier account, and a small demo catalog (categories, delivery methods, products) so the storefront isn't empty on first run. Simply running the Admin project once is enough to provision everything:

```bash
cd MyMedia.Admin
dotnet run
```

Alternatively, to only create/update the schema without running the app:

```bash
cd MyMedia.Admin
dotnet ef database update
```

### 4. Run the Applications

Run each project in its own terminal (or configure multiple startup projects in Visual Studio):

```bash
cd MyMedia.Api && dotnet run      # https://localhost:7145 — Swagger at /swagger
cd MyMedia.Admin && dotnet run    # https://localhost:7170 — back-office
cd MyMedia.Web && dotnet run      # https://localhost:7146 — storefront
```

`MyMedia.Web` expects the API at `https://localhost:7145/` (see [Configuration Reference](#configuration-reference) to change this). `MyMedia.Hybrid` requires the MAUI workload and is launched from Visual Studio (or `dotnet build -t:Run -f net8.0-windows10.0.19041.0`) as a Windows app; it targets `https://10.0.2.2:7145` on the Android emulator and `https://localhost:7145` otherwise.

### 5. Demo Credentials

Seeded automatically by `MyMedia.Admin` on first run — **local development only, do not reuse in any real deployment**:

| Role | Email | Password |
|---|---|---|
| Administrador | `localhost@isec.pt` | `Admin.25` |
| Fornecedor (supplier) | `fornecedor.demo@mymedia.pt` | `Fornecedor.25` |

## Configuration Reference

| Setting | Location | Purpose |
|---|---|---|
| `ConnectionStrings:DefaultConnection` | `appsettings.json` (Api, Admin) | SQL Server connection string. Must be identical across both apps. |
| `JWT:Key` / `JWT:Issuer` / `JWT:Audience` | `appsettings.json` (Api) | JWT signing key and validation parameters. Override via user-secrets/environment variables for anything beyond local demo use. |
| `MyMedia.Rcl.ApiClient.Services.Core.AppConfig.BaseUrl` | `MyMedia.Rcl.ApiClient/Services/Core/AppConfig.cs` | Default API base URL used by `ApiService` when the host app doesn't override the `HttpClient.BaseAddress`. |
| `MyMedia.Web` API base address | `MyMedia.Web/Program.cs` (`AddHttpClient<IApiService, ApiService>`) | Overrides `AppConfig.BaseUrl` for the Web app specifically. |
| `MyMedia.Hybrid` API base address | `MyMedia.Hybrid/MauiProgram.cs` | Platform-aware API base address (emulator vs. local). |

## Troubleshooting

**"Connection string 'DefaultConnection' not found" on startup**
The connection string is required and has no fallback. Confirm `appsettings.json` (or a user-secret/environment override) defines `ConnectionStrings:DefaultConnection` for the project you're running.

**Login fails with a valid password**
Check the account's `Estado` — self-registered clients/suppliers start `Pendente` and cannot log in until an Administrador/Funcionario activates them from the Admin back-office. Use the seeded demo Administrador or Fornecedor accounts to sign in immediately (see [Demo Credentials](#5-demo-credentials)).

**`MyMedia.Web`/`MyMedia.Hybrid` can't reach the API**
Confirm `MyMedia.Api` is running and listening on the URL configured in `AppConfig.BaseUrl` (or the overriding `HttpClient.BaseAddress`) — by default `https://localhost:7145/`. If you change the API's port in `MyMedia.Api/Properties/launchSettings.json`, update the base address in the consuming app(s) to match.

**`dotnet build MyMEDIA.sln` fails with `NETSDK1147: ... maui-tizen`**
`MyMedia.Hybrid` requires the .NET MAUI workload. Either install it (`dotnet workload install maui`) or build/run the other projects individually (`dotnet build MyMedia.Api`, etc.) — they don't depend on MAUI.

**Schema changes aren't reflected in the database**
`MyMedia.Admin` applies pending migrations automatically on startup. If you've edited an entity, add a new migration first: `cd MyMedia.Admin && dotnet ef migrations add <Name>`, then run the app (or `dotnet ef database update`) again.

**LocalDB isn't available / you don't use SQL Server LocalDB**
Point `ConnectionStrings:DefaultConnection` (in both Api and Admin, via `appsettings.json` or user-secrets) at any reachable SQL Server instance — a full SQL Server install, a Docker container, or a hosted instance all work, EF Core Migrations don't require LocalDB specifically.

## Known Limitations & Design Trade-offs

Being upfront about the rough edges rather than hiding them:

- **Duplicated Identity model** — `MyMedia.Api` and `MyMedia.Admin` each define their own `ApplicationDbContext`/`ApplicationUser`/enum types rather than sharing a common data-access assembly. They must point at the same database and happen to model the same schema, but nothing enforces that at compile time. A shared class library for the data layer would remove this duplication.
- **Repository pattern is partially unused** — `MyMedia.Api/Repositories` defines a repository per aggregate and registers them in DI, but most controllers query `ApplicationDbContext` directly instead of going through them.
- **Legacy CORS configuration** — `MyMedia.Api`'s CORS policy whitelists ports (`7170`, `5173`) that don't match `MyMedia.Web`'s current dev port. This is currently harmless because `MyMedia.Web` and `MyMedia.Hybrid` are Blazor **Server**/**Hybrid** apps making their HTTP calls server-side/natively (not subject to browser CORS), but the policy would need updating if a browser-side (WebAssembly) client were added.
- **Mixed DTO discipline** — most endpoints map entities to dedicated DTOs, but `Carrinhos`/`Favoritos` return EF entities directly (with `[JsonIgnore]` on navigation properties to avoid cycles).
- **`MyMedia.Hybrid` only targets Windows** — Android/iOS/MacCatalyst/Tizen platform folders are scaffolded but not enabled in the active `TargetFrameworks`.

## Possible Improvements

- Extract a shared `MyMedia.Domain`/`MyMedia.Data` library so `Api` and `Admin` consume one EF Core model instead of two.
- Finish routing controller logic through the existing repository interfaces for a consistent data-access layer.
- Add automated tests (unit tests for pricing/stock logic, integration tests for the auth/approval workflow).
- Enable the remaining MAUI target frameworks (Android/iOS) if cross-platform mobile support is desired.

## License

Licensed under the [MIT License](LICENSE).
