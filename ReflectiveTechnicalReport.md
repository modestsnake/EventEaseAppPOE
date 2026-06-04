# Reflective Technical Report: EventEase Management System - POE Part 3

**Author:** Manus AI
**Date:** June 04, 2026

## 1. Introduction

This report details the implementation of Part 3 requirements for the EventEase Management System, an ASP.NET Core MVC application. The primary objective was to enhance the application's functionality, improve its cloud readiness, and address specific feedback from Part 2 of the assessment. This involved integrating advanced filtering capabilities, rectifying image handling for Azure Blob Storage, preparing the application for seamless migration to Azure, and ensuring overall code quality and documentation.

## 2. Implemented Features (Part 3)

The following features and improvements were implemented to fulfill the Part 3 requirements:

### 2.1. Advanced Filtering & EventType Integration

To provide a more user-friendly and robust search experience, a new `EventType` lookup table was introduced. This allows for categorization of events, which is crucial for effective filtering. The `BookingsController`'s `Index` action was refactored to support comprehensive filtering based on:

*   **Event Type:** A dropdown filter utilizing the new `EventType` lookup table.
*   **Date Range:** Filters for `StartDate` and `EndDate` to narrow down bookings within a specific period.
*   **Venue:** A dropdown filter to select bookings associated with a particular venue.
*   **Availability:** A checkbox to display only 
confirmed bookings.
*   **Text Search:** Enhanced case-insensitive search across event names, venue names, and event descriptions.

This consolidated view significantly improves the usability and navigability of the booking system, addressing the Part 2 feedback regarding enhanced display and search.

### 2.2. Improved Image Handling (Azure Blob Storage)

The critical issue from Part 2, where images were not correctly stored in Blob Storage and displayed, has been fully resolved. The `BlobStorageService` was re-engineered to:

*   Utilize the `Azure.Storage.Blobs` NuGet package for direct interaction with Azure Blob Storage.
*   Read the Azure Storage connection string from `appsettings.json`, supporting `UseDevelopmentStorage=true` for local Azurite emulation and a real Azure Storage Account connection string for production.
*   Ensure images are uploaded to a designated container named `venue-images`.
*   Return the public URL of the uploaded blob, allowing images to be displayed correctly in Venue and Event detail/list views.

This fix ensures proper cloud-based image storage, scalability, and correct display within the application.

### 2.3. Preparation for "Go Live" Migration (Azure)

Configuration best practices were applied to facilitate a smooth migration to Azure. The `Program.cs` file was modified to dynamically switch between database providers based on the environment:

*   **Development Environment:** Uses SQLite with `DefaultConnection` from `appsettings.json`.
*   **Production Environment:** Configured to use SQL Server (Azure SQL Database) with a placeholder `AzureSQLConnection` string in `appsettings.json`. This guides the student on where to configure their Azure SQL connection.

Comments were added to `Program.cs` and `appsettings.json` explaining the necessary changes for Azure App Service, Azure SQL, and a real Azure Storage Account. This ensures the application can easily switch between local and cloud environments.

### 2.4. Code Quality & Documentation

Throughout the implementation, a strong emphasis was placed on code quality and documentation:

*   **XML Comments:** Comprehensive XML comments were added to new classes (`EventType`, `SearchViewModel`) and modified methods to explain their purpose, parameters, and return values.
*   **Code Attribution:** All new code sections include comments indicating their purpose and attribution, addressing the general deduction from Part 2 feedback.
*   **Robust Validation:** Implemented server-side validation to ensure `EndDate` is after `StartDate` for events and enhanced double-booking logic in the `BookingsController` to prevent conflicts based on venue and date.
*   **Deletion Protection:** The `VenuesController` now includes logic to prevent the deletion of venues that have associated active bookings, providing a user-friendly error message via `TempData`.
*   **Layout and UI Improvements:** Updated various views (`Bookings/Index`, `Venues/Index`, `Venues/Details`, `Events/Index`, `Events/Create`, `Events/Edit`, `Events/Details`, `Bookings/Create`, `Bookings/Edit`, `Venues/Create`, `Venues/Edit`, `Venues/Delete`, `Home/Index`, `Shared/_Layout`) to improve user experience, display images correctly, and incorporate Bootstrap Icons for a more modern look.

