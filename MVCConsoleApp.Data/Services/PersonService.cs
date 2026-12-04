using Microsoft.Data.SqlClient;
using MVCConsoleApp.Data.Common;
using MVCConsoleApp.Data.Entities;
using System.Data;

namespace MVCConsoleApp.Data.Services
{
    // This class talks to the database.
    // All the SQL of the program is here. No other class has SQL.
    // It does not show messages. If something fails, it passes the error up.
    public class PersonService
    {

        // ----- Add a new person -----
        // Save the person and give back the new PersonID.
        public int Create(Person person)
        {
            // Connect to the database. 'using' closes the connection at the end.
            using (SqlConnection connection = new SqlConnection(Configs.ConnectionString))
            {
                // Open the connection.
                connection.Open();
                // A transaction keeps several SQL commands together.
                // Either all of them work (Commit) or none of them (Rollback).
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    // Try to save. If there is an error, go to catch.
                    try
                    {
                        // Step 1: save the common data. OUTPUT INSERTED.Id gives us the new id.
                        string query = @"INSERT INTO Persons (FullName, Telephone, Email, RoleId)
                                         OUTPUT INSERTED.Id
                                         VALUES (@FullName, @Telephone, @Email, @RoleId);";
                        // A SqlCommand sends one SQL text to SQL Server.
                        using (SqlCommand command = new SqlCommand(query, connection, transaction))
                        {
                            // Send the values with parameters. This stops SQL injection.
                            AddCommonParameters(command, person);
                            // RoleId says if the person is a Performer, Crew or Vendor.
                            command.Parameters.Add("@RoleId", SqlDbType.Int).Value = person.PersonRoleId;
                            // ExecuteScalar gives one value: the new PersonID.
                            person.Id = Convert.ToInt32(command.ExecuteScalar());
                        }

                        // Step 2: save the data of the role (fee, hourly rate, stall, genres...).
                        SaveRoleDetails(connection, transaction, person);

                        // All good: save the changes for real.
                        transaction.Commit();
                        return person.Id;
                    }
                    // Error: cancel all the changes and pass the error up.
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // ----- Read people -----
        // Get all people.
        public List<Person> GetAll()
        {
            // No filter: all three values are null.
            return Query(null, null, null);
        }

        // Get only the people of one role.
        public List<Person> GetByRole(int roleId)
        {
            // Filter by role only.
            return Query(roleId, null, null);
        }

        // Get one person by PersonID. Return null if it does not exist.
        public Person? GetById(int id)
        {
            // Filter by id only. The list has 0 or 1 person.
            List<Person> list = Query(null, id, null);
            // An empty list means that there is no person with this id.
            return list.Count > 0 ? list[0] : null;
        }

        // Search by name or email (partial match).
        // roleId = null means all roles.
        public List<Person> Search(int? roleId, string? keyword)
        {
            // Empty text means: do not search by text.
            if (string.IsNullOrWhiteSpace(keyword)) keyword = null;
            // Use the role filter and the text together.
            return Query(roleId, null, keyword);
        }

        // Check if another person already uses this email.
        // excludeId is the person that we edit. He or she can keep the same email.
        public bool EmailExists(string email, int? excludeId)
        {
            using (SqlConnection connection = new SqlConnection(Configs.ConnectionString))
            {
                connection.Open();

                // Count the other people that have this email.
                string query = @"SELECT COUNT(1) FROM Persons
                                 WHERE Email = @Email AND (@ExcludeId IS NULL OR Id <> @ExcludeId);";
                // Send the SQL text to SQL Server.
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Send the email as a parameter.
                    command.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = email;
                    // ToDb changes null to a value that SQL Server understands.
                    command.Parameters.Add("@ExcludeId", SqlDbType.Int).Value = ToDb(excludeId);
                    // More than 0 means that the email is already used.
                    return Convert.ToInt32(command.ExecuteScalar()) > 0;
                }
            }
        }

        // ----- Change a person -----
        // Save the new data of a person. Return false if the PersonID does not exist.
        // The role can not be changed.
        public bool Update(Person person)
        {
            using (SqlConnection connection = new SqlConnection(Configs.ConnectionString))
            {
                connection.Open();
                // A transaction again, because we change more than one table.
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Step 1: change the common data.
                        string query = @"UPDATE Persons
                                         SET FullName = @FullName, Telephone = @Telephone, Email = @Email
                                         WHERE Id = @Id;";
                        int rows;
                        using (SqlCommand command = new SqlCommand(query, connection, transaction))
                        {
                            AddCommonParameters(command, person);
                            // Which person to change.
                            command.Parameters.Add("@Id", SqlDbType.Int).Value = person.Id;
                            // ExecuteNonQuery runs UPDATE, INSERT or DELETE. It gives the number of rows that changed.
                            rows = command.ExecuteNonQuery();
                        }

                        // 0 rows changed: this PersonID does not exist.
                        if (rows == 0)
                        {
                            transaction.Rollback();
                            // Stop here and say: not found.
                            return false;
                        }

                        // Step 2: delete the old data of the role.
                        // The genre and category links are deleted too (ON DELETE CASCADE).
                        DeleteRoleDetails(connection, transaction, person.Id);
                        // Step 3: save the new data of the role.
                        SaveRoleDetails(connection, transaction, person);

                        // All good: save the changes for real.
                        transaction.Commit();
                        // The person was changed.
                        return true;
                    }
                    // Error: cancel all the changes and pass the error up.
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // ----- Delete a person -----
        // Delete a person by PersonID. Return false if the PersonID does not exist.
        public bool Delete(int id)
        {
            using (SqlConnection connection = new SqlConnection(Configs.ConnectionString))
            {
                connection.Open();

                // Only the Persons row is deleted here. The other tables follow by ON DELETE CASCADE.
                string query = "DELETE FROM Persons WHERE Id = @Id;";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // The id of the person to delete.
                    command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    // More than 0 deleted rows means: it worked.
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }   

        // ----- Helper methods (only this class uses them) -----
        // One SELECT used by GetAll, GetByRole, GetById and Search.
        // If a parameter is null, that filter is not used.
        private List<Person> Query(int? roleId, int? id, string? keyword)
        {
            // The list that we will return.
            var results = new List<Person>();
            // A dictionary finds a person by PersonID very fast.
            // We use it later to add the genres and the categories.
            var byId = new Dictionary<int, Person>();

            using (SqlConnection connection = new SqlConnection(Configs.ConnectionString))
            {
                connection.Open();

                // LEFT JOIN: a person has data in only one of the three detail tables.
                // The columns of the other two tables are empty (NULL).
                string query = @"SELECT p.Id, p.FullName, p.Email, p.Telephone, p.RoleId, r.[Name] AS RoleName,
                                        pd.Fee,
                                        cd.HourlyRate, cd.EmploymentType, cd.WeeklyHours,
                                        vd.StallName
                                 FROM Persons AS p
                                 JOIN PersonRoles AS r ON r.Id = p.RoleId
                                 LEFT JOIN PerformerDetails AS pd ON pd.PersonId = p.Id
                                 LEFT JOIN CrewDetails      AS cd ON cd.PersonId = p.Id
                                 LEFT JOIN VendorDetails    AS vd ON vd.PersonId = p.Id
                                 WHERE (@RoleId IS NULL OR p.RoleId = @RoleId)
                                   AND (@Id IS NULL OR p.Id = @Id)
                                   AND (@Keyword IS NULL OR p.FullName LIKE @Keyword OR p.Email LIKE @Keyword)
                                 ORDER BY p.Id;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // A filter that is not used is sent as NULL.
                    command.Parameters.Add("@RoleId", SqlDbType.Int).Value = ToDb(roleId);
                    command.Parameters.Add("@Id", SqlDbType.Int).Value = ToDb(id);
                    // Add % at the start and the end, so the search finds a part of the text.
                    command.Parameters.Add("@Keyword", SqlDbType.NVarChar, 120).Value =
                        keyword == null ? DBNull.Value : "%" + keyword.Trim() + "%";

                    // The reader goes through the result row by row.
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        // One loop = one person.
                        while (reader.Read())
                        {
                            // GetOrdinal finds the column by its name.
                            int roleIdValue = reader.GetInt32(reader.GetOrdinal("RoleId"));

                            // We do not know yet if this row is a Performer, a Crew or a Vendor.
                            Person person;
                            // Make the right child class for this role.
                            if (roleIdValue == RoleIds.Performer)
                            {
                                // Make a Performer and set its fee.
                                person = new Performer
                                {
                                    Fee = reader.GetDecimal(reader.GetOrdinal("Fee"))
                                };
                            }
                            else if (roleIdValue == RoleIds.Crew)
                            {
                                // Make a Crew member.
                                person = new Crew
                                {
                                    HourlyRate = reader.GetDecimal(reader.GetOrdinal("HourlyRate")),
                                    WeeklyHours = reader.GetInt32(reader.GetOrdinal("WeeklyHours")),
                                    EmploymentType = Enum.Parse<EmploymentType>(
                                        reader.GetString(reader.GetOrdinal("EmploymentType")))
                                };
                            }
                            else
                            {
                                // Make a Vendor.
                                person = new Vendor
                                {
                                    StallName = reader.GetString(reader.GetOrdinal("StallName"))
                                };
                            }

                            // Now set the data that every person has.
                            person.Id = reader.GetInt32(reader.GetOrdinal("Id"));
                            person.FullName = reader.GetString(reader.GetOrdinal("FullName"));
                            person.Email = reader.GetString(reader.GetOrdinal("Email"));
                            person.Telephone = reader.GetString(reader.GetOrdinal("Telephone"));
                            person.PersonRoleId = roleIdValue;
                            person.PersonRoleName = reader.GetString(reader.GetOrdinal("RoleName"));

                            // Add the person to the list and to the dictionary.
                            results.Add(person);
                            byId[person.Id] = person;
                        }
                    }

                    // The first reader is closed now, so we can run the next commands.
                    // Read the genres of the performers and the categories of the vendors.
                    if (byId.Count > 0)
                    {
                        // Genres of the performers.
                        LoadLinks(connection,
                            @"SELECT pg.PersonId, g.[Name]
                              FROM PerformerGenres AS pg JOIN Genres AS g ON g.Id = pg.GenreId
                              ORDER BY g.[Name]",
                            byId, true);

                        // Categories of the vendors.
                        LoadLinks(connection,
                            @"SELECT vc.PersonId, c.[Name]
                              FROM VendorCategories AS vc JOIN ProductCategories AS c ON c.Id = vc.CategoryId
                              ORDER BY c.[Name]",
                            byId, false);
                    }
                }
            }
            return results;
        }

        // Read the genres or the categories from a link table.
        // isGenre = true: add them to the performer. false: add them to the vendor.
        private void LoadLinks(SqlConnection connection, string query, Dictionary<int, Person> byId, bool isGenre)
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    // Column 0 is the PersonId. Column 1 is the name.
                    int personId = reader.GetInt32(0);
                    string name = reader.GetString(1);

                    // Find the person in the dictionary. Skip him or her if he or she is not in this result.
                    if (!byId.TryGetValue(personId, out Person? person)) continue;

                    // 'is' checks the real type of the object.
                    if (isGenre && person is Performer performer)
                        // Add the genre to the performer.
                        performer.Genres.Add(name);
                    else if (!isGenre && person is Vendor vendor)
                        // Add the category to the vendor.
                        vendor.ProductCategories.Add(name);
                }
            }
        }

        // Add the three parameters that Create and Update both use.
        private void AddCommonParameters(SqlCommand command, Person person)
        {
            // The sizes (75, 15, 100) are the same as the database columns.
            command.Parameters.Add("@FullName", SqlDbType.NVarChar, 75).Value = person.FullName;
            command.Parameters.Add("@Telephone", SqlDbType.VarChar, 15).Value = person.Telephone;
            command.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = person.Email;
        }

        // Save the data of the role.
        // 'person is Performer performer' checks the type and gives us a Performer variable.
        private void SaveRoleDetails(SqlConnection connection, SqlTransaction transaction, Person person)
        {
            // A performer: save the fee, then the genres.
            if (person is Performer performer)
            {
                using (SqlCommand command = new SqlCommand(
                    "INSERT INTO PerformerDetails (PersonId, Fee) VALUES (@PersonId, @Fee);",
                    connection, transaction))
                {
                    // PersonId links this row to the row in the Persons table.
                    command.Parameters.Add("@PersonId", SqlDbType.Int).Value = performer.Id;
                    // DECIMAL(10,2) = up to 10 digits, with 2 digits after the dot.
                    AddDecimal(command, "@Fee", performer.Fee, 10, 2);
                    command.ExecuteNonQuery();
                }
                // Save the genres of the performer.
                SaveLinks(connection, transaction, performer.Id, performer.Genres, "Genres", "PerformerGenres", "GenreId");
            }
            // A crew member: save hourly rate, employment type and weekly hours.
            else if (person is Crew crew)
            {
                using (SqlCommand command = new SqlCommand(
                    @"INSERT INTO CrewDetails (PersonId, HourlyRate, EmploymentType, WeeklyHours)
                      VALUES (@PersonId, @HourlyRate, @EmploymentType, @WeeklyHours);",
                    connection, transaction))
                {
                    command.Parameters.Add("@PersonId", SqlDbType.Int).Value = crew.Id;
                    AddDecimal(command, "@HourlyRate", crew.HourlyRate, 8, 2);
                    command.Parameters.Add("@EmploymentType", SqlDbType.VarChar, 10).Value = crew.EmploymentType.ToString();
                    command.Parameters.Add("@WeeklyHours", SqlDbType.Int).Value = crew.WeeklyHours;
                    command.ExecuteNonQuery();
                }
            }
            // A vendor: save the stall name, then the categories.
            else if (person is Vendor vendor)
            {
                using (SqlCommand command = new SqlCommand(
                    "INSERT INTO VendorDetails (PersonId, StallName) VALUES (@PersonId, @StallName);",
                    connection, transaction))
                {
                    command.Parameters.Add("@PersonId", SqlDbType.Int).Value = vendor.Id;
                    command.Parameters.Add("@StallName", SqlDbType.NVarChar, 100).Value = vendor.StallName;
                    command.ExecuteNonQuery();
                }
                // Save the product categories of the vendor.
                SaveLinks(connection, transaction, vendor.Id, vendor.ProductCategories, "ProductCategories", "VendorCategories", "CategoryId");
            }
        }

        // Link a person to a list of genres (or categories).
        // If a name is new, add it to the lookup table first.
        // The table names come from our code, not from the user, so this is safe.
        private void SaveLinks(SqlConnection connection, SqlTransaction transaction, int personId,
                               List<string> names, string lookupTable, string linkTable, string linkColumn)
        {
            string query =
                "IF NOT EXISTS (SELECT 1 FROM " + lookupTable + " WHERE [Name] = @Name) " +
                "    INSERT INTO " + lookupTable + " ([Name]) VALUES (@Name); " +
                "INSERT INTO " + linkTable + " (PersonId, " + linkColumn + ") " +
                "SELECT @PersonId, Id FROM " + lookupTable + " WHERE [Name] = @Name;";

            // One SQL command for each name.
            foreach (string name in names)
            {
                using (SqlCommand command = new SqlCommand(query, connection, transaction))
                {
                    command.Parameters.Add("@PersonId", SqlDbType.Int).Value = personId;
                    command.Parameters.Add("@Name", SqlDbType.NVarChar, 50).Value = name;
                    command.ExecuteNonQuery();
                }
            }
        }

        // Delete the role data of a person.
        // Only one of the three tables has a row for this person.
        private void DeleteRoleDetails(SqlConnection connection, SqlTransaction transaction, int personId)
        {
            string query = @"DELETE FROM PerformerDetails WHERE PersonId = @PersonId;
                             DELETE FROM CrewDetails      WHERE PersonId = @PersonId;
                             DELETE FROM VendorDetails    WHERE PersonId = @PersonId;";
            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.Add("@PersonId", SqlDbType.Int).Value = personId;
                command.ExecuteNonQuery();
            }
        }

        // A decimal parameter needs precision and scale.
        // Without them, SQL Server can round 18.50 to 18 or 19.
        private void AddDecimal(SqlCommand command, string name, decimal value, byte precision, byte scale)
        {
            SqlParameter parameter = command.Parameters.Add(name, SqlDbType.Decimal);
            parameter.Precision = precision;
            parameter.Scale = scale;
            parameter.Value = value;
        }

        // SQL Server does not know null. Change it to DBNull.Value.
        private static object ToDb(object? value)
        {
            // '??' means: use the left value, or the right value if the left one is null.
            return value ?? DBNull.Value;
        }
    }
}
