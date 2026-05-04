IF DB_ID(N'CinemaDB') IS NULL
BEGIN
    CREATE DATABASE CinemaDB;
END
GO

USE CinemaDB;
GO

IF OBJECT_ID(N'dbo.Producer', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Producer
    (
        Id int IDENTITY(1,1) NOT NULL,
        Name nvarchar(30) NOT NULL,
        Nationality nvarchar(30) NOT NULL,
        Email nvarchar(30) NOT NULL,
        CONSTRAINT PK_Producer PRIMARY KEY (Id)
    );
END
GO

IF OBJECT_ID(N'dbo.Movie', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Movie
    (
        Id int IDENTITY(1,1) NOT NULL,
        Title nvarchar(30) NOT NULL,
        Genre nvarchar(20) NOT NULL,
        ProducerId int NOT NULL,
        CONSTRAINT PK_Movie PRIMARY KEY (Id),
        CONSTRAINT FK_Movie_Prod FOREIGN KEY (ProducerId) REFERENCES dbo.Producer(Id)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Producer)
BEGIN
    INSERT INTO dbo.Producer (Name, Nationality, Email)
    VALUES
        (N'Christopher Nolan', N'Britannique', N'nolan@mail.com'),
        (N'Steven Spielberg', N'Américaine', N'spielberg@mail.com'),
        (N'Sofia Coppola', N'Américaine', N'coppola@mail.com');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Movie)
BEGIN
    INSERT INTO dbo.Movie (Title, Genre, ProducerId)
    VALUES
        (N'Inception', N'Science-fiction', 1),
        (N'Interstellar', N'Science-fiction', 1),
        (N'Jurassic Park', N'Aventure', 2),
        (N'Lost in Translation', N'Drame', 3);
END
GO
