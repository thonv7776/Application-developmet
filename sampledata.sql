/* =====================================================================
   sampledata.sql
   Sample data: 2 performers (2 genres each), 2 crew, 2 vendors (3 categories each).
   Run AFTER databasescheme.sql.
   ===================================================================== */

USE Comp1551Coursework;
GO

DECLARE @PersonId INT;

/* ----------------------------- PERFORMERS ----------------------------- */
INSERT INTO Persons (FullName, Telephone, Email, RoleId)
VALUES (N'Luna Hart', '0901000001', 'luna.hart@festival.com', 1);
SET @PersonId = SCOPE_IDENTITY();      -- id that SQL Server just generated
INSERT INTO PerformerDetails (PersonId, Fee) VALUES (@PersonId, 5000.00);
INSERT INTO Genres ([Name]) VALUES (N'Rock'), (N'Pop'), (N'Electronic'), (N'House');
INSERT INTO PerformerGenres (PersonId, GenreId)
SELECT @PersonId, Id FROM Genres WHERE [Name] IN (N'Rock', N'Pop');

INSERT INTO Persons (FullName, Telephone, Email, RoleId)
VALUES (N'DJ Neon', '0901000002', 'dj.neon@festival.com', 1);
SET @PersonId = SCOPE_IDENTITY();
INSERT INTO PerformerDetails (PersonId, Fee) VALUES (@PersonId, 3500.50);
INSERT INTO PerformerGenres (PersonId, GenreId)
SELECT @PersonId, Id FROM Genres WHERE [Name] IN (N'Electronic', N'House');

/* -------------------------------- CREW -------------------------------- */
INSERT INTO Persons (FullName, Telephone, Email, RoleId)
VALUES (N'Marcus Reed', '0902000001', 'marcus.reed@festival.com', 2);
SET @PersonId = SCOPE_IDENTITY();
INSERT INTO CrewDetails (PersonId, HourlyRate, EmploymentType, WeeklyHours)
VALUES (@PersonId, 18.50, 'FullTime', 38);

INSERT INTO Persons (FullName, Telephone, Email, RoleId)
VALUES (N'Sofia Alvarez', '0902000002', 'sofia.alvarez@festival.com', 2);
SET @PersonId = SCOPE_IDENTITY();
INSERT INTO CrewDetails (PersonId, HourlyRate, EmploymentType, WeeklyHours)
VALUES (@PersonId, 15.00, 'PartTime', 16);

/* ------------------------------- VENDORS ------------------------------ */
INSERT INTO ProductCategories ([Name])
VALUES (N'Burgers'), (N'Drinks'), (N'Desserts'), (N'T-Shirts'), (N'Posters'), (N'Accessories');

INSERT INTO Persons (FullName, Telephone, Email, RoleId)
VALUES (N'Tasty Bites Co', '0903000001', 'hello@tastybites.com', 3);
SET @PersonId = SCOPE_IDENTITY();
INSERT INTO VendorDetails (PersonId, StallName) VALUES (@PersonId, N'Tasty Bites Street Food');
INSERT INTO VendorCategories (PersonId, CategoryId)
SELECT @PersonId, Id FROM ProductCategories WHERE [Name] IN (N'Burgers', N'Drinks', N'Desserts');

INSERT INTO Persons (FullName, Telephone, Email, RoleId)
VALUES (N'Festival Threads Ltd', '0903000002', 'info@festivalthreads.com', 3);
SET @PersonId = SCOPE_IDENTITY();
INSERT INTO VendorDetails (PersonId, StallName) VALUES (@PersonId, N'Festival Threads Merch');
INSERT INTO VendorCategories (PersonId, CategoryId)
SELECT @PersonId, Id FROM ProductCategories WHERE [Name] IN (N'T-Shirts', N'Posters', N'Accessories');
GO

-- Quick check (optional)
SELECT * FROM Persons;
GO
