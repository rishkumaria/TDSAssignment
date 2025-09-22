# Car Park Management API — Proper Submission

This solution implements a simple Car Park Management API using ASP.NET Core with Controllers and MSSQL.  
It follows clean coding practices, separation of concerns, and includes unit tests.

## Setup Instructions

1. **Create a Database**
   - Open SQL Server Management Studio or connect to your SQL instance.
   - Create a new database, e.g., `CarParkDb`.

2. **Run the SQL Script**
   - In the new database, run the script located at:
     ```
     CarPark.Api/Database/database.sql
     ```
   - This will create the necessary tables (`ParkingSpaces`, `ParkingTickets`) and seed 100 parking spaces.

3. **Update Connection String**
   - Open `CarPark.Api/appsettings.Development.json`.
   - Update the `ConnectionStrings:Default` value with your local database credentials, e.g.:
     ```json
     "ConnectionStrings": {
       "Default": "Server=localhost,1433;Database=CarParkDb;User Id=sa;Password=YourPassword;TrustServerCertificate=True;"
     }
     ```

4. **Run the API**
   ```bash
   cd CarPark.Api
   dotnet restore
   dotnet run
   ```
   Alternatively, you can open the .csproj file in Visual Studio 2022, and press the green run button to start
   the API

   - API will start on https://localhost:49866 (port may vary).
   - Swagger UI available at `/swagger`.

5. **Run Tests**
   ```bash
   cd CarPark.Tests
   dotnet test
   ```

## API Endpoints

| Type | Route | Body | Response |
|------|-------|------|----------|
| POST | /parking | `{ VehicleReg, VehicleType }` | `{ VehicleReg, SpaceNumber, TimeIn }` |
| GET  | /parking | — | `{ AvailableSpaces, OccupiedSpaces }` |
| POST | /parking/exit | `{ VehicleReg }` | `{ VehicleReg, VehicleCharge, TimeIn, TimeOut }` |

## Pricing Rules

- Small Car: £0.10 / minute  
- Medium Car: £0.20 / minute  
- Large Car: £0.40 / minute  
- **Surcharge**: Every 5 minutes adds £1.  
- **Assumption**: Partial minutes are rounded **up** to the next whole minute.

## Assumptions Made

- **First available space** = lowest numbered free space.  
- **VehicleType** accepted values: `Small`, `Medium`, `Large`.  
- **Charges**: Always rounded to 2 decimals for currency.  
- **Duplicate parking** (same vehicle still active) returns a conflict error.  
- **Exiting twice** is not allowed (ticket closed on first exit).  

## Questions I Would Have Asked

- Should partial minutes round up or down? (Chose round **up**.)  
- What happens if a vehicle tries to enter again while active? (Handled with conflict.)  
- Is the number of parking spaces fixed at 100? (Seeded 100 for demo, but can be changed.)  
- Should pricing be configurable per deployment? (Hardcoded for simplicity in this task.)

## Project Layout

- `CarPark.Api/Controllers` — ParkingController with routes.  
- `CarPark.Api/Services` — ParkingService with business logic.  
- `CarPark.Api/Models` — Database models.  
- `CarPark.Api/Dtos` — Request/response objects.  
- `CarPark.Api/Infrastructure` — Middleware for error handling.  
- `CarPark.Api/Database` — SQL script for schema + seeding.  
- `CarPark.Tests` — Unit tests (xUnit).  

## Notes

- Keep credentials secure, do not commit production passwords.  
- This is a sample implementation for demonstration purposes.
