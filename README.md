# Enterprise Service Request Management System (ESRMS)

ESRMS is an ASP.NET Core MVC application for recording, assigning, and tracking internal service requests. It includes role and permission based access control, a Tailwind CSS interface, and SQLite persistence.

## Features

- Create service requests and track their status.
- Assign requests to support officers.
- Add optional comments with assignment or status updates; comments are shown in the request conversation.
- Restrict request visibility to the requester, an administrator, and the assigned officer.
- Browse requests with paging, filters, and search.
- View administrator analytics for active people by department, requests by category and requester department, and monthly request volume.
- Manage users, roles, departments, and request categories according to the signed-in user's permissions.
- Seed roles and role permissions at startup, and optionally seed the first administrator from configuration.
- Apply Entity Framework Core migrations automatically at startup.

## Technology

- .NET 10 / ASP.NET Core MVC and ASP.NET Core Identity
- Entity Framework Core 10 with SQLite
- Tailwind CSS 4, built with Node.js and npm
- xUnit and Moq for automated tests
- Docker for containerized deployment

## Repository layout

```text
.
├── Dockerfile
├── .dockerignore
├── ESRMS.sln                    Visual Studio solution (web app + tests)
├── ESRMS.Tests/                 Separate xUnit test project
│   ├── ESRMS.Tests.csproj
│   ├── Authorization/
│   ├── Controllers/
│   ├── Domain/
│   ├── Exceptions/
│   ├── Paging/
│   ├── Repositories/
│   ├── Services/
│   └── Validation/
└── Enterprise Service Request Management System (ESRMS)/
    ├── Enterprise Service Request Management System (ESRMS).csproj
    ├── Authorization/      Permission policies and handlers
    ├── Controllers/        MVC controllers
    ├── Models/             Entities, DTOs, view models, and paging models
    ├── Persistence/        EF Core context, migrations, and seeders
    ├── Repository/         Repository interfaces and implementations
    ├── Services/           Application services and interfaces
    ├── Views/              Razor views
    ├── Styles/             Tailwind CSS input
    └── wwwroot/            Static assets and generated CSS
```

## Requirements

For local development, install:

- .NET 10 SDK
- Node.js 22 (includes npm)
- Git

Docker is only required for building or running the container locally. A Render deployment builds the image from the repository's Dockerfile.

## Run locally

Clone the repository and enter the web application directory:

```powershell
git clone https://github.com/Oluwatadel/Enterprise-Service-Request-Management-ESRM-.git
cd "Enterprise-Service-Request-Management-ESRM-"
cd "Enterprise Service Request Management System (ESRMS)"
```

Configure the bootstrap administrator using .NET user secrets. Replace the sample values locally; do not commit a real password.

```powershell
dotnet user-secrets set "AuthorizationSeed:Administrator:Email" "admin@example.org"
dotnet user-secrets set "AuthorizationSeed:Administrator:Password" "REPLACE_WITH_A_UNIQUE_PASSWORD"
dotnet user-secrets set "AuthorizationSeed:Administrator:FirstName" "System"
dotnet user-secrets set "AuthorizationSeed:Administrator:LastName" "Administrator"
```

The `AuthorizationSeed:Administrator:Department` setting is optional; it defaults to `Administration`.

Install the frontend dependencies, build Tailwind CSS, and start the web application:

```powershell
npm ci
npm run css:build
dotnet run
```

The application creates or updates the SQLite database and seeds authorization data when it starts. The local connection string is `Data Source=esrms.db`, so the database is stored in the web project directory. The development launch profile prints the local URL in the terminal.

To rebuild Tailwind CSS automatically while editing styles, use a second terminal in the web application directory:

```powershell
npm run css:watch
```

### Bootstrap administrator behavior

At startup, ESRMS always ensures its built-in roles and permission claims exist. It creates a bootstrap administrator only when both administrator email and password are configured, and it requires first and last name as well. The user is assigned to the `Administrator` role. If no administrator credentials are configured, the app still seeds roles and permissions but does not create an administrator account.

The seed process does not reset the password of an administrator account that already exists. Use the app's account management or a deliberate Identity password reset process to change an existing user's password.

## Roles and permissions

The role and permission data is defined in `Persistence/Seeders/AuthorizationSeedData.cs` and is ensured at every application start.

| Role | Main permissions |
| --- | --- |
| `Employee` | Read and create requests; comment on requests they can access |
| `SupportOfficer` | Read, assign, and change request status; comment on requests they can access |
| `Manager` | Read and create requests; manage departments and roles; comment on requests they can access |
| `Administrator` | All request permissions and management of users, roles, departments, and categories |

