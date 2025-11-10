using System.Collections.Generic;
using System.Security.Claims;
using System.Text.RegularExpressions;
using Admin.Models;
using Dapper;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;

using MySql.Data.MySqlClient;
using System.Reflection.PortableExecutable;
using System.Data;
using Microsoft.AspNetCore.Authorization;

namespace Admin.Services
{
    public class UserServices
    {
        private readonly string _connectionString;
       
        public UserServices(IConfiguration configuration)
        {
           
            _connectionString = configuration.GetConnectionString("MainConnection");

        }
        public object GetUsersData(IFormCollection request)
        {
            int draw = Convert.ToInt32(request["draw"]);
            int start = Convert.ToInt32(request["start"]);
            int length = Convert.ToInt32(request["length"]);
            string search = request["search[value]"];
            string sortColumnIndex = request["order[0][column]"];
            string sortDirection = request["order[0][dir]"];
            string sortColumnName = request[$"columns[{sortColumnIndex}][data]"];
            string statusFilter = request["status"];
            string groupFilter = request["group"];

            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            // ------------------------
            // WHERE clause for filtering
            // ------------------------
            string whereClause = " WHERE 1 = 1 ";

            if (statusFilter == "active")
                whereClause += " AND u.isActive = 1 ";
            else if (statusFilter == "inactive")
                whereClause += " AND u.isActive = 0 ";

            if (!string.IsNullOrEmpty(search))
                whereClause += " AND u.userName LIKE @Search ";

            // ------------------------
            // Total count (all users, no filters)
            // ------------------------
            string totalQuery = "SELECT COUNT(DISTINCT u.userID) FROM pktvmedia.mguser u";
            int recordsTotal = connection.ExecuteScalar<int>(totalQuery);

            // ------------------------
            // Filtered count
            // ------------------------
            string filteredCountQuery = $@"
        SELECT COUNT(*) FROM (
            SELECT u.userID
            FROM pktvmedia.mguser u
            LEFT JOIN pktvmedia.mgUserGroup ug ON u.userID = ug.userID
            LEFT JOIN pktvmedia.mgGroup g ON ug.groupID = g.groupID AND g.isActive = 1
            {whereClause}
            GROUP BY u.userID
            {(string.IsNullOrEmpty(groupFilter) ? "" : " HAVING FIND_IN_SET(@Group, GROUP_CONCAT(g.groupID)) ")}
        ) AS sub";

            int recordsFiltered = connection.ExecuteScalar<int>(filteredCountQuery, new
            {
                Search = $"%{search}%",
                Group = groupFilter
            });

            // ------------------------
            // Data query
            // ------------------------
            string dataQuery = $@"
        SELECT
            u.userID AS Id,
            u.userName AS Name,
            u.userLoginID as LoginId,
            u.insertDate as CreatedOn,
            u.editDate as ModifiedOn,
            u.isActive AS isActive,
            GROUP_CONCAT(g.groupName SEPARATOR ',') AS GroupNames,
            GROUP_CONCAT(g.groupID SEPARATOR ',') AS GroupIds
        FROM pktvmedia.mguser u
        LEFT JOIN pktvmedia.mgUserGroup ug ON u.userID = ug.userID
        LEFT JOIN pktvmedia.mgGroup g ON ug.groupID = g.groupID AND g.isActive = 1
        {whereClause}
        GROUP BY u.userID, u.userName, u.insertDate, u.editDate, u.isActive
        {(string.IsNullOrEmpty(groupFilter) ? "" : " HAVING FIND_IN_SET(@Group, GROUP_CONCAT(g.groupID)) ")}
        ORDER BY " + sortColumnName + " " + sortDirection + @"
        LIMIT @Start, @Length";

            var users = connection.Query<User>(dataQuery, new
            {
                Start = start,
                Length = length,
                Search = $"%{search}%",
                Group = groupFilter
            }).ToList();

            return new
            {
                draw = draw,
                recordsTotal = recordsTotal,
                recordsFiltered = recordsFiltered,
                data = users
            };
        }

        public UserViewModel GetUsers()
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();

