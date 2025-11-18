# Photo Gallery RESTful API (.NET 8)

This project implements a foundational RESTful API for managing a simple Photo Gallery, utilizing ASP.NET Core 8, Entity Framework Core, and the Repository Pattern.

## 🔑 Project Implementation Summary

The following table summarizes the core components and key technical decisions made to satisfy the assignment requirements:

| Component | File | Key Implementation Detail |
| :--- | :--- | :--- |
| **Models** | `Photo.cs` | Defined properties and made the `Album` navigation property **nullable (`Album?`)** to fix validation errors during POST. |
| **Models** | `Album.cs` | Added **`[JsonIgnore]`** to the `ICollection<Photo> Photos` to resolve the object cycle error during GET requests. |
| **Data** | `PhotoGalleryContext.cs` | Inherits `DbContext` and defines `DbSet` properties; configured using SQL Server LocalDB. |
| **Configuration** | `appsettings.json` | Contains the non-hardcoded `DefaultConnection` string. |
| **Configuration** | `Program.cs` | Registers `PhotoGalleryContext` and the **Repository (`IPhotoRepository`)** using **`AddScoped`** for Dependency Injection. |
| **Repository** | `PhotoRepository.cs` | Implements all CRUD operations, including a fix for the **PUT tracking conflict** using `EntityState.Detached`. |
| **Controller** | `PhotoController.cs` | Handles routing, returns standard HTTP status codes (`201`, `204`, `404`), and implements the optional **search endpoint**. |
| **Documentation** | `postman_usage.md` | Details the successful testing of all endpoints using Postman. |

## 🧪 Testing

All CRUD and Search endpoints were successfully tested using Postman. Refer to the **`postman_usage.md`** file for detailed request examples and verification results.