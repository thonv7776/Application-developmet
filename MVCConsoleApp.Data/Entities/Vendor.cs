namespace MVCConsoleApp.Data.Entities
{
    // A vendor has a stall for food or merchandise.
    // It is a child of Person.
    public class Vendor : Person
    {
        // Private field for the stall name.
        private string _stallName = string.Empty;

        // Constructor: it gives the role of a vendor to the object.
        public Vendor()
        {
            PersonRoleId = Common.RoleIds.Vendor;
            PersonRoleName = "Vendor";
        }

        // The name of the stall. The 'set' part does the check.
        public string StallName
        {
            get { return _stallName; }
            set
            {
                // The stall name can not be empty.
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Stall name must not be empty.");
                // The database column has only 100 characters.
                if (value.Trim().Length > 100)
                    throw new ArgumentException("Stall name must not be longer than 100 characters.");
                // The name is good, so save it.
                _stallName = value.Trim();
            }
        }

        // A vendor can sell more than one category.
        // Example: Food, Drinks, Snacks.
        public List<string> ProductCategories { get; set; } = new List<string>();

        // Our own version of GetDetails() (polymorphism).
        public override string GetDetails()
        {
            // Example: Stall: Pizza Stand | Categories: Food, Drinks
            return "Stall: " + StallName + " | Categories: " + string.Join(", ", ProductCategories);
        }
    }
}
