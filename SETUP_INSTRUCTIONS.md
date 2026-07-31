# EventEase - Setup & Run Guide (Beginner)

## What you need installed
- Visual Studio 2022 (with "ASP.NET and web development" + "Azure development" workloads)
- SQL Server LocalDB (installed automatically with Visual Studio)
- (Part 2+) Azurite emulator + Azure Storage Explorer

## Run the app locally (Part 1)
1. Open **EventEase.sln** in Visual Studio 2022.
2. Right-click the solution > **Restore NuGet Packages** (or just build; it restores automatically).
3. Open **Tools > NuGet Package Manager > Package Manager Console** and run:
       Add-Migration InitialCreate
       Update-Database
   This creates the EventEaseDb database in LocalDB with all tables + seeded EventTypes.
4. Press **F5** (or the green Run button). The app opens in your browser.
5. Add Venues (paste any image link in "Image URL"), Events, then Bookings.

## Part 2 - Image upload with Azurite
1. Start Azurite. In Visual Studio: **View > Terminal**, run:  `azurite`
   (or install once with:  `npm install -g azurite`  then run `azurite`)
2. appsettings.json already has:  "BlobStorage": "UseDevelopmentStorage=true"
3. On Create/Edit Venue or Event, use the **file upload** box. Images go to the
   `venue-images` container automatically.
4. Open **Azure Storage Explorer > Emulator & Attached > Blob Containers > venue-images**
   to see the uploaded files (screenshot this for submission).

## Part 3 - Deploy to Azure (see chat for full step-by-step)
- Publish to Azure App Service, create Azure SQL DB + Azure Storage account,
  then change the two connection strings in the App Service > Configuration.
