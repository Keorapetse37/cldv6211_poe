-- EventEase Venue Booking System - Database Script
-- This mirrors what EF Core migrations create. You do NOT need to run this
-- manually (migrations do it) - it is included as the required "Database Script" deliverable.

CREATE DATABASE EventEaseDb;
GO
USE EventEaseDb;
GO

CREATE TABLE EventTypes (
    EventTypeId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(MAX) NOT NULL
);
GO

CREATE TABLE Venues (
    VenueId   INT IDENTITY(1,1) PRIMARY KEY,
    VenueName NVARCHAR(MAX) NOT NULL,
    Location  NVARCHAR(MAX) NOT NULL,
    Capacity  INT NOT NULL,
    ImageUrl  NVARCHAR(MAX) NULL
);
GO

CREATE TABLE Events (
    EventId     INT IDENTITY(1,1) PRIMARY KEY,
    EventName   NVARCHAR(MAX) NOT NULL,
    EventDate   DATETIME2 NOT NULL,
    Description NVARCHAR(MAX) NULL,
    ImageUrl    NVARCHAR(MAX) NULL,
    EventTypeId INT NULL,
    CONSTRAINT FK_Events_EventTypes FOREIGN KEY (EventTypeId)
        REFERENCES EventTypes(EventTypeId)
);
GO

CREATE TABLE Bookings (
    BookingId   INT IDENTITY(1,1) PRIMARY KEY,
    VenueId     INT NOT NULL,
    EventId     INT NOT NULL,
    BookingDate DATETIME2 NOT NULL,
    CONSTRAINT FK_Bookings_Venues FOREIGN KEY (VenueId)
        REFERENCES Venues(VenueId) ON DELETE NO ACTION,
    CONSTRAINT FK_Bookings_Events FOREIGN KEY (EventId)
        REFERENCES Events(EventId) ON DELETE NO ACTION
);
GO

-- Seed lookup data
INSERT INTO EventTypes (Name) VALUES
('Conference'), ('Wedding'), ('Birthday Party'), ('Corporate Function'), ('Concert');
GO
