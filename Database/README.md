# Database Setup

This folder contains the SQL Server schema and sample data used by the Fitness Management System.

## Files
- FitnessCenterSchema.sql: creates the `FitnessCenterDB` database and all tables
- InsertRows.sql: inserts sample records into every table

## Schema Summary
The database includes tables for:
- MEMBER
- MEMBER_PHONE
- MEMBERSHIP_PLAN
- MEMBERSHIP
- TRAINER
- TRAINER_PHONE
- CLASS
- SESSION
- SESSION_CONDUCTS
- SESSION_BOOKING
- EMERGENCY_CONTACT

## Docker Initialization
The repository root includes a `docker-compose.yml` file that starts SQL Server 2022 and runs both SQL scripts automatically.

Run this from the repository root:

```powershell
docker compose up -d
```

After the containers start, the database is available at:
- Server: localhost,1433
- Database: FitnessCenterDB
- Login: sa
- Password: use the value from your local Docker configuration

## Manual Initialization
If you prefer to create the database manually, run the files in this order inside SQL Server Management Studio or `sqlcmd`:
1. FitnessCenterSchema.sql
2. InsertRows.sql

## Resetting the Database
To remove the database and all stored data from Docker, stop the containers and delete the named volume:

```powershell
docker compose down -v
```

Then start the stack again with `docker compose up -d`.
