namespace MVCConsoleApp.Data.Common
{
    // Settings of the program.
    // Right now it only has the database connection.
    public static class Configs
    {
        // The text that tells the program how to connect to SQL Server.
        // SQL Server runs in Docker, so the server is localhost and the port is 1433.
        // Put your own sa password instead of YOUR_PASSWORD.
        public const string ConnectionString =
            "Server=localhost,1433;Database=Comp1551Coursework;User Id=sa;Password=Th@nv7676;TrustServerCertificate=True;";
    }

    // The ids of the three roles.
    // They must be the same as the ids in the PersonRoles table.
    public static class RoleIds
    {
        // 1 = Performer
        public const int Performer = 1;
        // 2 = Crew
        public const int Crew = 2;
        // 3 = Vendor
        public const int Vendor = 3;
    }
}
