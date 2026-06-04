# EventEase Management System - POE Part 3

Welcome to the **EventEase Management System**, an ASP.NET Core MVC application developed for the Cloud Development A (CLDV6211) module. This project demonstrates a full "Dev-to-Prod" workflow, transitioning from a local development environment to a live Azure cloud infrastructure.

## Part 3 Key Features

- **Advanced Filtering & Search:** A consolidated booking view allowing users to filter by Event Type, Venue, Date Range, and Availability.
- **Azure Blob Storage Integration:** Fixed the Part 2 issue where images were stored locally. Images are now uploaded to and served from Azure Blob Storage (using Azurite for local emulation).
- **EventType Lookup Table:** Added a new lookup table for event categorization (Conference, Wedding, Concert, etc.) with automated seed data.
- **Robust Validation:** Enhanced double-booking protection and event date validation (EndDate > StartDate).
- **Azure Migration Prep:** Configuration updated to support seamless switching between Local (SQLite/Azurite) and Production (Azure SQL/Azure Storage).

## Setup Instructions

### 1. Prerequisites
- .NET 10.0 SDK
- SQL Server (or LocalDB)
- [Azurite](https://learn.microsoft.com/en-us/azure/storage/common/storage-use-azurite) (for local blob storage emulation)
- Azure Storage Explorer (optional, for viewing blobs)

### 2. Database Migrations
Run the following commands in the Package Manager Console or Terminal to update the database schema:
```bash
dotnet ef migrations add AddEventTypeAndAdvancedFiltering
dotnet ef database update
```

### 3. Local Storage (Azurite)
1. Start Azurite in your terminal or via the Visual Studio extension.
2. The application is configured to use `UseDevelopmentStorage=true` by default in `appsettings.Development.json`.
3. When you upload a venue image, it will be stored in a container named `venue-images`.

### 4. Running the App
```bash
dotnet run
```
Navigate to `https://localhost:5001` to view the dashboard.

## Azure Deployment Steps

1. **Azure SQL Database:** Create an Azure SQL instance and update the `AzureSQLConnection` in `appsettings.json` (or better, use Azure Key Vault/Environment Variables).
2. **Azure Storage Account:** Create a real Storage Account in Azure. Replace the `AzureStorage` connection string with your actual access key.
3. **Publish:** Use the Visual Studio Publish tool or GitHub Actions to deploy the web app to an **Azure App Service**.

## References & Attribution

*Code developed by [Student Name] as part of CLDV6211 POE Part 3.*

- Microsoft. (2024). *Azure Blob storage documentation*. [Online]. Available at: https://learn.microsoft.com/en-us/azure/storage/blobs/ [Accessed 2 June 2026].
- Microsoft. (2024). *ASP.NET Core MVC Overview*. [Online]. Available at: https://learn.microsoft.com/en-us/aspnet/core/mvc/overview [Accessed 3 June 2026].
- Entity Framework Core. (2024). *Seed Data*. [Online]. Available at: https://learn.microsoft.com/en-us/ef/core/modeling/data-seeding [Accessed 4 June 2026].

---
*Note: This project includes proper XML comments and code attribution for all new features implemented in Part 3.*
