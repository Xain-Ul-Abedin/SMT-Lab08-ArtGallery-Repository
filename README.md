# Online Art Gallery - ASP.NET Core Razor Pages Repository Pattern (Lab 08)

ASP.NET Core (.NET 9.0) Razor Pages application implementing the **Repository Design Pattern**, Dependency Injection (`IArtworkRepository` / `ArtworkRepository`), and secure image file upload (`ArtworkImageService`) backed by Microsoft SQL Server LocalDB (`Lab08ArtGalleryDB`).

## Key Components
- `Models/Artwork.cs` — Artwork entity and `[NotMapped] IFormFile? ImageFile`
- `Data/IArtworkRepository.cs` & `Data/ArtworkRepository.cs` — Repository abstraction over `Microsoft.Data.SqlClient`
- `Data/ArtworkImageService.cs` — Validates and stores uploaded artwork images under `wwwroot/images/artworks/`
- `Pages/Artworks/` — `Index`, `Create`, `Edit`, `Delete` Razor Pages

## Run Instructions
```bash
dotnet restore
dotnet run
```
Navigate to `http://localhost:5078/Artworks`.
