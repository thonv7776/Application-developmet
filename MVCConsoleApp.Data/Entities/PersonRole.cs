namespace MVCConsoleApp.Data.Entities
{
    // One row of the PersonRoles table.
    // It only keeps data. It does not print anything.
    public class PersonRole
    {
        // The id of the role (1, 2 or 3).
        public int Id { get; set; }
        // The name of the role: Performer, Crew or Vendor.
        public string Name { get; set; } = string.Empty;
        // A short text about the role. It can be empty (null).
        public string? Description { get; set; }
    }
}