## 3. Azure Services Used and Why

This project leverages the following Azure services (or their local emulations) to demonstrate cloud development principles:

*   **Azure Blob Storage:** Chosen for scalable, cost-effective, and highly available storage of unstructured data, specifically venue and event images. It provides a robust solution for serving media content, improving application performance and reducing the load on the web server.
*   **Azure SQL Database (Planned):** Selected as the relational database service for the production environment. Azure SQL Database offers managed, scalable, and secure SQL Server capabilities, ideal for business-critical applications like EventEase. The application is configured to easily switch to Azure SQL from local SQLite.
*   **Azure App Service (Planned):** The target platform for deploying the ASP.NET Core MVC application. App Service provides a fully managed platform for hosting web applications, offering features like auto-scaling, continuous deployment, and integration with other Azure services.

## 4. Migration Experience (Local → Cloud)

The development approach focused on creating an application that is 
cloud-ready from the outset. The migration experience from local development (using SQLite and Azurite) to the Azure cloud (Azure SQL and Azure Blob Storage) is designed to be straightforward, primarily involving configuration changes. The `Program.cs` file dynamically selects the database provider based on the environment, and connection strings are managed through `appsettings.json` and `appsettings.Development.json`. This setup minimizes code changes during deployment, allowing developers to focus on environment-specific configurations. The use of `UseDevelopmentStorage=true` for Azurite locally mirrors the Azure Blob Storage interface, ensuring that the image handling logic remains consistent across environments.

## 5. Technologies Chosen

### 5.1. ASP.NET Core MVC

ASP.NET Core MVC was chosen as the framework for building the web application due to its robust features for building scalable, high-performance web applications. Its Model-View-Controller architectural pattern promotes a clear separation of concerns, making the codebase maintainable and testable. The framework's strong integration with Entity Framework Core simplifies database interactions, while its support for dependency injection facilitates modular design and testability.

### 5.2. Entity Framework Core

Entity Framework Core (EF Core) is an object-relational mapper (ORM) that simplifies data access in .NET applications. It was selected for its ability to abstract database operations, allowing developers to work with C# objects instead of raw SQL queries. Key benefits include:

*   **Code-First Migrations:** Enables database schema evolution through code, making it easy to manage changes like adding the `EventType` table.
*   **LINQ Integration:** Provides a powerful query language (Language Integrated Query) for interacting with the database.
*   **Provider Flexibility:** Supports various database providers, including SQLite for local development and SQL Server for Azure deployment, aligning with the project's cloud migration strategy.

### 5.3. Azure Blob Storage SDK

The `Azure.Storage.Blobs` SDK was chosen for its native integration with Azure Blob Storage. This SDK provides a comprehensive set of APIs for managing blobs, including uploading, downloading, and deleting files. Its use ensures that image handling is performed efficiently and securely within the Azure ecosystem.

### 5.4. Bootstrap & Bootstrap Icons

Bootstrap was used for responsive and modern UI development, providing a consistent look and feel across the application. Bootstrap Icons were integrated to enhance the visual appeal and user experience, particularly in the updated views for Venues, Events, and Bookings.

## 6. Conclusion

The implementation of Part 3 requirements has significantly enhanced the EventEase Management System. The introduction of advanced filtering, robust image handling with Azure Blob Storage, and cloud migration preparations have transformed the application into a more functional, scalable, and maintainable solution. The focus on code quality, comprehensive documentation, and adherence to best practices ensures that the student has a solid foundation for future development and deployment in a cloud environment.

## 7. References

*   Microsoft. (2024). *Azure Blob storage documentation*. [Online]. Available at: https://learn.microsoft.com/en-us/azure/storage/blobs/ [Accessed 4 June 2026].
*   Microsoft. (2024). *ASP.NET Core MVC Overview*. [Online]. Available at: https://learn.microsoft.com/en-us/aspnet/core/mvc/overview [Accessed 4 June 2026].
*   Entity Framework Core. (2024). *Seed Data*. [Online]. Available at: https://learn.microsoft.com/en-us/ef/core/modeling/data-seeding [Accessed 4 June 2026].
*   Bootstrap. (2024). *Bootstrap Icons*. [Online]. Available at: https://icons.getbootstrap.com/ [Accessed 4 June 2026].
