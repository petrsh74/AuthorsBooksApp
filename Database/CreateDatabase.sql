
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'AuthorsBooksDb')
BEGIN
    CREATE DATABASE AuthorsBooksDb;
END
GO

USE AuthorsBooksDb;
GO

IF OBJECT_ID(N'dbo.Books', N'U') IS NOT NULL DROP TABLE dbo.Books;
IF OBJECT_ID(N'dbo.Authors', N'U') IS NOT NULL DROP TABLE dbo.Authors;
GO

CREATE TABLE dbo.Authors
(
    Id   INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Name NVARCHAR(200)     NOT NULL
);
GO

CREATE TABLE dbo.Books
(
    Id       INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Title    NVARCHAR(300)     NOT NULL,
    AuthorId INT               NOT NULL,
    CONSTRAINT FK_Books_Authors FOREIGN KEY (AuthorId)
        REFERENCES dbo.Authors (Id)
        ON DELETE CASCADE
);
GO


INSERT INTO dbo.Authors (Name) VALUES
    (N'Фень Юань'),
    (N'Герберт Шилдт'),
    (N'Коноваленко І.В.'),
    (N'Москвин');
GO

INSERT INTO dbo.Books (Title, AuthorId) VALUES
    (N'WIN 32 API', 1),
    (N'Абетка STL', 1),
    (N'Програмування графіки під Windows', 1),
    (N'Програмування на C++ під Windows', 1),
    (N'C++. Довідник програміста', 1),
    (N'Системне програмування під Windows', 1),
    (N'Програмування на C++ під Windows', 2),
    (N'C++. Довідник програміста', 2);
GO
