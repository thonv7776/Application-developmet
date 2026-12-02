using System.Globalization;

namespace MVCConsoleApp.Data.Entities
{
    // A crew member works on stage, sound, light or security, or is a volunteer.
    // It is a child of Person.
    public class Crew : Person
    {
        // Private fields for the hourly rate and the weekly hours.
        private decimal _hourlyRate;
        private int _weeklyHours;

        // Constructor: it gives the role of a crew member to the object.
        public Crew()
        {
            PersonRoleId = Common.RoleIds.Crew;
            PersonRoleName = "Crew";
        }

        // The money for one hour of work.
        public decimal HourlyRate
        {
            get { return _hourlyRate; }
            set
            {
                // The rate must be more than 0.
                if (value <= 0)
                    throw new ArgumentException("Hourly rate must be greater than 0.");
                // The rate is good, so save it.
                _hourlyRate = value;
            }
        }

        // FullTime or PartTime.
        // The enum has only these two values, so we do not check it again.
        public EmploymentType EmploymentType { get; set; } = EmploymentType.FullTime;

        // How many hours the person works in one week.
        public int WeeklyHours
        {
            get { return _weeklyHours; }
            set
            {
                // Only a basic check here (1 to 40 hours).
                // PersonValidator checks the exact range for FullTime and PartTime.
                if (value < 1 || value > 40)
                    throw new ArgumentException("Weekly hours must be between 1 and 40.");
                // The hours are good, so save them.
                _weeklyHours = value;
            }
        }

        // Our own version of GetDetails() (polymorphism).
        public override string GetDetails()
        {
            // Example: FullTime | 38 h/week | Rate: 18.50/h
            return EmploymentType + " | " + WeeklyHours + " h/week | Rate: "
                 + HourlyRate.ToString("0.00", CultureInfo.InvariantCulture) + "/h";
        }
    }
}
