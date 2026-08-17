# Vendora POS Branch Service

Branch management microservice for the Vendora POS platform. The service manages tenant branches, POS terminals, and weekly branch operating hours while enforcing tenant isolation and subscription branch limits.

## Features

- Create, retrieve, and update branches
- Activate and deactivate branches
- Assign a tenant’s main branch
- Create and manage POS terminals
- Activate and deactivate POS terminals
- Configure complete weekly operating schedules
- Update the operating hours of an individual day
- Tenant isolation using authenticated claims
- Role-based authorization
- Branch-usage synchronization with Tenant Billing
- SQL Server persistence with Entity Framework Core
- API versioning and Swagger documentation
- Structured logging with Serilog
- Integration tests using MediatR and EF Core InMemory

## Technology stack

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- MediatR
- FluentValidation
- AutoMapper
- OpenIddict validation
- Serilog
- xUnit
- FluentAssertions
- EF Core InMemory
- Docker

## Architecture

The service follows a layered architecture with CQRS-style application features.

```text
Pos-BranchService.slnx
├── Pos.BranchService.Domain
├── Pos.BranchService.Application
├── Pos.BranchService.Infrastructure.Persistence
├── Pos.BranchService.Infrastructure.Shared
├── Pos.BranchService.WebApi
└── Pos.BranchService.IntegrationTests
```

### Domain

`Pos.BranchService.Domain` contains the core business entities and constants.

Main entities:

- `Branch`
- `PosTerminal`
- `BranchOperatingHour`

Main responsibilities:

- Represent business state
- Encapsulate domain behavior
- Define branch and terminal statuses
- Remain independent of infrastructure concerns

### Application

`Pos.BranchService.Application` contains the service use cases.

It includes:

- Commands and command handlers
- Queries and query handlers
- DTOs
- FluentValidation validators
- Repository interfaces
- External service interfaces
- MediatR pipeline behavior
- AutoMapper profiles
- Result and response wrappers

Application features are organized by business area:

```text
Features
├── Branches
│   ├── Commands
│   ├── Queries
│   └── DTOS
├── PosTerminals
│   ├── Commands
│   ├── Queries
│   └── DTOS
└── BranchOperatingHours
    ├── Commands
    ├── Queries
    └── DTOS
```

### Persistence infrastructure

`Pos.BranchService.Infrastructure.Persistence` implements database access using Entity Framework Core and SQL Server.

It contains:

- `ApplicationDbContext`
- Entity configurations
- Repository implementations
- Unit of work
- EF Core migrations

The database uses the `branch` schema.

### Shared infrastructure

`Pos.BranchService.Infrastructure.Shared` contains integrations with external services.

The service currently communicates with Tenant Billing to:

- Increase branch usage when a branch is created
- Decrease branch usage when required
- Enforce the tenant’s subscription branch limit

The authenticated access token is forwarded to Tenant Billing as a bearer token.

### Web API

`Pos.BranchService.WebApi` is the HTTP entry point.

It configures:

- Controllers
- API versioning
- Authentication
- Authorization policies
- Swagger
- Serilog
- Error-handling middleware
- Dependency injection

### Integration tests

`Pos.BranchService.IntegrationTests` verifies application use cases using:

- Real MediatR handlers
- Real repositories
- Real unit of work
- EF Core InMemory database
- Fake current-user service
- Fake Tenant Billing client

The tests do not make HTTP requests. They test the integration between the application and persistence layers.

## Domain model

### Branch

A branch belongs to one tenant and contains information such as:

- English and Arabic names
- Unique branch code
- Address and city
- Phone number
- Active or inactive status
- Main-branch status
- Receipt header
- Negative-stock configuration

Only an active branch can be selected as the main branch.

A main branch cannot be deactivated until another active branch is selected as the main branch.

### POS terminal

A POS terminal belongs to a branch and tenant.

Each terminal contains:

- Name
- Unique device code
- Active or inactive status
- Last active timestamp

A terminal can only be created for an active branch.

Device codes are normalized to uppercase and must be unique within the tenant.

### Branch operating hours

A branch operating-hours record represents the schedule for one day.

