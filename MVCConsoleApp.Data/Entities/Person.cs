namespace MVCConsoleApp.Data.Entities
{
    // The parent class of Performer, Crew and Vendor.
    // It keeps the data that every person has.
    // 'abstract' means that we can not write new Person(). We create a child class.
    public abstract class Person
    {
        // Private fields keep the real values.
        // Other classes can not change them directly.
        private string _fullName = string.Empty;
        private string _telephone = string.Empty;
        private string _email = string.Empty;

        // The PersonID. The database creates it, so there is no check.
        public int Id { get; set; }

        // The name. The 'set' part checks the value before it saves it.
        public string FullName
        {
            // 'get' gives the value.
            get { return _fullName; }
            // 'set' runs when we give a new value.
            set
            {
                // The name can not be empty.
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Full name must not be empty.");
                // The database column has only 75 characters.
                if (value.Trim().Length > 75)
                    throw new ArgumentException("Full name must not be longer than 75 characters.");
                // The value is good. Remove the spaces at the start and the end, then save it.
                _fullName = value.Trim();
            }
        }

        // The telephone. It must have 10 or 11 digits.
        public string Telephone
        {
            get { return _telephone; }
            set
            {
                // If the value is null, use an empty text.
                string phone = value == null ? "" : value.Trim();

                // Wrong length, or a character that is not a digit.
                if (phone.Length < 10 || phone.Length > 11 || !phone.All(char.IsDigit))
                    throw new ArgumentException("Telephone must contain 10 or 11 digits.");

                // The telephone is good, so save it.
                _telephone = phone;
            }
        }

        // The email. It must have the @ character.
        public string Email
        {
            get { return _email; }
            set
            {
                // Empty, too long, or no @ character.
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length > 100 || !value.Contains("@"))
                    throw new ArgumentException("Email must contain the @ character (example: name@example.com).");

                // The email is good, so save it.
                _email = value.Trim();
            }
        }

        // The role of the person. The child class sets these two values.
        public int PersonRoleId { get; set; }
        // The name of the role: Performer, Crew or Vendor.
        public string? PersonRoleName { get; set; }

        // The table shows this text in the Details column.
        // Each child class gives its own text (polymorphism).
        public string Details
        {
            get { return GetDetails(); }
        }

        // No code here. Every child class must write its own GetDetails().
        public abstract string GetDetails();

    }
}
