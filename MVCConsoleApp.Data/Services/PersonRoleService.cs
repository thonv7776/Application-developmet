using Microsoft.Data.SqlClient;
using MVCConsoleApp.Data.Common;
using MVCConsoleApp.Data.Entities;

namespace MVCConsoleApp.Data.Services
{
    // This class reads the roles from the database.
    // It only reads, because the three roles never change.
    public class PersonRoleService
    {
        // Get all roles (Performer, Crew, Vendor).
        public List<PersonRole> GetAll()
        {
            // The list that we will return.
            var results = new List<PersonRole>();

            // Connect to the database. 'using' closes the connection at the end.
            using (SqlConnection connection = new SqlConnection(Configs.ConnectionString))
            {
                // Open the connection.
                connection.Open();

                // The SQL text. We do not need parameters here.
                string query = "SELECT Id, [Name], [Description] FROM PersonRoles ORDER BY Id";
                // A SqlCommand sends the SQL text to SQL Server.
                using (SqlCommand command = new SqlCommand(query, connection))
                // The reader gives the rows of the result.
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    // Go to the next row. Stop when there are no more rows.
                    while (reader.Read())
                    {
                        // Make a PersonRole from the row and add it to the list.
                        results.Add(new PersonRole
                        {
                            // Read each column by its name.
                            Id = reader.GetInt32(reader.GetOrdinal("Id")),
                            Name = reader.GetString(reader.GetOrdinal("Name")),
                            // The description can be empty in the database, so check it first.
                            Description = reader.IsDBNull(reader.GetOrdinal("Description"))
                                            ? null
                                            : reader.GetString(reader.GetOrdinal("Description"))
                        });
                    }
                }
            }
            // Give the list back.
            return results;
        }

        // Find one role by its id. Return null if it does not exist.
        public PersonRole? GetById(int id)
        {
            // There are only 3 roles, so a simple loop is enough.
            foreach (PersonRole role in GetAll())
            {
                if (role.Id == id) return role;
            }
            // No role has this id.
            return null;
        }
    }
}
