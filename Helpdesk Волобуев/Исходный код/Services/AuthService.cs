using System.Data.SqlClient;
using HelpDesk.Data;
using HelpDesk.Helpers;
using HelpDesk.Models;

namespace HelpDesk.Services
{
    public class AuthService
    {
        public User Authenticate(string login, string password)
        {
            const string query = @"SELECT u.Id, u.Login, u.PasswordHash, u.FullName,
                    u.RoleId, r.Name, u.IsActive
                FROM dbo.Users AS u
                INNER JOIN dbo.Roles AS r ON r.Id = u.RoleId
                WHERE u.Login = @Login";

            using (var connection = Database.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Login", login);
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read() || !reader.GetBoolean(6) ||
                        !PasswordHasher.Verify(password, reader.GetString(2)))
                    {
                        return null;
                    }

                    return new User
                    {
                        Id = reader.GetInt32(0),
                        Login = reader.GetString(1),
                        FullName = reader.GetString(3),
                        RoleId = reader.GetInt32(4),
                        RoleName = reader.GetString(5),
                        IsActive = true
                    };
                }
            }
        }
    }
}
