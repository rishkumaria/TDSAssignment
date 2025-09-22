-- Example script to create the database schema and seed 100 spaces.
-- Run in your SQL Server instance after creating the CarParkDb database.
-- USE CarParkDb;

IF OBJECT_ID('dbo.ParkingTickets', 'U') IS NOT NULL DROP TABLE dbo.ParkingTickets;
IF OBJECT_ID('dbo.ParkingSpaces', 'U') IS NOT NULL DROP TABLE dbo.ParkingSpaces;

CREATE TABLE dbo.ParkingSpaces (
    SpaceNumber INT NOT NULL PRIMARY KEY,
    IsOccupied BIT NOT NULL DEFAULT(0)
);

CREATE TABLE dbo.ParkingTickets (
    Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    VehicleReg NVARCHAR(64) NOT NULL,
    VehicleType INT NOT NULL,
    SpaceNumber INT NOT NULL,
    TimeIn DATETIME2 NOT NULL,
    TimeOut DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT(1),
    CONSTRAINT FK_Tickets_Spaces FOREIGN KEY (SpaceNumber) REFERENCES dbo.ParkingSpaces(SpaceNumber)
);

CREATE INDEX IX_Tickets_VehicleReg_IsActive ON dbo.ParkingTickets (VehicleReg, IsActive);

;WITH nums AS (
    SELECT 1 AS n
    UNION ALL
    SELECT n+1 FROM nums WHERE n < 100
)
INSERT INTO dbo.ParkingSpaces (SpaceNumber, IsOccupied)
SELECT n, 0 FROM nums
OPTION (MAXRECURSION 0);
