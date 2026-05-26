--CREATE DATABASE ShophubDB

/*
CREATE TABLE Roles (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL UNIQUE
)

--INSERT INTO Roles (Name) VALUES ('Admin'), ('User')
*/


-- CREATE TABLE Users
-- (
--     UserId INT PRIMARY KEY IDENTITY(1,1),
--     Firstname NVARCHAR(100) NOT NULL,
--     Lastname NVARCHAR(100),
--     Email NVARCHAR (100) NOT NULL UNIQUE,
--     PasswordHash NVARCHAR (255) NOT NULL,
--     RoleId INT NOT NULL DEFAULT 1,
--     CreatedAt DATETIME DEFAULT GETDATE(),
--     UpdatedAt DATETIME,

--     CONSTRAINT FK_Users_Roles 
--     FOREIGN KEY (RoleId)
--     REFERENCES Roles (Id)
-- )


-- ALTER TABLE Users ADD Lastname NVARCHAR(100)

-- EXEC sp_rename 'Users.Name', 'Firstname'

-- -- INSERT INTO Users (Name, Email, PasswordHash, RoleId, UpdatedAt) VALUES ()

-- SELECT *
-- from Users

-- DROP TABLE Users



-- CREATE TABLE Category
-- (
--     Id INT PRIMARY KEY IDENTITY(101,1),

--     Name NVARCHAR(100) NOT NULL,
--     DESCRIPTION NVARCHAR(255) NULL,

--     ParentCategoryId INT NULL,

--     IsActive BIT DEFAULT 1,

--     CreatedAt DATETIME DEFAULT GETDATE(),
--     UpdatedAt DATETIME,

--     CONSTRAINT FK_Categories_Parent
--     FOREIGN KEY (ParentCategoryId) REFERENCES Category(Id)
-- )


-- SELECT * FROM Catgeories

-- Same parent uniqueness -> children uniqueness
-- CREATE UNIQUE INDEX IX_Category_Name_Parent
-- ON Category(Name, ParentCategoryId);

-- -- Root uniqueness -> root uniqueness (NULL case).
-- CREATE UNIQUE INDEX IX_Category_Name_Root
-- ON Category(Name)
-- WHERE ParentCategoryId IS NULL;


CREATE TABLE Products
(
    Id INT IDENTITY(1, 1001) PRIMARY KEY,

    Name NVARCHAR(500) NOT NULL,
    Description NVARCHAR(MAX),

    Price DECIMAL(18,2) NOT NULL,
    CategoryId INT NOT NULL,

    IsActive BIT DEFAULT 1,

    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL,

    CONSTRAINT FK_Products_Category
    FOREIGN KEY (CategoryId)
    REFERENCES Category(Id)
)

CREATE TABLE ProductImages
(
    Id INT IDENTITY(1, 10001) PRIMARY KEY,
    ProductId INT NOT NULL,

    ImageUrl NVARCHAR(500) NOT NULL,

    CONSTRAINT FK_Product_Images 
    FOREIGN KEY (ProductId) 
    REFERENCES Products(Id)
)

-- For pagination + listing
CREATE INDEX IX_Product_CategoryId ON Products(CategoryId)

-- For search
CREATE INDEX IX_Products_Name ON Products(Name);

-- For filtering active products
CREATE INDEX IX_Products_IsActive ON Products(IsActive);



ALTER PROCEDURE sp_Product_GetAll
    @Page INT = 1,
    @PageSize INT = 10,
    @CategoryId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        p.Id,
        p.Name,
        p.Description,
        p.Price,
        p.IsActive,
        p.CreatedAt,
        p.CategoryId,

        c.Id AS Category_Id,
        c.Name AS Category_Name

    FROM Products p
        INNER JOIN Category c ON p.CategoryId = c.Id
    WHERE p.IsActive = 1
        AND (@CategoryId IS NULL OR p.CategoryId = @CategoryId)
    ORDER BY p.Id

    OFFSET (@Page - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY;

    -- Total count (for pagination UI)
    SELECT COUNT(*) AS TotalCount
    FROM Products p
    WHERE p.IsActive = 1
        AND (@CategoryId IS NULL OR p.CategoryId = @CategoryId);
END;




CREATE PROCEDURE sp_Product_Create
    @Name NVARCHAR(200),
    @Description NVARCHAR(MAX),
    @Price DECIMAL(18, 2),
    @CategoryId INT

AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Products
        (Name, Description, Price, CategoryId, CreatedAt)
    VALUES
        (@Name, @Description, @Price, @CategoryId, GETDATE());

    SELECT SCOPE_IDENTITY() AS Id;
END;



CREATE PROCEDURE sp_Product_Update
    @Id INT,
    @Name NVARCHAR(200),
    @Description NVARCHAR(MAX),
    @Price DECIMAL(18, 2),
    @CategoryId INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Products
    SET Name = @Name,
        Description = @Description,
        Price = @Price,
        CategoryId = @CategoryId
        WHERE Id = @Id

    SELECT 1 AS Success;
END;



CREATE PROCEDURE sp_Product_Delete
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Products 
    SET IsActive = 0 
    WHERE Id = @Id;

    SELECT 1 AS Success;
END


CREATE PROCEDURE sp_Product_GetById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Product + Category
    SELECT
        p.Id,
        p.Name,
        p.Description,
        p.Price,
        p.IsActive,
        p.CategoryId,

        c.Id AS Category_Id,
        c.Name AS Category_Name

    FROM Products p
        INNER JOIN Category c ON p.CategoryId = c.Id
    WHERE p.Id = @Id AND p.IsActive = 1;

    -- Images
END

