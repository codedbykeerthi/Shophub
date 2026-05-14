--CREATE DATABASE ShophubDB

/*
CREATE TABLE Roles (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL UNIQUE
)

--INSERT INTO Roles (Name) VALUES ('Admin'), ('User')
*/


CREATE TABLE Users
(
    UserId INT PRIMARY KEY IDENTITY(1,1),
    Firstname NVARCHAR(100) NOT NULL,
    Lastname NVARCHAR(100),
    Email NVARCHAR (100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR (255) NOT NULL,
    RoleId INT NOT NULL DEFAULT 1,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME,

    CONSTRAINT FK_Users_Roles 
    FOREIGN KEY (RoleId)
    REFERENCES Roles (Id)
)


ALTER TABLE Users ADD Lastname NVARCHAR(100)

EXEC sp_rename 'Users.Name', 'Firstname'

-- INSERT INTO Users (Name, Email, PasswordHash, RoleId, UpdatedAt) VALUES ()

SELECT *
from Users

DROP TABLE Users