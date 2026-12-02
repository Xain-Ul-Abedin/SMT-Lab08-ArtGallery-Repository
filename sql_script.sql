IF DB_ID('Lab08ArtGalleryDB') IS NULL
BEGIN
    CREATE DATABASE Lab08ArtGalleryDB;
END
GO

USE Lab08ArtGalleryDB;
GO

IF OBJECT_ID('dbo.Artworks', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Artworks]
    (
        [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
        [Title] NVARCHAR(100) NOT NULL,
        [ArtistName] NVARCHAR(100) NOT NULL,
        [Medium] NVARCHAR(50) NOT NULL,
        [Price] DECIMAL(10, 2) NOT NULL,
        [Status] NVARCHAR(30) NOT NULL,
        [ImagePath] NVARCHAR(260) NULL
    );
END
GO
