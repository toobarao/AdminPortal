using System.Security.Claims;
using System.Text;
using Admin.Models;
using Dapper;
using MySql.Data.MySqlClient;

namespace Admin.Services
{
    public class ProgramServices
    {
        private readonly string _connectionString;
       

        public ProgramServices(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MainConnection");
           

        }
        public ProgramViewModel GetProgram(int? programTypeID = null, int? channelID = null, string? weekDays =null)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();

                var programViewModel = new ProgramViewModel();

                // Load all program types
                programViewModel.programTypes = connection.Query<ProgramType>(
                    "SELECT programTypeID AS Id, programTypeName AS Name, isActive FROM pktvmedia.trprogramtype;"
                ).ToList();

                var programTypeId = programTypeID??programViewModel.programTypes.FirstOrDefault()?.Id;

                // Load all channels
                programViewModel.channels = connection.Query<Channel>(
                    "SELECT channelID AS Id, channelName AS Name, isActive FROM pktvmedia.rechannel where isActive=1;"
                ).ToList();

                var channelId = channelID?? programViewModel.channels.FirstOrDefault()?.Id;

                // SQL query with proper joins and aliasing
                var sql = new StringBuilder(@"
                SELECT 
                p.programID AS Id, 
                p.programName AS Name, 
               LOWER(p.weekDay) AS weekDay,
                p.isActive AS isActive,
                p.insertDate as CreatedOn,
                p.editDate as ModifiedOn,

                c.channelID AS Id, 
                c.channelName AS Name,
               

                pt.programTypeID AS Id,
                pt.programTypeName AS Name
               

                FROM pktvmedia.trprogram p
                LEFT JOIN pktvmedia.rechannel c ON p.channelID = c.channelID
                LEFT JOIN pktvmedia.trprogramtype pt ON p.programTypeID = pt.programTypeID
                WHERE 1=1
            ");

                var parameters = new DynamicParameters();

                if (programTypeId != null)
                {
                    sql.Append(" AND p.programTypeID = @ProgramTypeId");
                    parameters.Add("@ProgramTypeId", programTypeId);
                }

                if (channelId != null)
                {
                    sql.Append(" AND p.channelID = @ChannelId");
                    parameters.Add("@ChannelId", channelId);
                }

                if (weekDays != null && weekDays!="" && weekDays.Any())
                {
                    sql.Append(" AND weekDay = @WeekDays");
                    parameters.Add("@WeekDays", weekDays.ToLower());
                   
                }
                var zz = sql;
                // Dapper multi-mapping
                programViewModel.ProgramList = connection.Query<Programs, Channel, ProgramType, Programs>(
                  sql.ToString(),
                  (program, channel, programType) =>
                  {
                      program.channel = channel;
                      program.programType = programType;
                      return program;
                  },
                  param: parameters,
                  splitOn: "Id,Id"
              ).ToList();

                var tt = sql;
                var debugQuery = (sql.ToString(), parameters);
                var debugSqlWithParams = $"{sql} -- {string.Join(", ", parameters.ParameterNames.Select(p => $"{p} = {parameters.Get<dynamic>(p)}"))}";


                return programViewModel;
            }
        }

        public void AddProgram(Programs program)
        {

            int? userId = GlobalUser.UserId;
            if (userId == null) throw new Exception("User ID not set");

            string query = "INSERT INTO pktvmedia.trprogram (programName,channelID,weekDay,programTypeID,isActive,insertID) VALUES (@Name,@Channel,@weekDay,@ProgramType, @isActive,@UserId)";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@Name", program.Name);
            cmd.Parameters.AddWithValue("@Channel", program.ChannelId);

            cmd.Parameters.AddWithValue("@ProgramType", program.ProgramTypeId);
            cmd.Parameters.AddWithValue("@weekDay", program.weekDay);
            
            cmd.Parameters.AddWithValue("@isActive", program.isActive);

            cmd.Parameters.AddWithValue("@UserId", userId);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public void UpdateProgram(Programs program)
        {

            string query = "UPDATE pktvmedia.trprogram SET programName = @Name,ChannelID=@Channel,programTypeID=@ProgramType,weekDay=@weekDay,isActive = @isActive WHERE programID = @Id";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", program.Id);
            cmd.Parameters.AddWithValue("@Name", program.Name);
            cmd.Parameters.AddWithValue("@Channel", program.ChannelId);

            cmd.Parameters.AddWithValue("@ProgramType", program.ProgramTypeId);
            cmd.Parameters.AddWithValue("@weekDay", program.weekDay);
            cmd.Parameters.AddWithValue("@isActive", program.isActive);


            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public Programs GetProgramById(int programId)
        {
            using var conn = new MySqlConnection(_connectionString);
            string query = @"SELECT 
                        programID,
                        programName,
                        ChannelID,
                        programTypeID,
                        weekDay,
                        isActive
                        FROM pktvmedia.trprogram
                        WHERE programID = @Id";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", programId);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Programs
                {
                    Id = reader.GetInt32("programID"),
                    Name = reader.GetString("programName"),
                    ChannelId = reader.GetInt32("ChannelID"),
                    ProgramTypeId = reader.GetInt32("programTypeID"),
                    weekDay = reader.GetString("weekDay"),
                    isActive = reader.GetBoolean("isActive"),
                    // channel and programType can be loaded separately if needed
                };
            }

            return null;
        }

        //public List<Programs> GetPrograms(int)
        //{
        //    using (var connection = new MySqlConnection(_connectionString))
        //    {
        //        connection.Open();
        //        var programs = connection.Query<Programs>($"select programID as Id, programName as Name from pktvmedia.trprogram;").ToList();
        //        return programs;

        //    }
        //}
        public List<ProgramType> GetProgramTypes()
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                var programTypes = connection.Query<ProgramType>($"select programTypeID as Id, insertDate as CreatedOn,editDate as ModifiedOn,programTypeName as Name,isActive from pktvmedia.trprogramtype;").ToList();
                return programTypes;

            }
        }
        public void AddProgramType(ProgramType programType)
        {
            int? userId = GlobalUser.UserId;
            if (userId == null) throw new Exception("User ID not set");

            string query = "INSERT INTO pktvmedia.trprogramtype (programTypeName,isActive,insertID) VALUES (@Name, @isActive,@UserId)";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@Name", programType.Name);

            cmd.Parameters.AddWithValue("@isActive", programType.isActive);

            cmd.Parameters.AddWithValue("@UserId", userId);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public void UpdateProgramType(ProgramType programType)
        {

            string query = "UPDATE pktvmedia.trprogramtype SET programTypeName = @Name, isActive = @isActive WHERE programTypeID = @Id";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", programType.Id);
            cmd.Parameters.AddWithValue("@Name", programType.Name);

            cmd.Parameters.AddWithValue("@isActive", programType.isActive);


            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public ProgramType GetProgramTypeById(int id)
        {
            using var connection = new MySqlConnection(_connectionString);
            var query = @"
                        SELECT 
                        programTypeID, 
                        programTypeName, 
                        isActive 
                        FROM pktvmedia.trprogramtype 
                        WHERE programTypeID = @id;
                    ";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            connection.Open();
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new ProgramType
                {
                    Id = reader.GetInt32("programTypeID"),
                    Name = reader.GetString("programTypeName"),
                    isActive = reader.GetBoolean("isActive")
                };
            }

            return null; // Not found
        }

    }
}
