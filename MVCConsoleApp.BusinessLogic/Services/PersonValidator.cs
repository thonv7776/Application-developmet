using MVCConsoleApp.Data.Entities;

namespace MVCConsoleApp.BusinessLogic.Services
{
    // Business rules that need more than one field.
    // Rules for one field are in the setters of the entity classes.
    public static class PersonValidator
    {
        // Allowed weekly hours.
        public const int FullTimeMin = 25;
        public const int FullTimeMax = 40;
        public const int PartTimeMin = 1;
        public const int PartTimeMax = 24;

        // Check the person and return the list of problems.
        // An empty list means that the person is valid.
        public static List<string> Validate(Person person)
        {
            // All problems go in this list.
            var errors = new List<string>();

            // Performer rules.
            if (person is Performer performer)
            {
                // A performer needs at least one genre.
                if (performer.Genres.Count == 0)
                    errors.Add("A performer needs at least one genre.");
                // A genre name can not be too long.
                CheckNameLength(performer.Genres, "Genre", errors);
            }
            // Crew rules: the hours depend on the type of job.
            else if (person is Crew crew)
            {
                // Full time: 25 to 40 hours.
                if (crew.EmploymentType == EmploymentType.FullTime
                    && (crew.WeeklyHours < FullTimeMin || crew.WeeklyHours > FullTimeMax))
                {
                    errors.Add("Full time crew must work between " + FullTimeMin + " and " + FullTimeMax + " hours per week.");
                }
                // Part time: 1 to 24 hours.
                if (crew.EmploymentType == EmploymentType.PartTime
                    && (crew.WeeklyHours < PartTimeMin || crew.WeeklyHours > PartTimeMax))
                {
                    errors.Add("Part time crew must work between " + PartTimeMin + " and " + PartTimeMax + " hours per week.");
                }
            }
            // Vendor rules.
            else if (person is Vendor vendor)
            {
                // A vendor needs at least one category.
                if (vendor.ProductCategories.Count == 0)
                    errors.Add("A vendor needs at least one product category.");
                CheckNameLength(vendor.ProductCategories, "Product category", errors);
            }

            // Give the problems back.
            return errors;
        }

        // Check that no name is longer than 50 characters (the size of the database column).
        private static void CheckNameLength(List<string> names, string label, List<string> errors)
        {
            // Check every name.
            foreach (string name in names)
            {
                // Too long.
                if (name.Length > 50)
                    errors.Add(label + " \"" + name + "\" is longer than 50 characters.");
            }
        }
    }
}
