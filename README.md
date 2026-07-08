# Fitness Management System
Desktop application for managing gym operations, built with C# WinForms and SQL Server.

## Overview
This repository contains a Windows desktop app plus a SQL Server schema and sample data set for a fitness center management system.

## Features
- Member management: add, update, and delete members with phone numbers and emergency contacts
- Membership management: assign plans, track payments, and monitor expiry dates
- Session booking: browse class sessions and book them for members
- Trainer and class management: manage trainers, specializations, classes, and weekly schedules
- Payments and reports: record payments and review financial summaries

## Tech Stack
| Layer | Technology |
|---|---|
| UI | C# WinForms (.NET 8) |
| Database | Microsoft SQL Server 2022 |
| Container | Docker and Docker Compose |
| Data access | SQL with Microsoft.Data.SqlClient |

## Database Files
- FitnessCenterSchema.sql: creates the database and all tables
- InsertRows.sql: inserts sample data for every table

## Docker Database Setup
The provided docker-compose file starts SQL Server in a container and runs the schema and seed scripts automatically.

1. Start Docker Desktop.
2. From the repository root, run:

```powershell
docker compose up -d
```

3. Wait for the `db-init` container to finish successfully.
4. The database will be available on port 1433 with:
	- Server: localhost,1433
	- Database: FitnessCenterDB
	- User: sa
	- Password: use the value from your local Docker configuration

## Running the WinForms App
The app uses the connection string from `src/FitnessCenterApp/DatabaseConnection.cs` unless you override it with the `FITNESS_DB_CONNECTION_STRING` environment variable.

### Option 1: Use the Docker SQL Server container
Set the connection string before launching the app:

```powershell
$env:FITNESS_DB_CONNECTION_STRING = "Server=localhost,1433;Database=FitnessCenterDB;User ID=sa;Password=<your-local-password>;TrustServerCertificate=True;Encrypt=False"
dotnet run --project src/FitnessCenterApp/WinFormsApp.csproj
```

You can also set the same environment variable in Visual Studio or VS Code launch settings before pressing Run.

### Option 2: Use a local SQL Server instance
If you already have SQL Server or LocalDB installed, create the FitnessCenterDB database from the SQL scripts and run the app without setting the environment variable.

## Resetting the Database
If you want to start over with a clean SQL Server volume, stop the containers and remove the named volume:

```powershell
docker compose down -v
```

Then run `docker compose up -d` again.

## Project Layout
- src/FitnessCenterApp: WinForms application source code
- Database: schema and seed scripts
- docker-compose.yml: SQL Server container and automatic initialization