using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using TravelPlannerApp.Models;

namespace TravelPlannerApp.Data
{
    // Модели вспомогательных сущностей для деталей поездки
    public class RouteItem
    {
        public int RouteID { get; set; }
        public int TripID { get; set; }
        public string PlaceName { get; set; }
        public DateTime VisitDate { get; set; }
        public string Notes { get; set; }
        public bool IsVisited { get; set; }
    }

    public class ChecklistItemModel
    {
        public int ItemID { get; set; }
        public int TripID { get; set; }
        public string ItemName { get; set; }
        public bool IsCompleted { get; set; }
    }

    public class ExpenseItem
    {
        public int ExpenseID { get; set; }
        public int TripID { get; set; }
        public string Category { get; set; }
        public decimal Amount { get; set; }
        public DateTime ExpenseDate { get; set; }
        public string Description { get; set; }
    }

    public class DatabaseHelper
    {
        // Строка подключения к вашей базе данных в SSMS
        private readonly string connectionString = @"Server=.\SQLEXPRESS;Database=TravelPlannerDB;Integrated Security=true;";

        // 1. Метод получения всех поездок из базы
        public List<Trip> GetAllTrips()
        {
            var trips = new List<Trip>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT TripID, Title, Destination, StartDate, EndDate, Budget, ImagePath FROM Trips";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            trips.Add(new Trip
                            {
                                TripID = reader.GetInt32(0),
                                Title = reader.GetString(1),
                                Destination = reader.GetString(2),
                                StartDate = reader.GetDateTime(3),
                                EndDate = reader.GetDateTime(4),
                                Budget = reader.GetDecimal(5),
                                ImagePath = reader.IsDBNull(6) ? null : reader.GetString(6)
                            });
                        }
                    }
                }
            }

            return trips;
        }

        // 2. Получить маршруты поездки
        public List<RouteItem> GetRoutes(int tripID)
        {
            var list = new List<RouteItem>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT RouteID, TripID, PlaceName, VisitDate, Notes, IsVisited FROM Routes WHERE TripID = @TripID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TripID", tripID);
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new RouteItem
                            {
                                RouteID = r.GetInt32(0),
                                TripID = r.GetInt32(1),
                                PlaceName = r.GetString(2),
                                VisitDate = r.GetDateTime(3),
                                Notes = r.IsDBNull(4) ? "" : r.GetString(4),
                                IsVisited = r.GetBoolean(5)
                            });
                        }
                    }
                }
            }
            return list;
        }

        // Добавить маршрут
        public void AddRoute(int tripID, string place, DateTime date, string notes)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO Routes (TripID, PlaceName, VisitDate, Notes) VALUES (@TripID, @Place, @Date, @Notes)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TripID", tripID);
                    cmd.Parameters.AddWithValue("@Place", place);
                    cmd.Parameters.AddWithValue("@Date", date);
                    cmd.Parameters.AddWithValue("@Notes", (object)notes ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Обновить маршрут
        public void UpdateRoute(int routeId, string place, DateTime date, string notes)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE Routes SET PlaceName = @Place, VisitDate = @Date, Notes = @Notes WHERE RouteID = @RouteID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RouteID", routeId);
                    cmd.Parameters.AddWithValue("@Place", place);
                    cmd.Parameters.AddWithValue("@Date", date);
                    cmd.Parameters.AddWithValue("@Notes", (object)notes ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Удалить маршрут
        public void DeleteRoute(int routeId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Routes WHERE RouteID = @RouteID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RouteID", routeId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // 3. Получить чек-лист
        public List<ChecklistItemModel> GetChecklist(int tripID)
        {
            var list = new List<ChecklistItemModel>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT ItemID, TripID, ItemName, IsCompleted FROM ChecklistItems WHERE TripID = @TripID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TripID", tripID);
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new ChecklistItemModel
                            {
                                ItemID = r.GetInt32(0),
                                TripID = r.GetInt32(1),
                                ItemName = r.GetString(2),
                                IsCompleted = r.GetBoolean(3)
                            });
                        }
                    }
                }
            }
            return list;
        }

        // Добавить пункт чек-листа
        public void AddChecklistItem(int tripID, string itemName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO ChecklistItems (TripID, ItemName, IsCompleted) VALUES (@TripID, @ItemName, 0)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TripID", tripID);
                    cmd.Parameters.AddWithValue("@ItemName", itemName);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Обновить название пункта чек-листа
        public void UpdateChecklistItemName(int itemId, string itemName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE ChecklistItems SET ItemName = @ItemName WHERE ItemID = @ItemID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ItemID", itemId);
                    cmd.Parameters.AddWithValue("@ItemName", itemName);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Удалить пункт чек-листа
        public void DeleteChecklistItem(int itemId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM ChecklistItems WHERE ItemID = @ItemID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ItemID", itemId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Обновить статус чек-листа (галочка)
        public void UpdateChecklistItemStatus(int itemId, bool isCompleted)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE ChecklistItems SET IsCompleted = @Status WHERE ItemID = @ItemID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Status", isCompleted);
                    cmd.Parameters.AddWithValue("@ItemID", itemId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // 4. Получить расходы
        public List<ExpenseItem> GetExpenses(int tripID)
        {
            var list = new List<ExpenseItem>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT ExpenseID, TripID, Category, Amount, ExpenseDate, Description FROM Expenses WHERE TripID = @TripID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TripID", tripID);
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new ExpenseItem
                            {
                                ExpenseID = r.GetInt32(0),
                                TripID = r.GetInt32(1),
                                Category = r.GetString(2),
                                Amount = r.GetDecimal(3),
                                ExpenseDate = r.GetDateTime(4),
                                Description = r.IsDBNull(5) ? "" : r.GetString(5)
                            });
                        }
                    }
                }
            }
            return list;
        }

        // Добавить расход
        public void AddExpense(int tripID, string category, decimal amount, DateTime date, string desc)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO Expenses (TripID, Category, Amount, ExpenseDate, Description) VALUES (@TripID, @Category, @Amount, @Date, @Desc)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TripID", tripID);
                    cmd.Parameters.AddWithValue("@Category", category);
                    cmd.Parameters.AddWithValue("@Amount", amount);
                    cmd.Parameters.AddWithValue("@Date", date);
                    cmd.Parameters.AddWithValue("@Desc", (object)desc ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Обновить расход
        public void UpdateExpense(int expenseId, string category, decimal amount, DateTime date, string desc)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE Expenses SET Category = @Category, Amount = @Amount, ExpenseDate = @Date, Description = @Desc WHERE ExpenseID = @ExpenseID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ExpenseID", expenseId);
                    cmd.Parameters.AddWithValue("@Category", category);
                    cmd.Parameters.AddWithValue("@Amount", amount);
                    cmd.Parameters.AddWithValue("@Date", date);
                    cmd.Parameters.AddWithValue("@Desc", (object)desc ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Удалить расход
        public void DeleteExpense(int expenseId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Expenses WHERE ExpenseID = @ExpenseID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ExpenseID", expenseId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteTrip(int tripId)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = @"
            DELETE FROM Routes WHERE TripID = @TripID;
            DELETE FROM ChecklistItems WHERE TripID = @TripID;
            DELETE FROM Expenses WHERE TripID = @TripID;
            DELETE FROM Trips WHERE TripID = @TripID;";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TripID", tripId);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void AddTrip(string title, string destination, DateTime startDate, DateTime endDate, decimal budget, string imagePath)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "INSERT INTO Trips (Title, Destination, StartDate, EndDate, Budget, ImagePath) VALUES (@Title, @Destination, @StartDate, @EndDate, @Budget, @ImagePath)";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Title", title);
                    command.Parameters.AddWithValue("@Destination", destination);
                    command.Parameters.AddWithValue("@StartDate", startDate);
                    command.Parameters.AddWithValue("@EndDate", endDate);
                    command.Parameters.AddWithValue("@Budget", budget);
                    // Если путь пустой, записываем NULL или пустую строку
                    command.Parameters.AddWithValue("@ImagePath", string.IsNullOrEmpty(imagePath) ? (object)DBNull.Value : imagePath);

                    command.ExecuteNonQuery();
                }
            }
        }
    }
}