using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Channels;
using System.Xml.Linq;
using Admin.Models;
using Dapper;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Common;
using Channel = Admin.Models.Channel;

namespace Admin.Services
{
    public class ChannelServices
    {
        private readonly string _connectionString;
        private readonly string _localConnectionString;
      
        public ChannelServices(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MainConnection");
            _localConnectionString = configuration.GetConnectionString("localConnection");
           
        }
        public UserChannelAssignments GetUserChannelAssignment(int userId)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            string query = @"
                            SELECT AssignmentID, UserID, Channels 
                            FROM pktvmedia.UserChannelAssignments 
                            WHERE UserID = @userId;
                        ";

            using var cmd = new MySqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@userId", userId);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new UserChannelAssignments
                {
                    RecordId = reader.GetInt32("AssignmentID"),
                    UserId = reader.GetInt32("UserID"),
                    channelId = reader.GetString("Channels")
                };
            }

            return null; // no assignment found
        }

        public bool CheckRosterPosted(string monthYear)
        {
            var query = @"select isPosted from pktvmedia.Roster where RosterMonthYear=@month";

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            using (var cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@month", monthYear);
                var result = cmd.ExecuteScalar();  // ✅ Use this for single value

                if (result != null && Convert.ToInt32(result) == 1)
                {
                    return true;
                }

                return false; // Or throw an exception if not found
            }
        }
        public List<AssignChannelModel> GetAllUserChannels()
        {
            var query = @"SELECT 
                        u.userID   AS UserId,
                        u.userName AS UserName,
                        c.Channels AS ChannelIds,
                        GROUP_CONCAT(r.channelName ORDER BY r.channelName) AS ChannelNames
                    FROM pktvmedia.mguser AS u
                    INNER JOIN pktvmedia.mgUserGroup AS g 
                        ON g.userID = u.userID
                    INNER JOIN pktvmedia.UserChannelAssignments AS c 
                        ON u.userID = c.userID
                    INNER JOIN pktvmedia.rechannel AS r 
                          ON FIND_IN_SET(r.channelID + 0, c.Channels) > 0
                    WHERE u.isActive = 1 
                      AND g.GroupID = 13
                    GROUP BY u.userID, u.userName, c.Channels;

                    ";
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            // Fetch both lists using Dapper
            var channels = connection.Query<AssignChannelModel>(query).ToList();
            return channels;

        }
        public void CloseRoster(string month)
        {
           
                string query = "update pktvmedia.Roster set isClosed=1 where RosterMonthYear=@month ";
                using var conn = new MySqlConnection(_connectionString);
                conn.Open();
                using var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@month", month);
                cmd.ExecuteNonQuery();
          
        }
        public bool CheckRosterClosed(string monthYear)
        {
            var query = @"select IsClosed from pktvmedia.Roster where RosterMonthYear=@month";

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            using (var cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@month", monthYear);
                var result = cmd.ExecuteScalar();  // ✅ Use this for single value

                if (result != null && Convert.ToInt32(result) == 1)
                {
                    return true;
                }

                return false; // Or throw an exception if not found
            }
        }
        public List<RosterTable> GetMonthlyRoster(string monthYear)
        {
            DateTime date = DateTime.ParseExact(monthYear, "yyyy-MM", CultureInfo.InvariantCulture);

            int month = date.Month; // 7
            int year = date.Year;   // 2025
            var rosterTables = new List<RosterTable>();

            var query = @"SELECT 
                    u.UserID, 
                    u.name, 
                    r.RosterDate,
                    r.Status
                  FROM pktvmedia.RosterDetails r
                  JOIN logs.employee_id_mapping u ON u.UserID = r.UserID
                  WHERE MONTH(r.RosterDate) = @month AND YEAR(r.RosterDate) = @year
                  ORDER BY u.UserID, r.RosterDate";

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@month", month);
            cmd.Parameters.AddWithValue("@year", year);

            using var reader = cmd.ExecuteReader();

            var userMap = new Dictionary<int, RosterTable>();

            while (reader.Read())
            {
                int userId = reader.GetInt32("UserID");
                string username = reader.GetString("name");
                string status = reader.GetString("Status");

                if (!userMap.ContainsKey(userId))
                {
                    userMap[userId] = new RosterTable
                    {
                        Id = userId,
                        Username = username,
                        Duties = new List<string>()
                    };
                }

                userMap[userId].Duties.Add(status);
            }

            rosterTables = userMap.Values.ToList();
            return rosterTables;
            // Assuming you load channels separately
        //    var channels = GetChannelList(); // Implement this based on your needs

            //return new RosterTableViewModel
            //{
            //    RosterTables = rosterTables,
            //  channels = channels
            //};
        }

        public void AddRoster(RosterSubmissionViewModel model)
        {
            var query1 = @"INSERT INTO pktvmedia.Roster (RosterMonthYear, InsertedBy, IsPosted) VALUES (@Month, @userID, 1);";
            int? userId = GlobalUser.UserId;
            if (userId == null) throw new Exception("User ID not set");

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            using var transaction = conn.BeginTransaction(); // Start the transaction

            try
            {
                int rosterId;

                // Insert into RosterM
                using (var cmd = new MySqlCommand(query1, conn, transaction))
                {
                    string fullMonthDate = model.MonthYear; // e.g., "2025-08-01"
                    cmd.Parameters.AddWithValue("@Month", fullMonthDate);
                    cmd.Parameters.AddWithValue("@userID", userId);
                    cmd.ExecuteNonQuery();

                    rosterId = (int)cmd.LastInsertedId;
                }

                // Insert into usermonthlyroster
                foreach (var roster in model.UserRosters)
                {
                    for (int day = 0; day < roster.Duties.Count; day++)
                    {
                        string duty = roster.Duties[day];
                        string fullDate = model.MonthYear + "-" + (day + 1).ToString("D2");
                        DateTime currentDate = DateTime.ParseExact(fullDate, "yyyy-MM-dd", null);

                        var query = @"INSERT INTO pktvmedia.RosterDetails (RosterID, UserID, Status, RosterDate) 
                              VALUES (@RosterID, @User, @Status, @RosterDate);";

                        using var cmd2 = new MySqlCommand(query, conn, transaction);
                        cmd2.Parameters.AddWithValue("@RosterID", rosterId);
                        cmd2.Parameters.AddWithValue("@User", roster.UserId);
                        cmd2.Parameters.AddWithValue("@Status", duty);
                        cmd2.Parameters.AddWithValue("@RosterDate", currentDate);

                        cmd2.ExecuteNonQuery();
                    }
                }

                transaction.Commit(); // Commit if all goes well
            }
            catch (Exception ex)
            {
                transaction.Rollback(); // Rollback if any error occurs
                throw new Exception("Failed to add roster. Transaction rolled back.", ex);
            }
        }


        public string GetUserChannel(int UserId)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            // Start without semicolon
            string query = "SELECT Channels FROM pktvmedia.UserChannelAssignments WHERE UserID = @userId;";

           

          
            using var cmd = new MySqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@userId", UserId);

            

            var result = cmd.ExecuteScalar();
            return result != null ? result.ToString() : string.Empty;
        }

        public void AddChannelTransfer(AddChannelTransfer addChannelTransfer)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            foreach (var kvp in addChannelTransfer.UserChannelMap)
            {
                int transferredTo = kvp.Key;
                List<int> channelIds = kvp.Value;

                string channelsString = string.Join(",", channelIds);

                string checkQuery = @"
                                    SELECT ChannelTransferID
                                    FROM pktvmedia.ChannelTransfer 
                                    WHERE RosterDate = @RosterDate 
                                      AND TransferredTo = @TransferredTo 
                                      AND TransferredBy = @TransferredBy
                                    LIMIT 1";

                using var checkCmd = new MySqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@RosterDate", addChannelTransfer.TransferDate.ToString("yyyy-MM-dd"));
                checkCmd.Parameters.AddWithValue("@TransferredTo", transferredTo);
                checkCmd.Parameters.AddWithValue("@TransferredBy", addChannelTransfer.UserId);

                object result = checkCmd.ExecuteScalar();

                if (result != null)
                {
                    string channelsQuery = @"select Channels from pktvmedia.ChannelTransfer where ChannelTransferID=@ChannelTransferID";

                    using var channelCmd = new MySqlCommand(channelsQuery, conn);
                    channelCmd.Parameters.AddWithValue("@ChannelTransferID", result);
                    object channels = channelCmd.ExecuteScalar();
                   
                    var updatedChannels = channels + "," + channelsString;
                    var distinctChannels = string.Join(",",updatedChannels.Split(',').Distinct());


                    // Update existing row
                    string updateQuery = @"
                                            UPDATE pktvmedia.ChannelTransfer 
                                            SET Channels = @Channels, TransferReason = @TransferReason 
                                            WHERE ChannelTransferID = @Id";

                    using var updateCmd = new MySqlCommand(updateQuery, conn);
                    updateCmd.Parameters.AddWithValue("@Channels", distinctChannels);
                    updateCmd.Parameters.AddWithValue("@TransferReason", addChannelTransfer.TransferReason);
                    updateCmd.Parameters.AddWithValue("@Id", Convert.ToInt32(result));

                    updateCmd.ExecuteNonQuery();
                }
                else
                {
                    // Insert new row
                    string insertQuery = @"
                                            INSERT INTO pktvmedia.ChannelTransfer 
                                            (Channels, RosterDate, TransferredTo, TransferredBy, TransferReason) 
                                            VALUES 
                                            (@Channels, @RosterDate, @TransferredTo, @TransferredBy, @TransferReason)";

                    using var insertCmd = new MySqlCommand(insertQuery, conn);
                    insertCmd.Parameters.AddWithValue("@Channels", channelsString);
                    insertCmd.Parameters.AddWithValue("@RosterDate", addChannelTransfer.TransferDate.ToString("yyyy-MM-dd"));
                    insertCmd.Parameters.AddWithValue("@TransferredTo", transferredTo);
                    insertCmd.Parameters.AddWithValue("@TransferredBy", addChannelTransfer.UserId);
                    insertCmd.Parameters.AddWithValue("@TransferReason", addChannelTransfer.TransferReason);

                    insertCmd.ExecuteNonQuery();
                }
            }

            conn.Close();
        }

        public List<Channel> GetChannelList()
        {
            string query = "select  channelID as Id,channelName as Name  from pktvmedia.rechannel where isActive=1;";
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            // Fetch both lists using Dapper
            var channels = connection.Query<Channel>(query).ToList();
            return channels;
        }
        public void EditRosterViewModel(RosterEditViewModel model)
        {
            string query = "UPDATE channel_roster  SET transferredTo = @TransferTo, transferReason = @transferReason,status=@status WHERE rosterID = @Id";

            using var conn = new MySqlConnection(_localConnectionString);
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", model.RosterID);
            cmd.Parameters.AddWithValue("@TransferTo", model.userID);
            cmd.Parameters.AddWithValue("@transferReason", model.TransferReason);

            cmd.Parameters.AddWithValue("@status", model.Status);


            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public List<TransferChannelViewModel> GetUserTransferChannel(int userId, int? transferTo, string? date,string? transferReason)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();

                var query = @"SELECT 
                            ct.RosterDate AS RosterDate,
                            ct.TransferReason AS TransferReason,
                            toUser.userName AS TransferTo,
                            byUser.userName AS TransferBy,
                            GROUP_CONCAT(c.channelName
                                ORDER BY c.channelName) AS Channels
                        FROM
                            pktvmedia.ChannelTransfer ct
                                LEFT JOIN
                            pktvmedia.mguser toUser ON toUser.userID = ct.TransferredTo
                                LEFT JOIN
                            pktvmedia.mguser byUser ON byUser.userID = ct.TransferredBy
                                LEFT JOIN
                            pktvmedia.rechannel c ON FIND_IN_SET(c.channelID + 0, ct.Channels) > 0
                        WHERE
                            ct.TransferredBy=@TransferBy
                        ";

                var parameters = new DynamicParameters();
             
                parameters.Add("@TransferBy", userId);

                if (transferTo.HasValue)
                {
                    query += "  And ct.TransferredTo=@TransferTo";
                    parameters.Add("@TransferTo", transferTo.Value);
                }
                if (!string.IsNullOrEmpty(date))
                {
                    query += "  AND  ct.RosterDate = @RosterDate";
                  
                    parameters.Add("@RosterDate", date);
                  
                  
                }
                if (!string.IsNullOrEmpty(transferReason))
                {
                    query += " AND ct.TransferReason = @TransferReason";
                    parameters.Add("@TransferReason", transferReason);
                }
                query += "  GROUP BY ct.ChannelTransferID , ct.RosterDate ;";
                var transfer = connection.Query<TransferChannelViewModel>(query, parameters).ToList();
                
                return transfer;
            }
        }

        public List<User> GetQCOList()
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                            var query = @"
                                        SELECT 
                                            u.userID AS Id, u.userName AS Name
                                        FROM
                                            pktvmedia.mguser AS u
                                                INNER JOIN
                                             pktvmedia.mgUserGroup AS g ON u.userID = g.userID
                                        WHERE
                                            g.groupID = 13 AND u.isActive = 1 AND u.userID <> 38
                                        ;
                                        ";
                var users = connection.Query<User>(query).ToList();
                return users;

            }
        }

        public UserChannelTransfer GetUserChannelTransfer(int transferTo,string rosterDate,int transferBy)
        {
            var conn= new MySqlConnection(_connectionString);
            conn.Open();
            var query = "select ChannelTransferID,Channels,RosterDate,TransferredTo,TransferredBy,TransferReason from pktvmedia.ChannelTransfer where TransferredTo=@transferTo and TransferredBy=@transferBy and RosterDate=@rosterDate";
            using var cmd=new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@transferTo", transferTo);
            cmd.Parameters.AddWithValue("@transferBy", transferBy);
            cmd.Parameters.AddWithValue("@rosterDate", rosterDate);


            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new UserChannelTransfer
                {
                    RecordId = reader.GetInt32("ChannelTransferID"),
                    Channels= reader.GetString("Channels"),
                    RosterDate = reader.GetDateTime(reader.GetOrdinal("RosterDate")).ToString("yyyy-MM-dd"),
                    TransferTo = reader.GetInt32("TransferredTo"),
                    TransferBy= reader.GetInt32("TransferredBy"),
                    TransferReason= reader.GetString("TransferReason"),
                   
                };
            }

            return null; // no assignment found
        }
        public List<ChannelRosterDisplayViewModel> GetChannelRoster(string? filterDate, string? status, string? channel)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();

                var query = @"
                               SELECT 
                                cr.rosterID, cr.rosterDate, cr.transDate,
                                u.userName, c.channelName,
                                ab.userName AS assignedByName,
                                tt.userName AS transferredToName,
                                cr.transferReason, cr.status,
                                cr.createDate, cr.editDate
                            FROM channel_roster cr
                            LEFT JOIN user u ON cr.userID = u.userID
                            LEFT JOIN channel c ON cr.channelID = c.channelID
                            LEFT JOIN user ab ON cr.assignedBy = ab.userID
                            LEFT JOIN user tt ON cr.transferredTo = tt.userID
                            WHERE 1 = 1";

                var parameters = new DynamicParameters();

                if (!string.IsNullOrEmpty(filterDate))
                {
                    query += " AND DATE(cr.rosterDate) = @filterDate";
                    parameters.Add("@filterDate", DateTime.Parse(filterDate));
                }
                if (!string.IsNullOrEmpty(status))
                {
                    query += " AND cr.status = @status";
                    parameters.Add("@status", status);
                }
                if (!string.IsNullOrEmpty(channel))
                {
                    query += " AND cr.channelID = @channel";
                    parameters.Add("@channel", Convert.ToInt32(channel));
                }

                return connection.Query<ChannelRosterDisplayViewModel>(query, parameters).ToList();
            }
        }

        public void AssignChannel(AddChannelViewModel addChannelViewModel)
        {
            int? userId = GlobalUser.UserId;
            if (userId == null) throw new Exception("User ID not set");

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            // Step 1: Check if record already exists
            string checkQuery = "SELECT COUNT(1) FROM pktvmedia.UserChannelAssignments WHERE UserID = @UserId";
            using var checkCmd = new MySqlCommand(checkQuery, conn);
            checkCmd.Parameters.AddWithValue("@UserId", addChannelViewModel.UserId);
            bool exists = Convert.ToInt32(checkCmd.ExecuteScalar()) > 0;

            string query;
            if (exists)
            {
                // Update Channels, EditedBy, EditedAt
                query = @"
            UPDATE pktvmedia.UserChannelAssignments
            SET
                Channels = @channels,
                EditedBy = @editBy,
                EditedAt = @editedAt
            WHERE UserID = @UserId";
            }
            else
            {
                // Insert new record with InsertedBy and InsertedAt
                query = @"
            INSERT INTO pktvmedia.UserChannelAssignments
                (UserID, Channels, InsertedBy, InsertedAt)
            VALUES
                (@UserId, @channels, @insertBy, @insertedAt)";
            }

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@UserId", addChannelViewModel.UserId);
            cmd.Parameters.AddWithValue("@channels", addChannelViewModel.channelId);

            if (exists)
            {
                cmd.Parameters.AddWithValue("@editBy", userId);
                cmd.Parameters.AddWithValue("@editedAt", DateTime.Now);
            }
            else
            {
                cmd.Parameters.AddWithValue("@insertBy", userId);
                cmd.Parameters.AddWithValue("@insertedAt", DateTime.Now);
            }

            cmd.ExecuteNonQuery();
        }

        public ChannelViewModel GetChannelRosterData()
        {
            using var connection = new MySqlConnection(_localConnectionString);

            // Query for Channels and Users
            var channelQuery = @"SELECT channelID AS Id,channelName as Name FROM channel;";
           // where userID NOT IN(1,128)
            var userQuery = @"select userID AS Id,userName as Name from user ";

            connection.Open();

            // Fetch both lists using Dapper
            var channels = connection.Query<Models.Channel>(channelQuery).ToList();
            var users = connection.Query<User>(userQuery).ToList();

            // Return a single view model with both lists
            var viewModel = new ChannelViewModel
            {
                channels = channels,
                users = users,
                RStatus = Enum.GetValues(typeof(RosterStatus)).Cast<RosterStatus>().ToList(),
                TransReason = Enum.GetValues(typeof(TransferReason)).Cast<TransferReason>().ToList()
            };

            return viewModel;
        }

        public void AddChannelAssignment(AddUserChannelAssignmentViewModel model)
        {
            int? userId = GlobalUser.UserId;
            if (userId == null) throw new Exception("User ID not set");

            foreach (var channelRow in model.ChannelRows)
            {
                var channelId = channelRow.ChannelId;
                var transdate = channelRow.TransDates;
                foreach (var dates in transdate)
                {
                    if (dates != null)
                    {
                        string query = "INSERT INTO channel_roster(rosterDate,transDate,userID,channelID,assignedBy) VALUES (@RosterDate,@TransDate,@UserID,@ChannelId,@AssignedBy)";
                        using var conn = new MySqlConnection(_localConnectionString);
                        using var cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@RosterDate", model.RosterDate);
                        cmd.Parameters.AddWithValue("@TransDate", dates);
                        cmd.Parameters.AddWithValue("@UserID", model.UserId);


                        cmd.Parameters.AddWithValue("@ChannelId", channelId);
                        cmd.Parameters.AddWithValue("@AssignedBy", userId);


                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }




        }
        public List<ChannelFamily> GetChannelFamily()
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                var channelFamilies = connection.Query<ChannelFamily>($"select channelFamilyID as Id, channelFamilyName as Name,isActive,insertDate as CreatedOn,editDate as ModifiedOn from pktvmedia.rechannelfamily;").ToList();
                return channelFamilies;

            }
        }
       
        public ChannelFamily GetChannelFamilyById(int id)
        {
            using var connection = new MySqlConnection(_connectionString);

            var query = @"
                        SELECT 
                            channelFamilyID,
                            channelFamilyName,
                            isActive
                        FROM pktvmedia.rechannelfamily
                        WHERE channelFamilyID = @id;
                    ";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            connection.Open();
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new ChannelFamily
                {
                    Id = reader.GetInt32("channelFamilyID"),
                    Name = reader.GetString("channelFamilyName"),
                    isActive = reader.GetBoolean("isActive")
                };
            }

            return null; // Not found
        }

        public List<ChannelNetwork> GetChannelNetwork()
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                var channelNetworks = connection.Query<ChannelNetwork>($"select channelNetworkID as Id, channelNetworkName as Name,isActive,insertDate as CreatedOn,editDate as ModifiedOn from pktvmedia.rechannelnetwork;").ToList();
                return channelNetworks;

            }
        }
        public ChannelNetwork GetChannelNetworkById(int id)
        {
            using var connection = new MySqlConnection(_connectionString);

            string query = @"
                            SELECT 
                                channelNetworkID,
                                channelNetworkName,
                                isActive
                            FROM pktvmedia.rechannelnetwork
                            WHERE channelNetworkID = @id;
                        ";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            connection.Open();
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new ChannelNetwork
                {
                    Id = reader.GetInt32("channelNetworkID"),
                    Name = reader.GetString("channelNetworkName"),
                    isActive = reader.GetBoolean("isActive")
                };
            }

            return null; // Not found
        }
        public ChannelType GetChannelTypeById(int id)
        {
            using var connection = new MySqlConnection(_connectionString);

            string query = @"
                            SELECT 
                                channelTypeID,
                                channelTypeName,
                                isActive
                            FROM pktvmedia.rechanneltype
                            WHERE channelTypeID = @id;
                        ";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            connection.Open();
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new ChannelType
                {
                    Id = reader.GetInt32("channelTypeID"),
                    Name = reader.GetString("channelTypeName"),
                    isActive = reader.GetBoolean("isActive")
                };
            }

            return null; // If no record found
        }

        public List<ChannelType> GetChannelType()
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                var channelTypes = connection.Query<ChannelType>($"select channelTypeID as Id, channelTypeName as Name,isActive,insertDate as CreatedOn,editDate as ModifiedOn from pktvmedia.rechanneltype;").ToList();
                return channelTypes;

            }
        }
       
        public void AddChannelFamily(ChannelFamily channelFamily)
        {
            int? userId = GlobalUser.UserId;
            if (userId == null) throw new Exception("User ID not set");


            string query = "INSERT INTO pktvmedia.rechannelfamily (channelFamilyName,isActive,insertID) VALUES (@Name, @isActive,@UserId)";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@Name", channelFamily.Name);
        
            cmd.Parameters.AddWithValue("@isActive", channelFamily.isActive);
            cmd.Parameters.AddWithValue("@UserId", userId);


            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public void UpdateChannelFamily(ChannelFamily channelFamily)
        {

            string query = "UPDATE pktvmedia.rechannelfamily SET channelFamilyName = @Name, isActive = @isActive WHERE channelFamilyID = @Id";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", channelFamily.Id);
            cmd.Parameters.AddWithValue("@Name", channelFamily.Name);
          
            cmd.Parameters.AddWithValue("@isActive", channelFamily.isActive);


            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void AddChannelNetwork(ChannelNetwork channelNetwork)
        {
            int? userId = GlobalUser.UserId;
            if (userId == null) throw new Exception("User ID not set");

            string query = "INSERT INTO pktvmedia.rechannelnetwork (channelNetworkName,isActive,insertID) VALUES (@Name, @isActive,@UserId)";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@Name", channelNetwork.Name);

            cmd.Parameters.AddWithValue("@isActive", channelNetwork.isActive);
            cmd.Parameters.AddWithValue("@UserId", userId);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public void UpdateChannelNetwork(ChannelNetwork channelNetwork)
        {

            string query = "UPDATE pktvmedia.rechannelnetwork SET channelNetworkName = @Name, isActive = @isActive WHERE channelNetworkID = @Id";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", channelNetwork.Id);
            cmd.Parameters.AddWithValue("@Name", channelNetwork.Name);

            cmd.Parameters.AddWithValue("@isActive", channelNetwork.isActive);


            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public void AddChannelType(ChannelType channelType)
        {

            int? userId = GlobalUser.UserId;
            if (userId == null) throw new Exception("User ID not set");

            string query = "INSERT INTO pktvmedia.rechanneltype (channelTypeName,isActive,insertID) VALUES (@Name, @isActive,@UserId)";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@Name", channelType.Name);

            cmd.Parameters.AddWithValue("@isActive", channelType.isActive);
            cmd.Parameters.AddWithValue("@UserId", userId);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public void UpdateChannelType(ChannelType channelType)
        {

            string query = "UPDATE pktvmedia.rechanneltype SET channelTypeName = @Name, isActive = @isActive WHERE channelTypeID = @Id";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", channelType.Id);
            cmd.Parameters.AddWithValue("@Name", channelType.Name);

            cmd.Parameters.AddWithValue("@isActive", channelType.isActive);


            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public void AddChannelConfig(ChannelConfig channelConfig)
        {
            int? userId = GlobalUser.UserId;
            if (userId == null) throw new Exception("User ID not set");

            var backupFrom = DateTime.Now;

            string query = @"INSERT INTO pktvmedia.rechannel 
        (channelName, isActive, isBackup, isFeatures, isML, isFeatureArchive, isProduction, 
         isRedundant, isFTP, insertID, recordingPC, recordingPath, BackupFrom, frequency, 
         channelTypeId, channelFamilyId, channelNetworkId) 
        VALUES 
        (@Name, @isActive, @isBackup, @isFeatures, @isML, @isFeatureArchive, @isProduction, 
         @isRedundant, @isFTP, @UserId, @workstationId, @recordingPath, @backupFrom, 
         '471', @channelTypeId, @channelFamilyId, @channelNetworkId)";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@Name", channelConfig.Name);
            cmd.Parameters.AddWithValue("@isActive", channelConfig.isActive);
            cmd.Parameters.AddWithValue("@isProduction", channelConfig.isProduction);
            cmd.Parameters.AddWithValue("@isRedundant", channelConfig.isRedundant);
            cmd.Parameters.AddWithValue("@isML", channelConfig.isML);
            cmd.Parameters.AddWithValue("@workstationId", channelConfig.workstationId);
            cmd.Parameters.AddWithValue("@channelTypeId", channelConfig.workstationId); // double check this mapping
            cmd.Parameters.AddWithValue("@channelNetworkId", channelConfig.workstationId); // and this one
            cmd.Parameters.AddWithValue("@channelFamilyId", channelConfig.workstationId); // and this too
            cmd.Parameters.AddWithValue("@isFeatures", channelConfig.isFeatures);
            cmd.Parameters.AddWithValue("@recordingPath", channelConfig.recordingPath);
            cmd.Parameters.AddWithValue("@isFeatureArchive", channelConfig.isFeatureArchive);
            cmd.Parameters.AddWithValue("@isBackup", channelConfig.isBackup);
            cmd.Parameters.AddWithValue("@isFTP", channelConfig.isFTP);
            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@backupFrom", backupFrom);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void UpdateChannelConfig(ChannelConfig channelConfig)
        {
            string query = @"UPDATE pktvmedia.rechannel 
                 SET channelName = @Name, 
                     isActive = @isActive,
                     isBackup = @isBackup,
                     isML = @isML,
                     isFeatures = @isFeatures,
                     isFeatureArchive = @isFeatureArchive,
                     isProduction = @isProduction,
                     isRedundant = @isRedundant,
                     isFTP = @isFTP,
                     workstationID = @workstationId,
                     channelTypeID = @channelTypeId,
                    
                     channelFamilyID = @channelFamilyId,
                     recordingPath = @recordingPath 
                 WHERE channelID = @Id";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", channelConfig.Id);
            cmd.Parameters.AddWithValue("@Name", channelConfig.Name);
            cmd.Parameters.AddWithValue("@recordingPath", channelConfig.recordingPath);
            cmd.Parameters.AddWithValue("@workstationId", channelConfig.workstationId);
            cmd.Parameters.AddWithValue("@channelTypeId", channelConfig.workstationId); // double check this mapping
            cmd.Parameters.AddWithValue("@channelNetworkId", channelConfig.workstationId); // and this one
            cmd.Parameters.AddWithValue("@channelFamilyId", channelConfig.workstationId); // and this too
            cmd.Parameters.AddWithValue("@isActive", channelConfig.isActive);
            cmd.Parameters.AddWithValue("@isProduction", channelConfig.isProduction);
            cmd.Parameters.AddWithValue("@isRedundant", channelConfig.isRedundant);
            cmd.Parameters.AddWithValue("@isML", channelConfig.isML);
            cmd.Parameters.AddWithValue("@isFeatures", channelConfig.isFeatures);
            cmd.Parameters.AddWithValue("@isFeatureArchive", channelConfig.isFeatureArchive);
            cmd.Parameters.AddWithValue("@isBackup", channelConfig.isBackup);
            cmd.Parameters.AddWithValue("@isFTP", channelConfig.isFTP);


            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public ChannelConfig GetChannelConfigById(int channelId)
        {
            using var conn = new MySqlConnection(_connectionString);
            string query = @"SELECT 
                        channelID,
                        channelName,
                        isActive,
                        isBackup,
                        isML,
                        isFeatures,
                        isFeatureArchive,
                        isProduction,
                        isRedundant,
                        isFTP,
                        recordingPath,
                        recordingPC as workstationId,
                        channelTypeID,
                        channelFamilyID,
                        channelNetworkID
                    FROM pktvmedia.rechannel
                    WHERE channelID = @Id";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", channelId);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new ChannelConfig
                {
                    Id = reader.GetInt32("channelID"),
                    Name = reader.GetString("channelName"),
                    isActive = reader.GetBoolean("isActive"),
                    isBackup = reader.GetBoolean("isBackup"),
                    isML = reader.GetBoolean("isML"),
                    isFeatures = reader.GetBoolean("isFeatures"),
                    isFeatureArchive = reader.GetBoolean("isFeatureArchive"),
                    isProduction = reader.GetBoolean("isProduction"),
                    isRedundant = reader.GetBoolean("isRedundant"),
                    isFTP = reader.GetBoolean("isFTP"),
                    recordingPath = reader.GetString("recordingPath"),
                    workstationId = reader.GetInt32("workstationId"),
                    channelTypeId = reader.GetInt32("channelTypeID"),
                    channelFamilyId = reader.GetInt32("channelFamilyID"),
                    channelNetworkId = reader.GetInt32("channelNetworkID")
                };
            }

            return null;
        }

        public FeatureSettingViewModel GetFeatureSettings()
        {
            var model= new FeatureSettingViewModel();
            
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();

                string query = @"
                                SELECT 
                                    f.featureSettingID AS Id,
                                    f.featureFolder AS Folder,
                                    f.featurePath AS Path,
                                    w.workstationID AS Id,
                                    w.workstationName AS Name
                                FROM pktvmedia.refeaturesetting AS f
                                JOIN pktvmedia.mgWorkStation AS w ON f.featurePC = w.workStationID;
        ";

                model.FeatureSetting = connection.Query<FeatureSetting, WorkStation, FeatureSetting>(
                    query,
                    (feature, workstation) =>
                    {
                        feature.workstation = workstation;
                        return feature;
                    },
                    splitOn: "Id"
                ).ToList();

                
                model.workStationsList = connection.Query<WorkStation>(@"SELECT DISTINCT
                                                                    W.workStationID AS Id,
                                                                    W.workStationName AS Name
                                                                FROM
                                                                    pktvmedia.refeaturesetting AS f
                                                                INNER JOIN
                                                                     pktvmedia.mgWorkStation AS W ON f.featurePC = W.workStationID;").ToList();

                return model;

            }
        }

        public List<FTPSetting> GetFTPSettings()
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                var ftpSettings = connection.Query<FTPSetting>($"SELECT ftpSettingID AS Id,FTPAddressRemote as ftpAddress ,ftpFolderRemote as folder,ftpUsernameRemote as Username,ftpPasswordRemote as Password FROM pktvmedia.reftpsetting;").ToList();
                return ftpSettings;

            }
        }
        public void UpdateFTPSettings(FTPSetting fTPSetting)
        {

            string query = "UPDATE pktvmedia.reftpsetting SET ftpUsernameRemote = @Name, ftpAddressRemote = @ftpAddress,ftpPasswordRemote=@Password,ftpFolderRemote=@Folder WHERE ftpSettingID = @Id";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", fTPSetting.Id);
            cmd.Parameters.AddWithValue("@Name", fTPSetting.Username);
            cmd.Parameters.AddWithValue("@Password", fTPSetting.Password);
            cmd.Parameters.AddWithValue("@Folder", fTPSetting.Folder);

            cmd.Parameters.AddWithValue("@ftpAddress", fTPSetting.FTPAddress);


            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public void AddFTPSettings(FTPSetting fTPSetting)
        {
          
            string query = "INSERT INTO pktvmedia.reftpsetting(ftpAddress,ftpFolder,ftpUsername,ftpPassword,enbftpLocal,ftpAddressRemote,ftpFolderRemote,ftpUsernameRemote,ftpPasswordRemote,enbftpRemote) VALUES(@ftpAddress,@Folder,@Name,@Password,@enableLocal,@RemoteftpAddress,@RemoteFolder,@RemoteName,@RemotePassword,@enableRemote)";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);
            
            cmd.Parameters.AddWithValue("@Name", fTPSetting.Username);
            cmd.Parameters.AddWithValue("@Password", fTPSetting.Password);
            cmd.Parameters.AddWithValue("@Folder", fTPSetting.Folder);
            cmd.Parameters.AddWithValue("@enableLocal", 0);
            cmd.Parameters.AddWithValue("@ftpAddress", fTPSetting.FTPAddress);
            cmd.Parameters.AddWithValue("@RemoteName", fTPSetting.Username);
            cmd.Parameters.AddWithValue("@RemotePassword", fTPSetting.Password);
            cmd.Parameters.AddWithValue("@RemoteFolder", fTPSetting.Folder);

            cmd.Parameters.AddWithValue("@RemoteftpAddress", fTPSetting.FTPAddress);
            cmd.Parameters.AddWithValue("@enableRemote", 1);

           
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public FTPSetting GetFTPSettingById(int ftpSettingId)
        {
            using var connection = new MySqlConnection(_connectionString);
            var query = @"
                        SELECT 
                            ftpSettingID AS Id,
                            FTPAddressRemote AS ftpAddress,
                            ftpFolderRemote AS folder,
                            ftpUsernameRemote AS Username,
                            ftpPasswordRemote AS Password
                        FROM pktvmedia.reftpsetting
                        WHERE ftpSettingID = @ftpSettingId;
                    ";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@ftpSettingId", ftpSettingId);

            connection.Open();
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new FTPSetting
                {
                    Id = reader.GetInt32("Id"),
                    FTPAddress = reader.GetString("ftpAddress"),
                    Folder = reader.GetString("folder"),
                    Username = reader.GetString("Username"),
                    Password = reader.GetString("Password")
                };
            }

            return null;
        }

        public ChannelConfigViewModel GetChannelConfig()
        {
            var model = new ChannelConfigViewModel();
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
             model.ChannelConfig = connection.Query<ChannelConfig>($"SELECT channelID AS Id,channelName as Name,recordingPath,recordingPC AS workstationId,channelTypeID as channelTypeId, channelFamilyID as channelFamilyId,channelNetworkID as channelNetworkId, isBackup,isFeatures,isFTP,isProduction,isRedundant,isFeatureArchive,isML,isActive,channelTypeID,channelNetworkID,channelFamilyID FROM pktvmedia.rechannel;").ToList();
             model.WorkstationList = connection.Query<WorkStation>(@"SELECT 
                                                                    W.workStationID AS Id,
                                                                    W.workStationIP AS Name
                                                                FROM
                                                                
                                                                     pktvmedia.mgWorkStation AS W ").ToList();
                model.ChannelFamilyList= connection.Query<ChannelFamily>(@"SELECT 
                                                                    f.channelFamilyID AS Id,
                                                                    f.channelFamilyName AS Name
                                                                FROM
                                                                
                                                                     pktvmedia.rechannelfamily AS f ").ToList();
                model.ChannelNetworkList = connection.Query<ChannelNetwork>(@"SELECT 
                                                                    f.channelNetworkID AS Id,
                                                                    f.channelNetworkName AS Name
                                                                FROM
                                                                
                                                                     pktvmedia.rechannelnetwork AS f ").ToList();
                model.ChannelTypeList = connection.Query<ChannelType>(@"SELECT 
                                                                    f.channelTypeID AS Id,
                                                                    f.channelTypeName AS Name
                                                                FROM
                                                                
                                                                     pktvmedia.rechanneltype AS f").ToList();
                return model;

            }
        }
        public void AddFeatureSetting(FeatureSetting featureSetting)
        {
            

            string query = "INSERT INTO pktvmedia.refeaturesetting (featurePC,featureFolder,featurePath) VALUES (@PC,@Folder,@Path)";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);

           
            cmd.Parameters.AddWithValue("@PC", featureSetting.workstationId);
            cmd.Parameters.AddWithValue("@Folder", featureSetting.Folder);
            cmd.Parameters.AddWithValue("@Path", featureSetting.Path);
          

            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public void UpdateFeatureSetting(FeatureSetting featureSetting)
        {

            string query = "UPDATE pktvmedia.refeaturesetting SET featurePC = @PC,featureFolder=@Folder,featurePath=@Path WHERE featureSettingID = @Id";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", featureSetting.Id);
            cmd.Parameters.AddWithValue("@PC", featureSetting.workstationId);
            cmd.Parameters.AddWithValue("@Folder", featureSetting.Folder);
            cmd.Parameters.AddWithValue("@Path", featureSetting.Path);

          


            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public FeatureSetting GetFeatureSettingById(int featureSettingId)
        {
            using var connection = new MySqlConnection(_connectionString);
            var query = @"
        SELECT 
            featureSettingID,
            featurePC,
            featureFolder,
            featurePath
        FROM pktvmedia.refeaturesetting
        WHERE featureSettingID = @Id;
    ";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", featureSettingId);

            connection.Open();
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new FeatureSetting
                {
                    Id = reader.GetInt32("featureSettingID"),
                    workstationId= reader.GetInt32("featurePC"),
                    workstation = new WorkStation
                    {
                        Id = reader.GetInt32("featurePC")
                        // If needed, fetch full workstation details via another method
                    },
                    Folder = reader.GetString("featureFolder"),
                    Path = reader.GetString("featurePath")
                };
            }

            return null;
        }

    }
}
