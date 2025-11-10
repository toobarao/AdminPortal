using Admin.Models;
using Dapper;
using MySql.Data.MySqlClient;

namespace Admin.Services
{
    public class WorkStationServices
    {
        private readonly string _connectionString;
        public WorkStationServices(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MainConnection");
        }
        public WorkStationViewModel GetWorkStation()
        {
            var model = new WorkStationViewModel();

            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                var sql = @"
            SELECT 
                w.workstationID as Id,
                w.workstationName as Name,
                 w.workstationUName as Username,
                w.workstationPassword as Password,
                w.workstationIP as IP,
                w.workstationShare AS Share,
                w.isActive as isActive,
w.insertDate as CreatedOn,
 NULLIF(w.editDate, '0000-00-00 00:00:00') AS ModifiedOn,


                wt.workstationtypeID as Id,
                wt.workstationtypeName as Name,
                wt.isActive as isActive

            FROM pktvmedia.mgWorkStation w
            INNER JOIN pktvmedia.mgWorkStationType wt ON w.workstationTypeID = wt.workstationtypeID;";

                model.WorkStationList = connection.Query<WorkStation, WorkStationType, WorkStation>(
                    sql,
                    (ws, wt) => {
                        ws.WorkStationType = wt;
                        return ws;
                    },
                    splitOn: "Id"
                ).ToList();
                model.WorkStationTypeList = connection.Query<WorkStationType>($"select WorkStationTypeID as Id, WorkStationTypeName as Name,isActive from pktvmedia.mgWorkStationType;").ToList();

                return model;
            }
        }
        public void AddWorkStation(WorkStation workStation)
        {
            int? userId = GlobalUser.UserId;
            if (userId == null) throw new Exception("User ID not set");


            string query = "INSERT INTO pktvmedia.mgWorkStation (workstationName,workstationIP,workstationUName,workstationPassword,workstationTypeID,workstationShare,isActive,insertID) VALUES (@Name,@IP,@Username,@Password,@WorkStationType,@Share, @isActive,@UserId)";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@Name", workStation.Name);
            cmd.Parameters.AddWithValue("@IP", workStation.IP);
            cmd.Parameters.AddWithValue("@Username", workStation.Username);
            cmd.Parameters.AddWithValue("@Password", workStation.Password);
            cmd.Parameters.AddWithValue("@WorkStationType", workStation.WorkStationTypeId);
            cmd.Parameters.AddWithValue("@Share", workStation.Share);
            cmd.Parameters.AddWithValue("@isActive", workStation.isActive);
            cmd.Parameters.AddWithValue("@UserId", userId);


            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public void UpdateWorkStation(WorkStation workStation)
        {

           
            string query = "UPDATE pktvmedia.mgWorkStation SET workstationName = @Name,workstationIP=@IP,workstationUName=@Username,workstationPassword=@Password,workstationTypeID=@WorkStationType,workstationShare=@Share, isActive = @isActive WHERE workstationID = @Id";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", workStation.Id);
            cmd.Parameters.AddWithValue("@Name", workStation.Name);
            cmd.Parameters.AddWithValue("@IP", workStation.IP);
            cmd.Parameters.AddWithValue("@Username", workStation.Username);
            cmd.Parameters.AddWithValue("@Password", workStation.Password);
            cmd.Parameters.AddWithValue("@WorkStationType", workStation.WorkStationTypeId);
            cmd.Parameters.AddWithValue("@Share", workStation.Share);
            cmd.Parameters.AddWithValue("@isActive", workStation.isActive);


            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public WorkStation GetWorkStationById(int workstationId)
        {
            using var conn = new MySqlConnection(_connectionString);
            string query = @"SELECT 
                        workstationID,
                        workstationName,
                        workstationIP,
                        workstationUName,
                        workstationPassword,
                        workstationTypeID,
                        workstationShare,
                        isActive
                    FROM pktvmedia.mgWorkStation
                    WHERE workstationID = @Id";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", workstationId);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new WorkStation
                {
                    Id = reader.GetInt32("workstationID"),
                    Name = reader.GetString("workstationName"),
                    IP = reader.GetString("workstationIP"),
                    Username = reader.GetString("workstationUName"),
                    Password = reader.GetString("workstationPassword"),
                    WorkStationTypeId = reader.GetInt32("workstationTypeID"),
                    Share = reader.GetString("workstationShare"),
                    isActive = reader.GetBoolean("isActive")
                    // WorkStationType can be populated separately if needed
                };
            }

            return null;
        }

        public List<WorkStationType> GetWorkStationTypes()
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                var workStationTypes = connection.Query<WorkStationType>($"select WorkStationTypeID as Id, NULLIF(insertDate, '0000-00-00 00:00:00') AS CreatedOn,editDate as ModifiedOn, WorkStationTypeName as Name,isActive from pktvmedia.mgWorkStationType;").ToList();
                return workStationTypes;

            }
        }

        public WorkStationType GetWorkStationTypeById(int id)
        {
            using var connection = new MySqlConnection(_connectionString);
            var query = @"
                        SELECT 
                            workStationTypeID, 
                            workStationTypeName, 
                            isActive 
                        FROM pktvmedia.mgWorkStationType 
                        WHERE workStationTypeID = @id;
                    ";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            connection.Open();
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new WorkStationType
                {
                    Id = reader.GetInt32("workStationTypeID"),
                    Name = reader.GetString("workStationTypeName"),
                    isActive = reader.GetBoolean("isActive")
                };
            }

            return null; // Not found
        }

        public void AddWorkStationType(WorkStationType workStationType)
        {
            int? userId = GlobalUser.UserId;
            if (userId == null) throw new Exception("User ID not set");


            string query = "INSERT INTO pktvmedia.mgWorkStationType (workstationtypeName, isActive, insertID, InsertDate) VALUES (@Name, @isActive, @UserId, @InsertDate)";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);

            // Set the parameters
            cmd.Parameters.AddWithValue("@Name", workStationType.Name);
            cmd.Parameters.AddWithValue("@isActive", workStationType.isActive);

            // Set InsertDate to current time or your desired DateTime
            cmd.Parameters.AddWithValue("@InsertDate", DateTime.Now); // or use workStationType.InsertDate if you have it
            cmd.Parameters.AddWithValue("@UserId", userId);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public void UpdateWorkStationType(WorkStationType workStationType)
        {

            string query = "UPDATE pktvmedia.mgWorkStationType SET workstationtypeName = @Name, isActive = @isActive WHERE workstationtypeID = @Id";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", workStationType.Id);
            cmd.Parameters.AddWithValue("@Name", workStationType.Name);

            cmd.Parameters.AddWithValue("@isActive", workStationType.isActive);


            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
