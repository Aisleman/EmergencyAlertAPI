# Emergency Alert Management API

**Service-Oriented Architecture – CA2**
**Student:** David Moses-Ailemen
**Student ID:** D00253099
**Institution:** Dundalk Institute of Technology
**Academic Year:** 2026–2027

## Project Overview

Emergency Alert Management is a RESTful API service developed using ASP.NET Core and C#.

The system allows authenticated users to manage emergency alerts, trusted contacts, alert configurations, and notification history.

The backend follows Service-Oriented Architecture principles by exposing HTTP endpoints that can be consumed independently by clients.

A Blazor Web App was developed as additional functionality to demonstrate how the API can be consumed through a user interface.

## Technologies Used

- C# and .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- JWT Bearer Authentication
- Blazor Interactive Server
- Scalar / OpenAPI
- xUnit
- Docker and Railway
- Git and GitHub

## Features

### Authentication

Users can register and log in. Passwords are hashed using a PasswordService, and successful authentication generates a JWT.

Protected endpoints validate the token and use the authenticated user's ID to restrict access to their own data.

### Emergency Alert Management

Users can create, retrieve, update, and delete emergency alerts.

Alerts contain a description, severity, status, and creation timestamp.

Input validation ensures descriptions meet the required length.

### Trusted Contacts

Users can create, view, update, and manage trusted contacts.

Contacts associated with notification history cannot currently be deleted, preserving existing records.

### Alert Configuration

Users can enable or disable simulated notifications and configure default severity preferences.

### Notification History

When a new emergency alert is created, the backend checks the user's settings and trusted contacts.

If notifications are enabled, a simulated notification log is generated for each trusted contact.

These records can be viewed through the Notification Log API and Blazor frontend.

**Notifications are simulated. No actual SMS or push messages are delivered.**

## API Endpoints

| Service             | Endpoint                               | Methods                |
| ------------------- | -------------------------------------- | ---------------------- |
| Authentication      | `/api/Auth/register`                   | POST                   |
| Authentication      | `/api/Auth/login`                      | POST                   |
| Emergency Alerts    | `/api/EmergencyAlerts`                 | GET, POST              |
| Emergency Alerts    | `/api/EmergencyAlerts/{id}`            | GET, PUT, DELETE       |
| Trusted Contacts    | `/api/TrustedContact`                  | GET, POST              |
| Trusted Contacts    | `/api/TrustedContact/{id}`             | GET, PUT, DELETE       |
| Alert Configuration | `/api/AlertConfiguration`              | GET, POST, PUT, DELETE |
| Notification Logs   | `/api/NotificationLog`                 | GET                    |
| Notification Logs   | `/api/NotificationLog/alert/{alertId}` | GET                    |

## Architecture and Database

The application uses a client-server architecture consisting of a Blazor frontend, ASP.NET Core API, and SQLite database.

Entity Framework Core manages database operations and relationships.

The five principal database entities are:

1. User
2. EmergencyAlert
3. TrustedContact
4. AlertConfiguration
5. NotificationLog

DTOs are used to separate API request and response data from the database models.

## Running Locally

### Requirements

- .NET 10 SDK
- JetBrains Rider or compatible IDE
- Entity Framework Core CLI tools

### Clone

```bash
git clone https://github.com/Aisleman/EmergencyAlertAPI.git
cd EmergencyAlertAPI
```

### Authentication Configuration

Configure the following backend settings using environment variables or .NET user secrets:

- `Jwt:Key`
- `Jwt:Issuer`
- `Jwt:Audience`

Do not commit real JWT secrets.

### Database Configuration

The backend uses the connection string named `EmergencyAlerts`.

For local development:

`Data Source=EmergencyAlerts.db`

Entity Framework Core migrations are included in the backend project. The API is configured to apply migrations at startup.

The database can also be updated manually:

```bash
dotnet ef database update --project EmergencyAlertAPI/EmergencyAlertAPI.csproj --startup-project EmergencyAlertAPI/EmergencyAlertAPI.csproj
```

A clean database can be initialized with these migrations. A new user can then be registered through the API or frontend.

### Start the Backend

```bash
dotnet run --project EmergencyAlertAPI/EmergencyAlertAPI.csproj
```

### Start the Frontend

```bash
dotnet run --project EmergencyAlertAPI.Web/EmergencyAlertAPI.Web.csproj
```

The API base address is configured in `EmergencyAlertAPI.Web/Program.cs`.

For local testing, use the backend's localhost address. For cloud testing, use the deployed Railway API URL.

## Testing

The project contains xUnit tests for password security and emergency alert validation.

Run the automated tests:

```bash
dotnet test
```

Manual API testing can be carried out using Scalar or Postman.

Test scenarios include registration, login, authorized access, alert CRUD, contact management, configuration management, validation, and simulated notification logging.

## Cloud Deployment

The ASP.NET Core API is deployed to Railway using Docker.



**API URL:**
[https://emergencyalertapi-production.up.railway.app](https://emergencyalertapi-production.up.railway.app)

The deployment uses environment variables for authentication configuration and a mounted persistent volume for SQLite data.

The Blazor frontend is a separate application and can consume either the local API or the Railway-hosted API.

## Design Decisions

- REST endpoints separate services by resource.
- JWT authentication protects user-specific operations.
- DTOs control data accepted and returned by the API.
- Entity Framework Core provides relational database access.
- SQLite supplies persistent storage.
- Blazor demonstrates API consumption through an additional client.
- Notification simulation demonstrates service interactions without external messaging infrastructure.

## Limitations

- Notifications are simulated rather than delivered.
- The frontend uses an in-memory authentication session.
- Notification history is read-only.
- Further security and integration testing would be needed before production use.

## References

Relevant technical documentation:

- ASP.NET Core: [https://learn.microsoft.com/aspnet/core/](https://learn.microsoft.com/aspnet/core/)
- Entity Framework Core: [https://learn.microsoft.com/ef/core/](https://learn.microsoft.com/ef/core/)
- Blazor: [https://learn.microsoft.com/aspnet/core/blazor/](https://learn.microsoft.com/aspnet/core/blazor/)
- xUnit: [https://xunit.net/](https://xunit.net/)
- Railway: [https://docs.railway.com/](https://docs.railway.com/)
- Docker: [https://docs.docker.com/](https://docs.docker.com/)
- Scalar: [https://scalar.com/](https://scalar.com/)

Additional tutorials or third-party resources actually used during development should be acknowledged.

## Repository

[https://github.com/Aisleman/EmergencyAlertAPI](https://github.com/Aisleman/EmergencyAlertAPI)

## Author

David Moses-Ailemen Ibukunoluwa

Dundalk Institute of Technology
