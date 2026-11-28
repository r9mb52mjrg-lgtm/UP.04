using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using HelpDesk.Models;

namespace HelpDesk.Data
{
    public class TicketRepository
    {
        public List<Ticket> GetAll()
        {
            const string query = @"SELECT t.Id, t.Title, t.Description,
                    t.CategoryId, c.Name, t.PriorityId, p.Name,
                    t.StatusId, s.Name, t.CreatedBy, u.FullName, t.AssignedTo
                FROM dbo.Tickets AS t
                INNER JOIN dbo.Categories AS c ON c.Id = t.CategoryId
                INNER JOIN dbo.Priorities AS p ON p.Id = t.PriorityId
                INNER JOIN dbo.Statuses AS s ON s.Id = t.StatusId
                INNER JOIN dbo.Users AS u ON u.Id = t.CreatedBy
                ORDER BY t.Id DESC";

            var tickets = new List<Ticket>();

            using (var connection = Database.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tickets.Add(new Ticket
                        {
                            Id = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            Description = reader.GetString(2),
                            CategoryId = reader.GetInt32(3),
                            Category = reader.GetString(4),
                            PriorityId = reader.GetInt32(5),
                            Priority = reader.GetString(6),
                            StatusId = reader.GetInt32(7),
                            Status = reader.GetString(8),
                            CreatedBy = reader.GetInt32(9),
                            Creator = reader.GetString(10),
                            AssignedTo = reader.IsDBNull(11) ? (int?)null : reader.GetInt32(11)
                        });
                    }
                }
            }

            return tickets;
        }

        public List<KeyValuePair<int, string>> Lookup(string table)
        {
            if (table != "Categories" && table != "Priorities" && table != "Statuses")
            {
                throw new ArgumentException("Недопустимый справочник");
            }

            var rows = new List<KeyValuePair<int, string>>();
            string query = "SELECT Id, Name FROM dbo." + table + " ORDER BY Id";

            using (var connection = Database.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        rows.Add(new KeyValuePair<int, string>(
                            reader.GetInt32(0), reader.GetString(1)));
                    }
                }
            }

            return rows;
        }

        public void Add(string title, string description, int categoryId,
            int priorityId, int userId)
        {
            const string query = @"INSERT dbo.Tickets
                    (Title, Description, CategoryId, PriorityId, StatusId, CreatedBy)
                VALUES
                    (@Title, @Description, @CategoryId, @PriorityId,
                    (SELECT Id FROM dbo.Statuses WHERE Name = N'Новая'), @UserId)";

            using (var connection = Database.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Title", title);
                command.Parameters.AddWithValue("@Description", description);
                command.Parameters.AddWithValue("@CategoryId", categoryId);
                command.Parameters.AddWithValue("@PriorityId", priorityId);
                command.Parameters.AddWithValue("@UserId", userId);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void Update(Ticket ticket)
        {
            const string query = @"UPDATE dbo.Tickets
                SET Title = @Title,
                    Description = @Description,
                    CategoryId = @CategoryId,
                    PriorityId = @PriorityId,
                    StatusId = @StatusId
                WHERE Id = @Id";

            using (var connection = Database.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Title", ticket.Title);
                command.Parameters.AddWithValue("@Description", ticket.Description);
                command.Parameters.AddWithValue("@CategoryId", ticket.CategoryId);
                command.Parameters.AddWithValue("@PriorityId", ticket.PriorityId);
                command.Parameters.AddWithValue("@StatusId", ticket.StatusId);
                command.Parameters.AddWithValue("@Id", ticket.Id);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            const string query = "DELETE dbo.Tickets WHERE Id = @Id";

            using (var connection = Database.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}
