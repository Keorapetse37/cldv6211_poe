# EventEase – Venue Booking System

An ASP.NET Core MVC web application built for **EventEase**, an event-management company, to help booking specialists manage venues, events and bookings from a single admin platform. Developed as a Portfolio of Evidence (POE) for module **CLDV6211**, following a professional "Dev-to-Prod" workflow from local development through to a live Microsoft Azure cloud deployment.

**Student Number:** ST10479702
**Module:** CLDV6211

---

## Features

- **Full CRUD** for Venues, Events and Bookings.
- **Image management** – venue/event images stored in Azure Blob Storage (Azurite emulator locally, live Azure Storage in production).
- **Double-booking prevention** – a venue cannot be booked twice for the same date.
- **Deletion restriction** – venues/events linked to an existing booking cannot be deleted.
- **Consolidated bookings view** joining venue and event data into one table.
- **Search** by Booking ID or Event Name.
- **Advanced filtering** by event type, venue and date range, using an EventType lookup table.
- Server- and client-side **validation** with user-friendly alerts.

## Technologies Used

- ASP.NET Core MVC (.NET 8) and C#
- Entity Framework Core (code-first migrations)
- SQL Server LocalDB (local) / Azure SQL Database (production)
- Azurite emulator (local) / Azure Blob Storage (production)
- Bootstrap 5
- Visual Studio 2022

## Azure Services (Part 3 – Cloud Deployment)

- **Azure App Service** – hosts the web application.
- **Azure SQL Database** – cloud relational data storage.
- **Azure Storage Account (Blob)** – cloud image storage.

## Getting Started (Local)

1. Open `EventEase.sln` in Visual Studio 2022.
2. Restore NuGet packages (happens automatically on build).
3. In **Package Manager Console**, run:
   ```
   Add-Migration InitialCreate
   Update-Database
   ```
4. (For image uploads) start the Azurite emulator: `azurite`
5. Press **F5** to run the application on localhost.

## Database Structure

Three main tables – **Venue**, **Event**, **Booking** – plus an **EventType** lookup table.
See `Database/EventEase_ERD.png` and `Database/EventEase_Schema.sql`.

## Project Structure

```
EventEase/
├── Controllers/     # Venues, Events, Bookings, Home
├── Models/          # Venue, Event, Booking, EventType
├── Data/            # ApplicationDbContext
├── Services/        # BlobStorageService
├── Views/           # Razor views
└── Database/        # ERD and SQL script
```

## Notes

Developed across three parts: Part 1 (local foundation), Part 2 (validation, Azurite blob storage, search), and Part 3 (advanced filtering and live Azure migration). Cloud resources were deleted after evaluation to avoid ongoing costs.
