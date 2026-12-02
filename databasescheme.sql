/* =====================================================================
   databasescheme.sql
   COMP1551 - Music Festival Operations System (SQL Server / T-SQL)

   Rebuilds the whole database from scratch:
     1. drops the old database (if it exists)
     2. creates the database
     3. creates all tables with PK / FK / NOT NULL / UNIQUE / CHECK
     4. inserts the 3 fixed roles (reference data the application needs)

   Run this file FIRST, then run sampledata.sql.
   ===================================================================== */

USE master;
GO

-- Drop the old database so the script can be re-run any time.
IF DB_ID(N'Comp1551Coursework') IS NOT NULL
BEGIN
    ALTER DATABASE Comp1551Coursework SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE Comp1551Coursework;
END
GO

CREATE DATABASE Comp1551Coursework;
GO

USE Comp1551Coursework;
GO

/* ---------------------------------------------------------------------
   PersonRoles : lookup table with exactly 3 roles (Performer/Crew/Vendor).
   Ids are fixed (not IDENTITY) because the C# code uses RoleIds.* constants.
   --------------------------------------------------------------------- */
CREATE TABLE PersonRoles (
    Id            INT           NOT NULL PRIMARY KEY,
    [Name]        NVARCHAR(50)  NOT NULL,
    [Description] NVARCHAR(1000) NULL,
    CONSTRAINT UQ_PersonRoles_Name UNIQUE ([Name]),
    CONSTRAINT CK_PersonRoles_Name CHECK ([Name] IN (N'Performer', N'Crew', N'Vendor'))
);
GO

/* ---------------------------------------------------------------------
   Persons : common fields of every person (parent table).
   Email must be unique -> UNIQUE constraint (requirement: no duplicate email).
   --------------------------------------------------------------------- */
CREATE TABLE Persons (
    Id        INT           NOT NULL IDENTITY(1,1) PRIMARY KEY,   -- PersonID
    FullName  NVARCHAR(75)  NOT NULL,
    Telephone VARCHAR(15)   NOT NULL,
    Email     VARCHAR(100)  NOT NULL,
    RoleId    INT           NOT NULL,
    CONSTRAINT UQ_Persons_Email    UNIQUE (Email),
    CONSTRAINT CK_Persons_FullName CHECK (LEN(LTRIM(RTRIM(FullName))) > 0),
    CONSTRAINT FK_Persons_PersonRoles FOREIGN KEY (RoleId) REFERENCES PersonRoles (Id)
);
GO

/* ---------------------------------------------------------------------
   Role specific tables: 1-to-1 with Persons (PK is also the FK).
   ON DELETE CASCADE: deleting a person deletes its role details automatically.
   --------------------------------------------------------------------- */
CREATE TABLE PerformerDetails (
    PersonId INT           NOT NULL PRIMARY KEY,
    Fee      DECIMAL(10,2) NOT NULL,
    CONSTRAINT CK_PerformerDetails_Fee CHECK (Fee >= 0),
    CONSTRAINT FK_PerformerDetails_Persons FOREIGN KEY (PersonId)
        REFERENCES Persons (Id) ON DELETE CASCADE
);
GO

CREATE TABLE CrewDetails (
    PersonId       INT           NOT NULL PRIMARY KEY,
    HourlyRate     DECIMAL(8,2)  NOT NULL,
    EmploymentType VARCHAR(10)   NOT NULL,
    WeeklyHours    INT           NOT NULL,
    CONSTRAINT CK_CrewDetails_Rate CHECK (HourlyRate > 0),
    CONSTRAINT CK_CrewDetails_Type CHECK (EmploymentType IN ('FullTime', 'PartTime')),
    -- FullTime: 25-40 hours, PartTime: 1-24 hours
    CONSTRAINT CK_CrewDetails_Hours CHECK (
        (EmploymentType = 'FullTime' AND WeeklyHours BETWEEN 25 AND 40) OR
        (EmploymentType = 'PartTime' AND WeeklyHours BETWEEN 1 AND 24)),
    CONSTRAINT FK_CrewDetails_Persons FOREIGN KEY (PersonId)
        REFERENCES Persons (Id) ON DELETE CASCADE
);
GO

CREATE TABLE VendorDetails (
    PersonId  INT           NOT NULL PRIMARY KEY,
    StallName NVARCHAR(100) NOT NULL,
    CONSTRAINT CK_VendorDetails_StallName CHECK (LEN(LTRIM(RTRIM(StallName))) > 0),
    CONSTRAINT FK_VendorDetails_Persons FOREIGN KEY (PersonId)
        REFERENCES Persons (Id) ON DELETE CASCADE
);
GO

/* ---------------------------------------------------------------------
   Genres + link table (many-to-many: Performer <-> Genre)
   --------------------------------------------------------------------- */
CREATE TABLE Genres (
    Id     INT          NOT NULL IDENTITY(1,1) PRIMARY KEY,
    [Name] NVARCHAR(50) NOT NULL,
    CONSTRAINT UQ_Genres_Name UNIQUE ([Name])
);
GO

CREATE TABLE PerformerGenres (
    PersonId INT NOT NULL,
    GenreId  INT NOT NULL,
    CONSTRAINT PK_PerformerGenres PRIMARY KEY (PersonId, GenreId),   -- composite PK: no duplicates
    CONSTRAINT FK_PerformerGenres_Performer FOREIGN KEY (PersonId)
        REFERENCES PerformerDetails (PersonId) ON DELETE CASCADE,
    CONSTRAINT FK_PerformerGenres_Genre FOREIGN KEY (GenreId)
        REFERENCES Genres (Id)
);
GO

/* ---------------------------------------------------------------------
   ProductCategories + link table (many-to-many: Vendor <-> Category)
   --------------------------------------------------------------------- */
CREATE TABLE ProductCategories (
    Id     INT          NOT NULL IDENTITY(1,1) PRIMARY KEY,
    [Name] NVARCHAR(50) NOT NULL,
    CONSTRAINT UQ_ProductCategories_Name UNIQUE ([Name])
);
GO

CREATE TABLE VendorCategories (
    PersonId   INT NOT NULL,
    CategoryId INT NOT NULL,
    CONSTRAINT PK_VendorCategories PRIMARY KEY (PersonId, CategoryId),
    CONSTRAINT FK_VendorCategories_Vendor FOREIGN KEY (PersonId)
        REFERENCES VendorDetails (PersonId) ON DELETE CASCADE,
    CONSTRAINT FK_VendorCategories_Category FOREIGN KEY (CategoryId)
        REFERENCES ProductCategories (Id)
);
GO

/* ---------------------------------------------------------------------
   Reference data: the 3 roles (the application cannot work without them)
   --------------------------------------------------------------------- */
INSERT INTO PersonRoles (Id, [Name], [Description]) VALUES
    (1, N'Performer', N'Artists and DJs who perform at the festival'),
    (2, N'Crew',      N'Stage, sound, lighting, security and volunteers'),
    (3, N'Vendor',    N'Food and merchandise stalls');
GO
