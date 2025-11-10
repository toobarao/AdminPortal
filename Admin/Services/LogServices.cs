using Admin.Models;
using MySql.Data.MySqlClient;

namespace Admin.Services
{
    public class LogServices
    {
        private readonly string _connectionString;
        public LogServices(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MainConnection");
        }
        public void AddLog<T>(T oldEntity, T newEntity, string tableName, int recordId)
        {
            int? userId = GlobalUser.UserId;
            if (userId == null) throw new Exception("User ID not set");

            var changes = new List<string>();
            var properties = typeof(T).GetProperties();

            foreach (var prop in properties)
            {
                var oldVal = prop.GetValue(oldEntity);
                var newVal = prop.GetValue(newEntity);

                // If property is a List<int>, compare contents
                if (oldVal is List<int> oldList && newVal is List<int> newList)
                {
                    var oldStr = string.Join(",", oldList.OrderBy(x => x));
                    var newStr = string.Join(",", newList.OrderBy(x => x));

                    if (oldStr != newStr)
                    {
                        changes.Add($"{prop.Name}: '{oldStr}' → '{newStr}'");
                    }
                }
                else
                {
                    var oldValue = oldVal?.ToString() ?? "null";
                    var newValue = newVal?.ToString() ?? "null";

                    if (oldValue != newValue)
                    {
                        changes.Add($"{prop.Name}: '{oldValue}' → '{newValue}'");
                    }
                }
            }

            if (changes.Count == 0) return; // No changes, no log

            string status = string.Join("; ", changes);

            string query = @"INSERT INTO logs.mglogadminportal (userID, tableName, recordID, insertDate, status)
                     VALUES (@UserId, @TableName, @RecordID, @InsertDate, @Status)";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@TableName", tableName);
            cmd.Parameters.AddWithValue("@RecordID", recordId);
            cmd.Parameters.AddWithValue("@InsertDate", DateTime.Now);
            cmd.Parameters.AddWithValue("@Status", status);

            conn.Open();
            cmd.ExecuteNonQuery();
        }


    }
}