Each record contains:

- Tenant ID
- Branch ID
- Day of the week
- Opening time
- Closing time
- Closed status

When a branch is closed for a day, both opening and closing times are stored as `null`.

The feature supports two write operations:

- Set the complete weekly schedule
- Update or create one specific day

Setting the weekly schedule replaces all existing operating-hour records for the branch.

Updating one day affects only the selected day.

## Authentication and authorization

The API validates access tokens using OpenIddict.

The identity-service issuer is configured through:

```text
Services:Identity:Issuer
```

The service expects authenticated users to include claims such as:

```text
tenant_id
user_type
role
```

Supported authorization policies include:

| Policy | Purpose |
|---|---|
| `TenantUserOnly` | Requires an authenticated tenant user |
| `CanViewBranches` | Allows authorized roles to view branches |
| `CanManageBranches` | Allows Tenant Owners and Admins to manage branches |
| `CanManagePosTerminals` | Allows Tenant Owners and Admins to manage terminals |
| `CanManageBranchOperatingHours` | Allows Tenant Owners and Admins to manage schedules |

Tenant data is isolated using the `tenant_id` claim. Queries and commands must only access records belonging to the authenticated tenant.

## API endpoints

The current API version is `v1`.

### Branches

Base route:

```text
/api/v1/Branches
```

| Method | Endpoint | Description |
|---|---|---|
| `POST` | `/api/v1/Branches` | Create a branch |
| `GET` | `/api/v1/Branches` | Get all branches for the current tenant |
| `GET` | `/api/v1/Branches/{branchId}` | Get a branch by ID |
| `PUT` | `/api/v1/Branches/{branchId}` | Update a branch |
| `POST` | `/api/v1/Branches/{branchId}/activate` | Activate a branch |
| `POST` | `/api/v1/Branches/{branchId}/deactivate` | Deactivate a branch |
| `POST` | `/api/v1/Branches/set-main?branchId={branchId}` | Set the main branch |

Example create request:

```json
{
  "nameAr": "فرع مدينة نصر",
  "nameEn": "Nasr City Branch",
  "address": "Abbas El Akkad Street",
  "city": "Cairo",
  "phone": "+201111111111",
  "code": "NASR-CITY",
  "isMain": false,
  "receiptHeader": "Vendora POS",
  "allowNegativeStock": false
}
```

### POS terminals

Base route:

```text
/api/v1/PosTerminals
```

| Method | Endpoint | Description |
|---|---|---|
| `POST` | `/api/v1/PosTerminals?branchId={branchId}` | Create a terminal |
| `GET` | `/api/v1/PosTerminals?branchId={branchId}` | Get branch terminals |
| `GET` | `/api/v1/PosTerminals/active?branchId={branchId}` | Get active branch terminals |
| `GET` | `/api/v1/PosTerminals/{terminalId}?branchId={branchId}` | Get a terminal by ID |
| `PUT` | `/api/v1/PosTerminals?branchId={branchId}&terminalId={terminalId}` | Update a terminal |
| `POST` | `/api/v1/PosTerminals/activate?branchId={branchId}&terminalId={terminalId}` | Activate a terminal |
| `POST` | `/api/v1/PosTerminals/deactivate?branchId={branchId}&terminalId={terminalId}` | Deactivate a terminal |

Example create request:

```json
{
  "name": "Front Desk Terminal",
  "deviceCode": "POS-001"
}
```

### Branch operating hours

Base route:

