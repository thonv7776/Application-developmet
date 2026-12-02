using MVCConsoleApp.BusinessLogic.Common;
using MVCConsoleApp.Data.Common;
using MVCConsoleApp.Data.Entities;
using MVCConsoleApp.Data.Services;
using System.Globalization;

namespace MVCConsoleApp.BusinessLogic.Services
{
    // This class sits between the Forms and the database.
    // It takes the text from the Form, checks it, and calls PersonService.
    // There is no SQL here.
    public class PersonController
    {
        // The data layer object.
        private readonly PersonService _service;

        // Constructor: make the service.
        public PersonController()
        {
            _service = new PersonService();
        }

        // ----- Add, change, delete -----
        // Add a new person. Steps: build the object, check the rules, check the email, save.
        public OperationResult Create(PersonInput input)
        {
            // All problems go in this list.
            var errors = new List<string>();

            // Step 1: change the text into a Performer, Crew or Vendor.
            Person? person = BuildPerson(input, errors);
            // null means that the text was not good. Stop and show the problems.
            if (person == null) return OperationResult.Fail(errors);

            // Step 2: check the rules that need more than one field.
            errors.AddRange(PersonValidator.Validate(person));

            // Step 3: the email must not be used by another person.
            if (errors.Count == 0 && _service.EmailExists(person.Email, null))
                errors.Add("This email address already exists.");

            // If there is any problem, stop here.
            if (errors.Count > 0) return OperationResult.Fail(errors);

            // Step 4: save in the database.
            try
            {
                // Save the person. We get the new PersonID.
                int newId = _service.Create(person);
                // Tell the Form that it worked.
                return OperationResult.Ok("Record saved successfully. PersonID = " + newId, newId);
            }
            // A database error becomes a message. The program does not crash.
            catch (Exception ex)
            {
                // Tell the Form what went wrong.
                return OperationResult.Fail("Database error: " + ex.Message);
            }
        }

        // Change a person. input.Id is the PersonID.
        public OperationResult Update(PersonInput input)
        {
            // Same steps as Add. Only the email check is different.
            var errors = new List<string>();

            Person? person = BuildPerson(input, errors);
            if (person == null) return OperationResult.Fail(errors);

            errors.AddRange(PersonValidator.Validate(person));

            // The person can keep his or her own email, so we skip his or her own id.
            if (errors.Count == 0 && _service.EmailExists(person.Email, person.Id))
                errors.Add("This email address already exists.");

            if (errors.Count > 0) return OperationResult.Fail(errors);

            try
            {
                // false means that the PersonID does not exist.
                bool found = _service.Update(person);
                // The PersonID was not found.
                if (!found)
                    return OperationResult.Fail("No record with PersonID " + person.Id + " was found.");
                return OperationResult.Ok("Record updated successfully.");
            }
            // A database error becomes a message.
            catch (Exception ex)
            {
                return OperationResult.Fail("Database error: " + ex.Message);
            }
        }

        // Delete a person.
        // The Form asks 'Are you sure?' before it calls this method.
        public OperationResult Delete(int id)
        {
            try
            {
                // false means that the PersonID does not exist.
                bool deleted = _service.Delete(id);
                // The PersonID was not found.
                if (!deleted)
                    return OperationResult.Fail("No record with PersonID " + id + " was found.");
                return OperationResult.Ok("Record deleted successfully.");
            }
            // A database error becomes a message.
            catch (Exception ex)
            {
                return OperationResult.Fail("Database error: " + ex.Message);
            }
        }

        // ----- Read people -----
        // These methods do not catch errors. The Form shows a message if the database fails.
        public List<Person> GetAll()
        {
            // Just ask the data layer.
            return _service.GetAll();
        }

        // Get the people of one role.
        public List<Person> GetByRole(int roleId)
        {
            return _service.GetByRole(roleId);
        }

        // Get one person. Return null if the PersonID does not exist.
        public Person? GetById(int id)
        {
            return _service.GetById(id);
        }

        // Search by name or email. This is our extension feature.
        // roleId = null means all roles.
        public List<Person> Search(int? roleId, string? keyword)
        {
            return _service.Search(roleId, keyword);
        }