Request visibility is separately scoped: requesters, administrators, and the officer currently assigned to the request can see it. A role permission alone does not make unrelated requests visible.

## Run the tests

From the repository root, run:

```powershell
dotnet test .\ESRMS.sln
```

The tests cover permission authorization, request domain behavior, paging, request visibility, dashboard analytics, service behavior, and saving assignment comments with the request workflow.

## Build and run with Docker

The Dockerfile is at the repository root and builds Tailwind CSS and the .NET application in separate stages.

```powershell
docker build -t esrms .
docker run --rm -p 10000:10000 `
  -e "AuthorizationSeed__Administrator__Email=admin@example.org" `
  -e "AuthorizationSeed__Administrator__Password=REPLACE_WITH_A_UNIQUE_PASSWORD" `
  -e "AuthorizationSeed__Administrator__FirstName=System" `
  -e "AuthorizationSeed__Administrator__LastName=Administrator" `
  -v esrms-data:/var/data `
  esrms
```

The environment variable `__` separators map to the `:` hierarchy used by .NET configuration. The container listens on port `10000` by default and honors the `PORT` environment variable when provided. Its SQLite database path defaults to `/var/data/esrms.db`, and ASP.NET Core Data Protection keys are written to `/var/data/keys`.

Keep `/var/data` mounted on persistent storage if the container is restarted or replaced; otherwise the SQLite database and Data Protection keys in the container's writable filesystem may be lost.

## Deploy to Render

The repository is configured for a Render Docker Web Service.

1. In Render, create a **New Web Service** and connect the GitHub repository.
2. Select the `main` branch. Leave the Root Directory blank so Render uses the repository root, where the Dockerfile is located.
3. Choose the Docker runtime and deploy.
4. Open the service's **Environment** page and add the bootstrap administrator values listed below.
5. Add a persistent disk mounted at `/var/data` so the SQLite database and Data Protection keys survive deploys and restarts.
6. Save the environment variables and deploy the service.

Add these variables under **Environment Variables** in the Render dashboard:

| Key | Value |
| --- | --- |
| `AuthorizationSeed__Administrator__Email` | Administrator's sign-in email |
| `AuthorizationSeed__Administrator__Password` | A unique, strong password for the initial administrator |
| `AuthorizationSeed__Administrator__FirstName` | Administrator's first name |
| `AuthorizationSeed__Administrator__LastName` | Administrator's last name |
| `AuthorizationSeed__Administrator__Department` | Optional; defaults to `Administration` |

Render stores environment variables in the service settings and makes them available to the running service. In the dashboard, open the service, select **Environment**, add each key and value, then choose **Save, rebuild, and deploy** (or the available save-and-deploy option). Do not put real credentials in this README, source code, or a committed `.env` file. See [Render's environment variable and secret documentation](https://render.com/docs/configure-environment-variables).

The Dockerfile sets the production database connection string and Data Protection key path to locations under `/var/data`. Render provides the `PORT` value used by the container entry point. See [Render Web Services](https://render.com/docs/web-services) and [Render disks](https://render.com/docs/disks) for current service and persistent disk settings.

## Configuration reference

| Configuration key | Purpose | Local default / deployment value |
| --- | --- | --- |
| `ConnectionStrings:DefaultConnection` | SQLite connection string | `Data Source=esrms.db` locally; Docker sets `Data Source=/var/data/esrms.db` |
| `DataProtection:KeysPath` | Persistent ASP.NET Core Data Protection key directory | Docker sets `/var/data/keys` |
| `AuthorizationSeed:Administrator:Email` | Bootstrap administrator email | Set through user secrets locally or `AuthorizationSeed__Administrator__Email` in Render |
| `AuthorizationSeed:Administrator:Password` | Bootstrap administrator password | Set through user secrets locally or `AuthorizationSeed__Administrator__Password` in Render |
| `AuthorizationSeed:Administrator:FirstName` | Bootstrap administrator first name | Required when seeding the administrator |
| `AuthorizationSeed:Administrator:LastName` | Bootstrap administrator last name | Required when seeding the administrator |
| `AuthorizationSeed:Administrator:Department` | Bootstrap administrator department | Optional; defaults to `Administration` |

## Security and local files

- Keep passwords and other credentials in .NET user secrets for development and Render environment variables for deployment.
- Do not commit `.env` files, user-specific settings, local SQLite databases, or secret files. The repository's `.gitignore` excludes these local files.
- Replace the sample administrator credentials with a unique password before deploying.
- Add any new secret configuration to environment variables or a secret store, not to tracked source files.