```text
/api/v1/BranchOperatingHours
```

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/v1/BranchOperatingHours?branchId={branchId}` | Get the branch schedule |
| `PUT` | `/api/v1/BranchOperatingHours?branchId={branchId}` | Replace the weekly schedule |
| `PUT` | `/api/v1/BranchOperatingHours/{dayOfWeek}?branchId={branchId}` | Update one day |

Example weekly schedule request:

```json
{
  "operatingHours": [
    {
      "dayOfWeek": 1,
      "openTime": "09:00:00",
      "closeTime": "17:00:00",
      "isClosed": false
    },
    {
      "dayOfWeek": 2,
      "openTime": "09:00:00",
      "closeTime": "17:00:00",
      "isClosed": false
    },
    {
      "dayOfWeek": 5,
      "openTime": null,
      "closeTime": null,
      "isClosed": true
    }
  ]
}
```

`DayOfWeek` uses the standard .NET numeric values:

| Value | Day |
|---:|---|
| `0` | Sunday |
| `1` | Monday |
| `2` | Tuesday |
| `3` | Wednesday |
| `4` | Thursday |
| `5` | Friday |
| `6` | Saturday |

Example single-day update:

```json
{
  "openTime": "10:00:00",
  "closeTime": "18:00:00",
  "isClosed": false
}
```

## Prerequisites

Install the following before running the service:

- .NET 10 SDK
- SQL Server
- Git
- Docker, optional
- Running Identity Service
- Running Tenant Billing Service

Verify the .NET installation:

```bash
dotnet --version
```

## Getting started

Clone the repository:

```bash
git clone https://github.com/Ahmed-Hosny810/Vendora-Pos-Branch-Service.git
cd Vendora-Pos-Branch-Service
```

Restore dependencies:

```bash
dotnet restore Pos-BranchService.slnx
```

Build the solution:

```bash
dotnet build Pos-BranchService.slnx
```

## Configuration

The service requires:

- SQL Server connection string
- Tenant Billing base URL
- Identity Service issuer URL

For local development, configure user secrets from the Web API directory:

```bash
cd Pos.BranchService.WebApi
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=VendoraBranchDb;Trusted_Connection=True;TrustServerCertificate=True"
dotnet user-secrets set "Services:TenantBilling:BaseUrl" "https://localhost:7106"
dotnet user-secrets set "Services:Identity:Issuer" "https://localhost:7083/"
```

Alternatively, use environment variables:

```text
ConnectionStrings__DefaultConnection
Services__TenantBilling__BaseUrl
Services__Identity__Issuer
```

Example PowerShell configuration:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=localhost;Database=VendoraBranchDb;Trusted_Connection=True;TrustServerCertificate=True"
$env:Services__TenantBilling__BaseUrl = "https://localhost:7106"
$env:Services__Identity__Issuer = "https://localhost:7083/"
```

Do not commit production credentials or connection strings to source control.

## Database migrations

Apply existing migrations:

```bash
dotnet ef database update \
  --project Pos.BranchService.Infrastructure.Persistence \
  --startup-project Pos.BranchService.WebApi
```

Create a new migration:

```bash
dotnet ef migrations add MigrationName \
  --project Pos.BranchService.Infrastructure.Persistence \
  --startup-project Pos.BranchService.WebApi \
  --output-dir Migrations
```

Remove the most recent unapplied migration:

```bash
dotnet ef migrations remove \
  --project Pos.BranchService.Infrastructure.Persistence \
  --startup-project Pos.BranchService.WebApi
```

## Running locally

Run the Web API:

```bash
dotnet run --project Pos.BranchService.WebApi
```

Default development URLs:

```text
https://localhost:7057
http://localhost:5087
```

Swagger is available in the Development environment:

```text
https://localhost:7057/swagger
```

## Running with Docker

Build the image from the repository root:

```bash
docker build \
  -f Pos.BranchService.WebApi/Dockerfile \
  -t vendora-branch-service .
```

Run the container:

```bash
docker run --rm \
  -p 8080:8080 \
  -e ASPNETCORE_ENVIRONMENT=Production \
  -e ConnectionStrings__DefaultConnection="Server=host.docker.internal;Database=VendoraBranchDb;User Id=sa;Password=YourStrongPassword;TrustServerCertificate=True" \
  -e Services__TenantBilling__BaseUrl="https://host.docker.internal:7106" \
  -e Services__Identity__Issuer="https://host.docker.internal:7083/" \
  vendora-branch-service
```

The Docker image exposes:

```text
8080 HTTP
8081 HTTPS
```

Use secure secret management instead of plain environment-variable values in production deployments.

## Running tests

Run all tests:

```bash
dotnet test Pos-BranchService.slnx
```

Run only the integration-test project:

```bash
dotnet test Pos.BranchService.IntegrationTests
```

