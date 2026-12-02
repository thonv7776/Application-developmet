using System.Globalization;

namespace MVCConsoleApp.Data.Entities
{
    // A performer is an artist or a DJ.
    // ': Person' means that Performer is a child of Person (inheritance).
    // It has everything of Person, plus a fee and genres.
    public class Performer : Person
    {
        // Private field for the fee.
        private decimal _fee;

        // Constructor: it runs when we write new Performer().
        // It gives the role of a performer to the object.
        public Performer()
        {
            PersonRoleId = Common.RoleIds.Performer;
            PersonRoleName = "Performer";
        }

        // The fee of the performer. The 'set' part does the check.
        public decimal Fee
        {
            get { return _fee; }
            set
            {
                // A fee can not be negative.
                if (value < 0)
                    throw new ArgumentException("Fee must not be negative.");
                // The fee is good, so save it.
                _fee = value;
            }
        }

        // A performer can have more than one genre.
        // Example: Rock, Pop.
        public List<string> Genres { get; set; } = new List<string>();

        // 'override' means that this class writes its own version of GetDetails().
        // This is polymorphism.
        public override string GetDetails()
        {
            // Example: Fee: 5000.00 | Genres: Rock, Pop
            return "Fee: " + Fee.ToString("0.00", CultureInfo.InvariantCulture)
                 + " | Genres: " + string.Join(", ", Genres);
        }
    }
}
