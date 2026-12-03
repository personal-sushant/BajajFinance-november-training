# Bajaj Corporate

Bajaj Corporate is a .NET 10 solution for the Corporate Events application. It includes an ASP.NET Core API and a YARP reverse proxy, organized using domain, application, infrastructure, and data-access projects.

## Projects

- `Bajaj.Corporate.Events.Api` - ASP.NET Core Events API with API versioning, Swagger, JWT authentication, and CORS.
- `Bajaj.Corporate.Events.Domain` - Domain models and business abstractions.
- `Bajaj.Corporate.Events.Application` - Application services and use cases.
- `Bajaj.Corporate.Events.Infrastructure` - Infrastructure service registrations and integrations.
- `Bajaj.Corporate.Events.Dal` - Entity Framework Core data-access layer.
- `Bajaj.Reverse.Proxy` - YARP reverse proxy for routing requests to backend services.

## Prerequisites

- Visual Studio 2026 or .NET 10 SDK
- Access to any external services or database configured by the application

## Getting started

1. Clone the repository and open `Bajaj.Corporate.slnx` in Visual Studio.
2. Restore dependencies:

   ```powershell
   dotnet restore .\Bajaj.Corporate.slnx
   ```

3. Configure local settings. Store development-only secrets such as `BajajJwt:Secret` with User Secrets or environment variables rather than committing them to source control.
4. Build the solution:

   ```powershell
   dotnet build .\Bajaj.Corporate.slnx
   ```

5. Run the API:

   ```powershell
   dotnet run --project .\Bajaj.Corporate.Events.Api
   ```

   The default development URLs are `https://localhost:7053` and `http://localhost:5168`.

6. Run the reverse proxy separately when required:

   ```powershell
   dotnet run --project .\Bajaj.Reverse.Proxy
   ```

   Its default development URLs are `https://localhost:7052` and `http://localhost:5169`.

## API documentation

When the API is running, Swagger is available at:

- `https://localhost:7053/swagger/index.html`
- `http://localhost:5168/swagger/index.html`

The API exposes versioned Swagger documents for v1 and v2.

## Configuration and security

- Environment-specific configuration belongs in `appsettings.Development.json` or local User Secrets.
- Do not commit credentials, JWT signing keys, connection strings, certificates, or generated build output.
- Replace any sample or previously exposed secrets before deploying outside a local development environment.
