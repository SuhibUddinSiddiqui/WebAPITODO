
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using TodoBackend;
using TodoBackend.Model;

namespace TodoBackend.Repositories
{
    public class TodoRepository
    {
        private readonly DatabaseConnection _db;

        public TodoRepository()
        {
            _db = DatabaseConnection.Instance;
        }

        // Create table if not exists
        public void InitializeDatabase()
        {
            string createTableQuery = @"
            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'TodoItems')
            BEGIN
                CREATE TABLE TodoItems (
                    Id INT PRIMARY KEY IDENTITY(1,1),
                    Title NVARCHAR(500) NOT NULL,
                    Deadline DATETIME NULL,
                    IsCompleted BIT NOT NULL DEFAULT 0,
                    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
                )
            END";

            _db.ExecuteNonQuery(createTableQuery);
        }

        // Get all todos
        public List<TodoItem> GetAll()
        {
            List<TodoItem> todos = new List<TodoItem>();
            string query = "SELECT Id, Title, Deadline, IsCompleted, CreatedAt FROM TodoItems ORDER BY CreatedAt DESC";

            SqlDataReader reader = _db.ExecuteReader(query);

            while (reader.Read())
            {
                todos.Add(new TodoItem
                {
                    Id = (int)reader["Id"],
                    Title = reader["Title"].ToString(),
                    Deadline = reader["Deadline"] == DBNull.Value ? null : (DateTime?)reader["Deadline"],
                    IsCompleted = (bool)reader["IsCompleted"],
                    CreatedAt = (DateTime)reader["CreatedAt"]
                });
            }
            reader.Close();

            return todos;
        }

        // Create new todo
        public TodoItem Create(TodoItem todo)
        {
            string query = @"
            INSERT INTO TodoItems (Title, Deadline, IsCompleted, CreatedAt) 
            OUTPUT INSERTED.Id
            VALUES (@Title, @Deadline, @IsCompleted, @CreatedAt)";

            SqlParameter[] parameters = {
            new SqlParameter("@Title", todo.Title),
            new SqlParameter("@Deadline", (object)todo.Deadline ?? DBNull.Value),
            new SqlParameter("@IsCompleted", todo.IsCompleted),
            new SqlParameter("@CreatedAt", DateTime.Now)
        };

            int newId = (int)_db.ExecuteScalar(query, parameters);
            todo.Id = newId;

            return todo;
        }

        // Update todo
        public void Update(TodoItem todo)
        {
            string query = @"
            UPDATE TodoItems 
            SET Title = @Title, 
                Deadline = @Deadline, 
                IsCompleted = @IsCompleted 
            WHERE Id = @Id";

            SqlParameter[] parameters = {
            new SqlParameter("@Id", todo.Id),
            new SqlParameter("@Title", todo.Title),
            new SqlParameter("@Deadline", (object)todo.Deadline ?? DBNull.Value),
            new SqlParameter("@IsCompleted", todo.IsCompleted)
        };

            _db.ExecuteNonQuery(query, parameters);
        }

        // Delete todo
        public void Delete(int id)
        {
            string query = "DELETE FROM TodoItems WHERE Id = @Id";
            SqlParameter[] parameters = {
            new SqlParameter("@Id", id)
        };

            _db.ExecuteNonQuery(query, parameters);
        }

        // Get by id
        public TodoItem GetById(int id)
        {
            string query = "SELECT Id, Title, Deadline, IsCompleted, CreatedAt FROM TodoItems WHERE Id = @Id";
            SqlParameter[] parameters = {
            new SqlParameter("@Id", id)
        };

            SqlDataReader reader = _db.ExecuteReader(query, parameters);

            TodoItem todo = null;
            if (reader.Read())
            {
                todo = new TodoItem
                {
                    Id = (int)reader["Id"],
                    Title = reader["Title"].ToString(),
                    Deadline = reader["Deadline"] == DBNull.Value ? null : (DateTime?)reader["Deadline"],
                    IsCompleted = (bool)reader["IsCompleted"],
                    CreatedAt = (DateTime)reader["CreatedAt"]
                };
            }
            reader.Close();

            return todo;
        }
    }
}


