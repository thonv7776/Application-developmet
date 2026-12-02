using MVCConsoleApp.Data.Entities;
using System.Globalization;

namespace MVCConsoleApp.BusinessLogic.Common
{
    // This class keeps the text that the user typed.
    // The Form fills it and gives it to the controller.
    // Everything is text here. The controller checks it later.
    public class PersonInput
    {
        // 0 means a new person.
        public int Id { get; set; }
        // 1 = Performer, 2 = Crew, 3 = Vendor.
        public int RoleId { get; set; }

        // Fields that every person has.
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;

        // Only for a Performer.
        public string Fee { get; set; } = string.Empty;
        // Genres are separated by commas. Example: Rock, Pop
        public string Genres { get; set; } = string.Empty;

        // Only for a Crew member.
        public string HourlyRate { get; set; } = string.Empty;
        // FullTime or PartTime.
        public string EmploymentType { get; set; } = string.Empty;
        public string WeeklyHours { get; set; } = string.Empty;

        // Only for a Vendor.
        public string StallName { get; set; } = string.Empty;
        // Categories are separated by commas.
        public string ProductCategories { get; set; } = string.Empty; // comma separated

        // Change a Person into text.
        // The edit window uses it to fill the boxes.
        public static PersonInput FromPerson(Person person)
        {
            // Copy the data that every person has.
            var input = new PersonInput
            {
                Id = person.Id,
                RoleId = person.PersonRoleId,
                FullName = person.FullName,
                Email = person.Email,
                Telephone = person.Telephone
            };

            // Copy the data of the role.
            if (person is Performer performer)
            {
                // Number to text, with 2 digits after the dot.
                input.Fee = performer.Fee.ToString("0.00", CultureInfo.InvariantCulture);
                // List to one text. Example: Rock, Pop
                input.Genres = string.Join(", ", performer.Genres);
            }
            else if (person is Crew crew)
            {
                input.HourlyRate = crew.HourlyRate.ToString("0.00", CultureInfo.InvariantCulture);
                input.EmploymentType = crew.EmploymentType.ToString();
                input.WeeklyHours = crew.WeeklyHours.ToString();
            }
            else if (person is Vendor vendor)
            {
                input.StallName = vendor.StallName;
                input.ProductCategories = string.Join(", ", vendor.ProductCategories);
            }
            // Give the text back.
            return input;
        }
    }
}
