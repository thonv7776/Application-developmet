# Music Festival Operations System (COMP1551)

## Requirements
- Visual Studio with .NET 10 and the Windows Forms workload
- SQL Server running in Docker (port 1433 published to the host)

## 1. Start SQL Server in Docker (first time only)
```
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=<YourStrong@Passw0rd>" -p 1433:1433 --name sqlserver -v sqldata:/var/opt/mssql -d mcr.microsoft.com/mssql/server:2022-latest
```
Next times: `docker start sqlserver`.

## 2. Create the database
Connect to `localhost,1433` (user `sa`, tick "Trust server certificate") with SSMS or Azure Data Studio.
Run `databasescheme.sql` first, then `sampledata.sql`.

## 3. Run the application
1. Open `MVCConsoleApp.Data/Common/Configs.cs` and put your sa password in `ConnectionString`.
2. Open `MVCConsoleApp.slnx` in Visual Studio.
3. Set `MVCConsoleApp.WindowsForm` as Startup Project and press F5.

## Project structure (MVC + 3 tiers)
| Project | Role | Content |
|---|---|---|
| MVCConsoleApp.Data | Model + Data Access layer | `Entities/` (Person, Performer, Crew, Vendor, PersonRole), `Services/` (all SQL) |
| MVCConsoleApp.BusinessLogic | Controller + Business layer | `PersonController`, `PersonValidator`, `PersonRoleController` |
| MVCConsoleApp.WindowsForm | View | `FormPerson` (list), `FormPersonEdit` (add / edit) |
