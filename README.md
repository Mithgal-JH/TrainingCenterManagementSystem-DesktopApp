# Training Center Management System

A Windows Forms application for managing a training center's users, trainers, courses, groups, registrations, and payments. The application uses Entity Framework Core with SQL Server and separates UI workflows from database operations through the existing service classes.

## Technologies

- C# and .NET 10 for Windows
- Windows Forms
- Entity Framework Core 10 with SQL Server provider
- SQL Server

## Features

- Login with Admin and Secretary roles
- Admin workflows for secretaries, trainers, courses, and reports
- Secretary workflows for trainees, training groups, course registration, group allocation, and payments
- EF Core model relationships and TPT inheritance for User, Secretary, Trainer, and Trainee
- PBKDF2-SHA256 password hashes for Secretary accounts, with automatic upgrade of legacy plain-text passwords after successful login

## Project structure

- `TrainingCenterManagementSystem/Models/` contains the domain entities.
- `TrainingCenterManagementSystem/Database/` contains the EF Core context and optional sample-data seeder.
- `TrainingCenterManagementSystem/Migrations/` contains the existing EF Core migrations and model snapshot.
- `TrainingCenterManagementSystem/Services/` contains authentication and Admin/Secretary operations.
- `TrainingCenterManagementSystem/*Dashboard*` and `LoginForm*` contain the Windows Forms screens and designer resources.
- `TrainingCenterManagementSystem/UiFactory.cs` and `PremiumUi.cs` contain shared UI styling.

## Requirements

- Windows with the .NET 10 SDK and Windows Desktop runtime
- A SQL Server instance and permission to create/update the application database
- The `dotnet-ef` command-line tool compatible with EF Core 10, if you need to create or apply migrations from the CLI

## Local configuration

The application does not include a connection string or default login credentials. Supply configuration locally with .NET User Secrets, or use environment variables in a deployment environment. User Secrets are intended for development and are not an encrypted production secret store.

The project already has a User Secrets ID. From the repository root, set values using the project path below. Replace every placeholder with values appropriate to your local SQL Server and development accounts; do not commit real values.

```powershell
dotnet user-secrets set "ConnectionStrings:TrainingCenter" "Server=YOUR_SQL_SERVER;Database=TrainingCenterDB;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=False;" --project .\TrainingCenterManagementSystem\TrainingCenterManagementSystem.csproj
dotnet user-secrets set "Authentication:AdminUsername" "YOUR_ADMIN_USERNAME" --project .\TrainingCenterManagementSystem\TrainingCenterManagementSystem.csproj
dotnet user-secrets set "Authentication:AdminPassword" "YOUR_ADMIN_PASSWORD" --project .\TrainingCenterManagementSystem\TrainingCenterManagementSystem.csproj
```

To seed a development Secretary account, configure both settings. The seeder does not create an account unless both are supplied, and it hashes the password before saving it.

```powershell
dotnet user-secrets set "InitialSecretary:Username" "YOUR_SECRETARY_USERNAME" --project .\TrainingCenterManagementSystem\TrainingCenterManagementSystem.csproj
dotnet user-secrets set "InitialSecretary:Password" "YOUR_SECRETARY_PASSWORD" --project .\TrainingCenterManagementSystem\TrainingCenterManagementSystem.csproj
```

You can omit both InitialSecretary settings when you do not want startup to create a sample Secretary. Configuring only one causes startup to fail with a configuration error. Existing Secretary records are preserved.

For deployment, environment variables use double underscores in place of configuration colons. For example, use `ConnectionStrings__TrainingCenter`, `Authentication__AdminUsername`, and `Authentication__AdminPassword`. Keep environment values in the deployment platform's secret configuration, not in source control.

## Database setup and migrations

Back up an existing database before applying migrations. The existing migration chain includes an initial TPH schema and a TPT conversion. The TPT migration now copies User subtype data into the derived tables before dropping the old TPH columns. If that migration was already applied to a database using an earlier version of this project, changing the migration file does not restore rows that were previously lost; inspect that database's migration history and recover from a backup or perform a separately reviewed data repair if needed.

From the repository root, with the connection string configured through User Secrets or an environment variable, inspect migrations and apply the existing migrations:

```powershell
dotnet ef migrations list --project .\TrainingCenterManagementSystem\TrainingCenterManagementSystem.csproj
dotnet ef database update --project .\TrainingCenterManagementSystem\TrainingCenterManagementSystem.csproj
```

To create a migration after an intentional EF model change, use:

```powershell
dotnet ef migrations add DescribeYourSchemaChange --project .\TrainingCenterManagementSystem\TrainingCenterManagementSystem.csproj
```

The app does not automatically apply migrations at startup. Run `database update` explicitly after reviewing a migration. Migration commands use the same User Secrets/environment configuration through the context's `OnConfiguring` method.

## Build and run

After configuring the database connection and applying migrations:

```powershell
dotnet build .\TrainingCenterManagementSystem.slnx
dotnet run --project .\TrainingCenterManagementSystem\TrainingCenterManagementSystem.csproj
```

The application seeds non-credential sample records when the database has no users. Admin login is available only when both Admin settings are configured. Secretary login uses database records; newly added passwords are stored as PBKDF2-SHA256 hashes. Existing plain-text Secretary passwords are verified and upgraded to hashes after a successful login.

## Security notes

- Do not commit User Secrets, local appsettings files, environment files, database backups, or real credentials.
- Secretary password hashes are stored in the existing `Secretary.Password` database column; the ERD and schema are unchanged by password hashing.
- The Admin form does not display stored Secretary passwords or hashes. When editing an account, leave the password field blank to retain its current password; enter a new password to replace it.
- Legacy Secretary passwords remain usable during migration and are upgraded on successful authentication. Accounts that are never used remain in their legacy database representation until their password is changed or they next log in.
- Admin credentials are supplied through configuration and are not stored in the database by this application.