                var userViewModel = new UserViewModel();
                userViewModel.users = connection.Query<User>(
                    @"SELECT 
                    u.userID AS Id,
                    u.userName AS Name,
                    u.userLoginID as loginId,
                   
                    u.isActive,
                    GROUP_CONCAT(g.groupName SEPARATOR ',') AS GroupNames,
                GROUP_CONCAT(g.groupID SEPARATOR ',') AS GroupIds
                    FROM pktvmedia.mguser u
                    LEFT JOIN pktvmedia.mgUserGroup ug 
                    ON u.userID = ug.userID AND ug.isActive = 1
                    LEFT JOIN pktvmedia.mgGroup g 
                    ON ug.groupID = g.groupID AND g.isActive = 1
                    
                    GROUP BY u.userID, u.userName, u.isActive"
                ).ToList();

                userViewModel.groups = connection.Query<Groups>("select groupID as Id ,groupName as Name from pktvmedia.mgGroup;").ToList();
                return userViewModel;
            }
        }
        public List<Groups> GetGroups()
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();

                var groups = new List<Groups>();

                groups = connection.Query<Groups>("select groupID as Id,groupName as Name,insertDate as CreatedOn,editDate as ModifiedOn,isActive from pktvmedia.mgGroup;").ToList();

                return groups;
            }
        }
        public AddUserViewModel GetUserById(int userId)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            // Step 1: Fetch user details
            var userQuery = @"
                            SELECT 
                                userID,
                                userName,
                                userPassword,
                                isActive
                            FROM pktvmedia.mguser
                            WHERE userID = @userId;
                        ";

            using var userCommand = new MySqlCommand(userQuery, connection);
            userCommand.Parameters.AddWithValue("@userId", userId);

            AddUserViewModel user = null;

            using (var reader = userCommand.ExecuteReader())
            {
                if (reader.Read())
                {
                    user = new AddUserViewModel
                    {
                        Id = reader.GetInt32("userID"),
                        Name = reader.GetString("userName"),
                        Password = reader.GetString("userPassword"),
                        ConfirmPassword = reader.GetString("userPassword"), // to satisfy validation
                        isActive = reader.GetBoolean("isActive"),
                        GroupIds = new List<int>() // temporarily empty
                    };
                }
            }

            if (user == null)
                return null;

            // Step 2: Fetch related group IDs from mgUserGroup
            var groupQuery = @"
                            SELECT groupID
                            FROM pktvmedia.mgUserGroup
                            WHERE userID = @userId;
                        ";

            using var groupCommand = new MySqlCommand(groupQuery, connection);
            groupCommand.Parameters.AddWithValue("@userId", userId);

            using var groupReader = groupCommand.ExecuteReader();
            while (groupReader.Read())
            {
                user.GroupIds.Add(groupReader.GetInt32("groupID"));
            }

            return user;
        }

        [Authorize(Policy = "AdminOnly")]
        public void AddUser(AddUserViewModel addUserViewModel)
        {
            int? userId = GlobalUser.UserId;
            if (userId == null) throw new Exception("User ID not set");

            string userInsertQuery = @"
                                        INSERT INTO pktvmedia.mguser (userName, userLoginID, userPassword, isActive, insertID)
                                        VALUES (@Name, @Name, MD5(@Password), @isActive, @insertID);
                                        SELECT LAST_INSERT_ID();";

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            using var transaction = conn.BeginTransaction();
            try
            {
                // Insert user
                using var cmd = new MySqlCommand(userInsertQuery, conn, transaction);
                cmd.Parameters.AddWithValue("@Name", addUserViewModel.Name);
                cmd.Parameters.AddWithValue("@Password", addUserViewModel.Password);
                cmd.Parameters.AddWithValue("@isActive", addUserViewModel.isActive);
                cmd.Parameters.AddWithValue("@insertID", userId);

                int insertedUserId = Convert.ToInt32(cmd.ExecuteScalar());

                // Insert groups
                if (addUserViewModel.GroupIds != null && addUserViewModel.GroupIds.Any())
                {
                    string groupInsertQuery = @"
                                                INSERT INTO pktvmedia.mgUserGroup (userID, groupID, isActive, insertID)
                                                VALUES (@UserID, @GroupID, 1, @insertID);";

                    foreach (var groupId in addUserViewModel.GroupIds)
                    {
                        using var groupCmd = new MySqlCommand(groupInsertQuery, conn, transaction);
                        groupCmd.Parameters.AddWithValue("@UserID", insertedUserId);
                        groupCmd.Parameters.AddWithValue("@GroupID", groupId);
                        groupCmd.Parameters.AddWithValue("@insertID", userId);
                        groupCmd.ExecuteNonQuery();
                    }
                }

                // Commit if all good
                transaction.Commit();
            }
            catch
            {
                // Rollback if any error
                transaction.Rollback();
                throw;
            }
        }

        public Groups GetGroupById(int groupId)
        {
            using var connection = new MySqlConnection(_connectionString);
            var query = @"
                        SELECT 
                            groupID, 
                            groupName, 
                            isActive 
                        FROM pktvmedia.mgGroup 
                        WHERE groupID = @groupId;
                    ";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@groupId", groupId);

            connection.Open();
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new Groups
                {
                    Id = reader.GetInt32("groupID"),
                    Name = reader.GetString("groupName"),
                    isActive = reader.GetBoolean("isActive")
                };
            }

            return null; // No group found with the given ID
        }

        public void SignUpUser(AddUserViewModel addUserViewModel)
        {
            string userInsertQuery = @"
                                        INSERT INTO pktvmedia.mguser (userName, userLoginID, userPassword, isActive, insertID)
                                        VALUES (@Name, @Name, MD5(@Password), @isActive, 1);
                                        SELECT LAST_INSERT_ID();";

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            using var cmd = new MySqlCommand(userInsertQuery, conn);
            cmd.Parameters.AddWithValue("@Name", addUserViewModel.Name);
            cmd.Parameters.AddWithValue("@Password", addUserViewModel.Password);
            cmd.Parameters.AddWithValue("@isActive", addUserViewModel.isActive);

        }
        public async Task<(bool success, int userId, string username, List<int> groupIds)> LoginUserAsync(string username, string password)
        {
            string query = @"SELECT pktvmedia.sl_LoginAuthentication(@LoginID, @Password);";

            using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            // Step 1: Get userId from function
            int userId = 0;
            using (var cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@LoginID", username);
                cmd.Parameters.AddWithValue("@Password", password);

                var result = await cmd.ExecuteScalarAsync();
                if (result == null || !int.TryParse(result.ToString(), out userId) || userId < 1||userId==3)
                {
                    return (false, 0, null, null); // Login failed
                }
            }

            // Step 2: Get userName using userId
            string userName = null;
            using (var userCmd = new MySqlCommand("SELECT userName FROM pktvmedia.mguser WHERE userID = @UserId;", conn))
            {
                userCmd.Parameters.AddWithValue("@UserId", userId);

                using var userReader = await userCmd.ExecuteReaderAsync();
                if (await userReader.ReadAsync())
                {
                    userName = userReader["userName"]?.ToString();
                }
            } // userReader closed here

            // Step 3: Get group IDs
            var groupIds = new List<int>();
            string groupQuery = @"
                                SELECT 
                                    GROUP_CONCAT(g.groupID SEPARATOR ',') AS GroupIds
                                FROM pktvmedia.mgUserGroup ug
                                LEFT JOIN pktvmedia.mgGroup g ON ug.groupID = g.groupID AND g.isActive = 1
                                WHERE ug.userID = @UserId AND ug.isActive = 1
                                GROUP BY ug.userID;";

            using (var groupCmd = new MySqlCommand(groupQuery, conn))
            {
                groupCmd.Parameters.AddWithValue("@UserId", userId);

                using var groupReader = await groupCmd.ExecuteReaderAsync();
                if (await groupReader.ReadAsync())
                {
                    string groupIdsStr = groupReader["GroupIds"]?.ToString();
                    if (!string.IsNullOrEmpty(groupIdsStr))
                    {
                        groupIds = groupIdsStr
                            .Split(',')
                            .Select(id => int.TryParse(id, out var val) ? val : 0)
                            .Where(val => val > 0)
                            .ToList();
                    }
                }
            }

            return (true, userId, userName, groupIds);
        }

      
        public void EditUser(EditUserViewModel editUserViewModel)
        {
            string updateUserQuery = @"
                                    UPDATE pktvmedia.mguser 
                                    SET userName = @Name,
                                   
                                        isActive = @IsActive
                                    WHERE userID = @UserID;";

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            using var updateCmd = new MySqlCommand(updateUserQuery, conn);
            updateCmd.Parameters.AddWithValue("@Name", editUserViewModel.Name);
            updateCmd.Parameters.AddWithValue("@IsActive", editUserViewModel.isActive);
            updateCmd.Parameters.AddWithValue("@UserID", editUserViewModel.Id);
            updateCmd.ExecuteNonQuery();

            // Optional: Update password if user entered it
           

            // Step 1: Delete all old user-group mappings
            string deleteOldGroupsQuery = "DELETE FROM pktvmedia.mgUserGroup WHERE userID = @UserID;";
            using var deleteCmd = new MySqlCommand(deleteOldGroupsQuery, conn);
            deleteCmd.Parameters.AddWithValue("@UserID", editUserViewModel.Id);
            deleteCmd.ExecuteNonQuery();

            // Step 2: Insert new group mappings
            if (editUserViewModel.GroupIds != null && editUserViewModel.GroupIds.Any())
            {
                foreach (var groupId in editUserViewModel.GroupIds)
                {
                    string insertGroupQuery = @"
                                                INSERT INTO pktvmedia.mgUserGroup (userID, groupID, isActive, insertID)
                                                VALUES (@UserID, @GroupID, 1, 1);";

                    using var groupCmd = new MySqlCommand(insertGroupQuery, conn);
                    groupCmd.Parameters.AddWithValue("@UserID", editUserViewModel.Id);
                    groupCmd.Parameters.AddWithValue("@GroupID", groupId);
                    groupCmd.ExecuteNonQuery();
                }
            }
        }
        
        public void EditPassword(int userId, string password)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            if (!string.IsNullOrWhiteSpace(password))
            {
                string updatePasswordQuery = @"
            UPDATE pktvmedia.mguser 
            SET userPassword = MD5(@Password)
            WHERE userID = @UserID;";

                using var passCmd = new MySqlCommand(updatePasswordQuery, conn);
                passCmd.Parameters.AddWithValue("@Password", password);
                passCmd.Parameters.AddWithValue("@UserID", userId);

                int rowsAffected = passCmd.ExecuteNonQuery();
                Console.WriteLine($"{rowsAffected} password(s) updated.");
            }
        }

        public void AddGroup(Groups group)
        {

            int? userId = GlobalUser.UserId;
            if (userId == null) throw new Exception("User ID not set");
            string query = "INSERT INTO pktvmedia.mgGroup (groupName,isActive,insertID) VALUES (@Name, @isActive,@insertID)";


            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@Name", group.Name);
            cmd.Parameters.AddWithValue("@isActive", group.isActive);
            cmd.Parameters.AddWithValue("@insertID", userId);


            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public void UpdateGroup(Groups group)
        {
            string query = "UPDATE pktvmedia.mgGroup SET groupName = @Name, isActive = @isActive WHERE groupID = @Id";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@Id", group.Id);
            cmd.Parameters.AddWithValue("@Name", group.Name);
            cmd.Parameters.AddWithValue("@isActive", group.isActive);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public UserGroupDetailsModel GetGroupDetail()
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();

                var groupsDetail = new UserGroupDetailsModel();

                groupsDetail.users = connection.Query<User>("SELECT \r\n    u.userID AS Id,\r\n    u.userName AS Name,\r\n    u.isActive,\r\n    GROUP_CONCAT(g.groupName SEPARATOR ',') AS GroupNames\r\nFROM pktvmedia.mguser u\r\nLEFT JOIN pktvmedia.mgUserGroup ug \r\n    ON u.userID = ug.userID AND ug.isActive = 1\r\nLEFT JOIN pktvmedia.mgGroup g \r\n    ON ug.groupID = g.groupID AND g.isActive = 1\r\nWHERE YEAR(u.insertDate) = YEAR(CURDATE())\r\nGROUP BY u.userID, u.userName, u.isActive;\r\n").ToList();
                groupsDetail.groups= connection.Query<Groups>("select groupID as Id,groupName as Name,isActive from pktvmedia.mgGroup;").ToList();
                return groupsDetail;
            }
        }
        //public GroupRightsViewModel GetGroupRights()
        //{
        //    using (var connection = new MySqlConnection(_connectionString))
        //    {
        //        connection.Open();

        //        var groupRightViewModel = new GroupRightsViewModel();

        //        groupRightViewModel.Groups = connection.Query<Groups>("select groupName as Name from pktvmedia.mgGroup;").ToList();
        //        groupRightViewModel.Applications = connection.Query<Application>("select applicationName as Name from pktvmedia.mgapplication;").ToList();
        //        groupRightViewModel.ApplicationModules = connection.Query<ApplicationModule>("select applicationModuleName as Name from pktvmedia.mgapplicationmodule;").ToList();

        //        return groupRightViewModel;
        //    }
        //}

    }
}