Run tests with detailed output:

```bash
dotnet test Pos.BranchService.IntegrationTests \
  --logger "console;verbosity=detailed"
```

Collect code coverage:

```bash
dotnet test Pos.BranchService.IntegrationTests \
  --collect:"XPlat Code Coverage"
```

## Integration-test structure

```text
Pos.BranchService.IntegrationTests
├── Fakes
│   ├── FakeCurrentUserService.cs
│   └── FakeTenantBillingClient.cs
├── Tests
│   ├── BranchTests.cs
│   ├── PosTerminalTests.cs
│   └── BranchOperatingHoursTests.cs
├── TestDataFactory.cs
├── TestFixture.cs
└── Pos.BranchService.IntegrationTests.csproj
```

`TestFixture` registers the real:

- MediatR handlers
- Repository implementations
- Unit of work
- EF Core context

It replaces external dependencies with controlled fakes.

`TestDataFactory` creates valid domain entities and reduces repeated test setup.

Tests follow the Arrange, Act, Assert pattern:

```csharp
[Fact]
public async Task CreateBranch_WhenRequestIsValid_ShouldCreateActiveBranch()
{
    // Arrange
    var command = new CreateBranchCommand
    {
        NameEn = "Nasr City Branch",
        Code = "NASR-CITY"
    };

    // Act
    var result = await _fixture.Mediator.Send(command);

    // Assert
    result.IsSuccess.Should().BeTrue();
}
```

## Tenant Billing integration

Branch creation uses Tenant Billing to increase the tenant’s branch usage before persisting the branch.

```text
Create branch request
        ↓
Validate tenant claim
        ↓
Check duplicate branch code
        ↓
Request usage increase from Tenant Billing
        ↓
Create and save branch
```

If Tenant Billing rejects the increase, the branch is not created.

The client calls:

```text
POST /api/v1/tenants/usage/increase-branch
POST /api/v1/tenants/usage/decrease-branch
```

The current access token is forwarded in the `Authorization` header.

## Logging

Serilog writes logs to:

- Console
- Daily rolling files

The configured service name is:

```text
Pos-BranchService
```

File logs are retained for 30 days.

For production deployments, consider sending structured logs to a centralized logging platform.

## Error handling

`ErrorHandlerMiddleware` provides centralized exception handling.

Application handlers return `Result` or `Result<T>` objects to represent expected business failures without throwing exceptions.

Typical API responses use the following shape:

```json
{
  "succeeded": true,
  "message": "Branch created successfully.",
  "errors": null,
  "data": "00000000-0000-0000-0000-000000000000"
}
```

A failed response follows the same structure:

```json
{
  "succeeded": false,
  "message": "Branch code already exists.",
  "errors": null,
  "data": null
}
```

## Development guidelines

When adding a feature:

1. Add or update the domain model when necessary.
2. Add the command or query under the appropriate application feature.
3. Add a FluentValidation validator.
4. Add repository operations through an application interface.
5. Implement persistence logic in the infrastructure project.
6. Expose the operation through a versioned controller.
7. Apply the appropriate authorization policy.
8. Add integration tests for success and failure cases.
9. Verify tenant isolation.
10. Update this README when the API changes.

Recommended test naming convention:

```text
Action_WhenCondition_ShouldExpectedResult
```

Examples:

```text
CreateBranch_WhenRequestIsValid_ShouldCreateActiveBranch
CreateBranch_WhenCodeAlreadyExists_ShouldFail
DeactivateBranch_WhenBranchIsMain_ShouldFail
```

## Security considerations

- Never trust tenant IDs supplied in request bodies.
- Resolve the tenant from authenticated claims.
- Filter every tenant-owned query by `TenantId`.
- Validate branch ownership before updating related terminals or schedules.
- Forward access tokens only to trusted internal services.
- Keep connection strings and secrets outside source control.
- Use HTTPS between services.
- Apply least-privilege authorization policies.
- Avoid logging access tokens or sensitive user information.

## Repository

[Vendora POS Branch Service](https://github.com/Ahmed-Hosny810/Vendora-Pos-Branch-Service)