        // ----- Helper methods -----
        // Change the text of the user into a Performer, Crew or Vendor.
        // Every problem is added to the errors list, so the user sees all problems together.
        // If there is any problem, return null.
        private Person? BuildPerson(PersonInput input, List<string> errors)
        {
            // This variable keeps the new object.
            Person person;

            // Step 1: make the right child class.
            if (input.RoleId == RoleIds.Performer)
                person = BuildPerformer(input, errors);
            else if (input.RoleId == RoleIds.Crew)
                person = BuildCrew(input, errors);
            else if (input.RoleId == RoleIds.Vendor)
                person = BuildVendor(input, errors);
            else
            {
                errors.Add("Please select a role (Performer, Crew or Vendor).");
                return null;
            }

            // Step 2: set the data that every person has.
            person.Id = input.Id;
            Try(errors, () => person.FullName = input.FullName);
            Try(errors, () => person.Email = input.Email);
            Try(errors, () => person.Telephone = input.Telephone);

            // Step 3: if there is any problem, return null.
            return errors.Count > 0 ? null : person;
        }

        // Set the data of a performer: the fee and the genres.
        private Performer BuildPerformer(PersonInput input, List<string> errors)
        {
            var performer = new Performer();

            // First check that the text is a number.
            // Then the setter checks that it is not negative.
            if (TryParseDecimal(input.Fee, out decimal fee))
                Try(errors, () => performer.Fee = fee);
            else
                errors.Add("Fee must be a number such as 2500 or 2500.50 (use a dot for decimals).");

            // Change 'Rock, Pop' into a list.
            performer.Genres = SplitList(input.Genres);
            return performer;
        }

        // Set the data of a crew member.
        private Crew BuildCrew(PersonInput input, List<string> errors)
        {
            var crew = new Crew();

            if (TryParseDecimal(input.HourlyRate, out decimal rate))
                Try(errors, () => crew.HourlyRate = rate);
            else
                errors.Add("Hourly rate must be a number such as 15 or 15.50 (use a dot for decimals).");

            // TryParse changes the text into an enum value (true = ignore capital letters).
            // IsDefined blocks a number like 7.
            if (Enum.TryParse(input.EmploymentType, true, out EmploymentType type) && Enum.IsDefined(type))
                crew.EmploymentType = type;
            else
                errors.Add("Employment type must be FullTime or PartTime.");

            // WeeklyHours must be a whole number.
            if (int.TryParse(input.WeeklyHours, NumberStyles.None, CultureInfo.InvariantCulture, out int hours))
                Try(errors, () => crew.WeeklyHours = hours);
            else
                errors.Add("Weekly hours must be a whole number.");

            return crew;
        }

        // Set the data of a vendor.
        private Vendor BuildVendor(PersonInput input, List<string> errors)
        {
            var vendor = new Vendor();
            Try(errors, () => vendor.StallName = input.StallName);
            vendor.ProductCategories = SplitList(input.ProductCategories);
            return vendor;
        }

        // Run one assignment, for example: performer.Fee = fee.
        // If the setter says that the value is wrong, keep the message in the errors list.
        // Without this method we would write try/catch many times.
        private static void Try(List<string> errors, Action action)
        {
            try
            {
                // Run the assignment.
                action();
            }
            catch (ArgumentException ex)
            {
                // Keep the message of the setter.
                errors.Add(ex.Message);
            }
        }

        // Change text into a decimal number.
        // Only digits and one dot are allowed. Example: 2500.50
        // The dot is always the decimal separator, on any Windows language.
        private static bool TryParseDecimal(string text, out decimal value)
        {
            return decimal.TryParse(text.Trim(), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value);
        }

        // Change 'Rock, Pop,, rock' into ['Rock', 'Pop'].
        // It removes spaces, empty items and duplicates.
        private static List<string> SplitList(string text)
        {
            // The clean list.
            var result = new List<string>();
            // Split cuts the text at each comma.
            foreach (string item in text.Split(','))
            {
                // Remove the spaces at the start and the end.
                string name = item.Trim();
                // Skip empty items.
                if (name == "") continue;
                // Is the name already in the list? Capital letters do not matter.
                bool exists = result.Any(x => string.Equals(x, name, StringComparison.OrdinalIgnoreCase));
                // Add only new names.
                if (!exists) result.Add(name);
            }
            // Give the list back.
            return result;
        }
    }
}
