using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Data;
using MySql.Data.MySqlClient;
using Admin.Models;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Dynamic;
using System.Drawing.Printing;
using System.Reflection;

namespace Admin.Services
{
    public class BrandServices
    {
        private readonly string _connectionString;
        public BrandServices(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MainConnection");
        }
        public (int totalRecords, List<Brand> data) GetPagedBrands(int skip, int pageSize, string search, string subcategoryId, string statusFilter)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();

                string countQuery = "SELECT COUNT(*) FROM pktvmedia.bdbrand b ";
                string filteredQuery = @"SELECT 
                  b.brandID AS Id,
                  b.brandName AS Name,
              
                ca.categoryName as categoryName,
                  b.subcategoryID AS SubcategoryId,
                  s.subcategoryName AS subcategoryName,
                  NULLIF(b.insertDate, '0000-00-00 00:00:00') as CreatedOn,
                  NULLIF(b.edDate, '0000-00-00 00:00:00') as ModifiedOn,
                  s.categoryID as categoryId,
                  c.companyName AS CompanyName,
                  b.companyID AS CompanyId,
                  a.agencyName AS `Agency Name`,
                  b.agencyID AS agencyId,
                  b.isActive AS isActive
              FROM
                  pktvmedia.bdbrand AS b
              LEFT JOIN pktvmedia.bdsubcategory AS s ON b.subcategoryID = s.subcategoryID
              LEFT JOIN pktvmedia.bdcategory AS ca ON s.categoryID = ca.categoryID
              LEFT JOIN pktvmedia.bdcompany AS c ON b.companyID = c.companyID
              LEFT JOIN pktvmedia.bdagency AS a ON b.agencyID = a.agencyID";

                var conditions = new List<string>();
                var parameters = new DynamicParameters();
                parameters.Add("Skip", skip);
                parameters.Add("PageSize", pageSize);

                if (!string.IsNullOrWhiteSpace(search))
                {
                    conditions.Add("b.brandName LIKE @Search");
                    parameters.Add("Search", $"%{search}%");
                }

                if (!string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "all")
                {
                    if (statusFilter == "1" || statusFilter == "0")
                    {
                        conditions.Add("b.isActive = @StatusFilter");
                        parameters.Add("StatusFilter", Convert.ToInt32(statusFilter));
                    }
                }

                if (!string.IsNullOrWhiteSpace(subcategoryId))
                {
                    conditions.Add("b.subcategoryID = @SubcategoryId");
                    parameters.Add("SubcategoryId", Convert.ToInt32(subcategoryId));
                }

                if (conditions.Count > 0)
                {
                    string whereClause = " WHERE " + string.Join(" AND ", conditions);
                    countQuery += whereClause;
                    filteredQuery += whereClause;
                }

                filteredQuery += " LIMIT @Skip, @PageSize";

                int recordsTotal = connection.ExecuteScalar<int>(countQuery, parameters);
                var data = connection.Query<Brand>(filteredQuery, parameters).ToList();

                return (recordsTotal, data);
            }
        }
        public (int totalRecords, int filteredRecords, List<Company> companies) GetPagedCompanies(
       int draw,
       int start,
       int length,
       string search,
       string agencyId,
       string status)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();

                string baseQuery = @"SELECT companyID AS Id, companyName AS Name, isActive, insertDate as CreatedOn, editDate as ModifiedOn, defaultAgencyID AS AgencyId 
                                 FROM pktvmedia.bdcompany";
                string countQuery = "SELECT COUNT(*) FROM pktvmedia.bdcompany";
                string whereClause = "";
                var parameters = new DynamicParameters();

                // Filtering by agencyId
                if (!string.IsNullOrEmpty(agencyId))
                {
                    whereClause += " WHERE defaultAgencyID = @AgencyId";
                    parameters.Add("AgencyId", agencyId);
                }

                // Filtering by status (active/inactive)
                if (!string.IsNullOrEmpty(status))
                {
                    if (status == "active" || status == "inactive")
                    {
                        bool isActive = status == "active";
                        whereClause += string.IsNullOrEmpty(whereClause) ? " WHERE" : " AND";
                        whereClause += " isActive = @IsActive";
                        parameters.Add("IsActive", isActive);
                    }
                }

                // Search filter
                if (!string.IsNullOrEmpty(search))
                {
                    whereClause += string.IsNullOrEmpty(whereClause) ? " WHERE" : " AND";
                    whereClause += " companyName LIKE @Search";
                    parameters.Add("Search", $"%{search}%");
                }

                // Count queries
                int totalRecords = connection.ExecuteScalar<int>(countQuery);
                int filteredRecords = connection.ExecuteScalar<int>(countQuery + whereClause, parameters);

                // Final paginated query
                string finalQuery = baseQuery + whereClause + " ORDER BY companyID LIMIT @Start, @Length";
                parameters.Add("Start", start);
                parameters.Add("Length", length);

                var companies = connection.Query<Company>(finalQuery, parameters).ToList();

                return (totalRecords, filteredRecords, companies);
            }
        }
        public List<Agency> GetAgencies()
        {

            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                var agencies=new List<Agency>();
               
                agencies = connection.Query<Agency>("select agencyID as Id,agencyName as Name,isActive,insertDate as CreatedOn,editDate as ModifiedOn from pktvmedia.bdagency;").ToList();

                return agencies;
            }
         

        }
        public Agency GetAgency(int agencyId)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                var query = "SELECT agencyID, agencyName, isActive FROM pktvmedia.bdagency WHERE agencyID = @agencyId";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.CommandType = CommandType.Text;
                    command.Parameters.AddWithValue("@agencyId", agencyId);

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Agency
                            {
                                Id = reader.GetInt32("agencyID"),
                                Name = reader.GetString("agencyName"),
                                isActive = reader.GetBoolean("isActive")
                            };
                        }
                        else
                        {
                            return null; // Or throw an exception if not found
                        }
                    }
                }
            }
        }

        public void AddAgency(Agency agency)
        {
            int? userId = GlobalUser.UserId;
            if (userId == null) throw new Exception("User ID not set");


            string query = "INSERT INTO pktvmedia.bdagency (agencyName,isActive,insertID) VALUES (@Name, @isActive,@UserId)";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@Name", agency.Name);
            cmd.Parameters.AddWithValue("@isActive",agency.isActive);
            cmd.Parameters.AddWithValue("@UserId", userId);



            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public void AddCategory(Category category)
        {

            int? userId = GlobalUser.UserId;
            if (userId == null) throw new Exception("User ID not set");
            string query = "INSERT INTO pktvmedia.bdcategory (categoryName,isActive,insertID) VALUES (@Name, @isActive,@UserId)";


            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@Name", category.Name);
            cmd.Parameters.AddWithValue("@isActive", category.isActive);
            cmd.Parameters.AddWithValue("@UserId", userId);


            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public void UpdateCategory(Category category)
        {
            string query = "UPDATE pktvmedia.bdcategory SET categoryName = @Name, isActive = @isActive WHERE categoryID = @Id";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@Id", category.Id);
            cmd.Parameters.AddWithValue("@Name", category.Name);
            cmd.Parameters.AddWithValue("@isActive", category.isActive);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public void UpdateAgency(Agency agency)
        {
            string query = "UPDATE pktvmedia.bdagency SET agencyName = @Name, isActive = @isActive WHERE agencyID = @Id";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@Id", agency.Id);
            cmd.Parameters.AddWithValue("@Name", agency.Name);
            cmd.Parameters.AddWithValue("@isActive", agency.isActive);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public Brand GetBrandById(int brandId)
        {
            using var connection = new MySqlConnection(_connectionString);

            var query = @"
                        SELECT 
                            brandID,
                            brandName,
                            isActive,
                            companyID,
                            agencyID,
                            subcategoryID
                        FROM pktvmedia.bdbrand
                        WHERE brandID = @brandId;
                    ";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@brandId", brandId);

            connection.Open();
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new Brand
                {
                    Id = reader.GetInt32("brandID"),
                    Name = reader.GetString("brandName"),
                    isActive = reader.GetBoolean("isActive"),
                    companyId = reader.GetInt32("companyID"),
                    agencyId = reader.GetInt32("agencyID"),
                    subcategoryId = reader.GetInt32("subcategoryID"),

                    // Set these as null or default because bdbrand table doesn't contain them
                    companyName = null,
                    agencyName = null,
                    subcategoryName = null,
                    categoryId = 0 // or any default value
                };
            }

            return null;
        }
        public Category GetCategoryById(int categoryId)
        {
            using var connection = new MySqlConnection(_connectionString);

            var query = @"
                        SELECT 
                            categoryID, categoryName, isActive
                        FROM pktvmedia.bdcategory
                        WHERE categoryID = @categoryId;
                    ";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@categoryId", categoryId);

            connection.Open();
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new Category
                {
                    Id = reader.GetInt32("categoryID"),
                    Name = reader.GetString("categoryName"),
                    isActive = reader.GetBoolean("isActive")
                };
            }

            return null;
        }

        public AddCaptionViewModel GetCaptionById(int captionId)
        {
            using var connection = new MySqlConnection(_connectionString);

            var query = @"
                        SELECT 
                            captionID AS Id,
                            captionName,
                            commercialTypeID,
                            brandID,
                            isActive
                        FROM pktvmedia.bdcaption
                        WHERE captionID = @captionId;
                    ";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@captionId", captionId);

            connection.Open();
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new AddCaptionViewModel
                {
                    Id = reader.GetInt32("Id"),
                    captionName = reader.GetString("captionName"),
                    commercialTypeId = reader.GetInt32("commercialTypeID"),
                    brandId = reader.GetInt32("brandID"),
                    isActive = reader.GetBoolean("isActive")
                };
            }

            return null;
        }



        public BrandViewModel GetBrand()
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();

                var brandViewModel = new BrandViewModel();

                
                brandViewModel.Categories = connection.Query<Category>("select categoryID as Id, categoryName as Name from pktvmedia.bdcategory;").ToList();
                var categoryId = brandViewModel.Categories.FirstOrDefault()?.Id;

                brandViewModel.Companies= connection.Query<Company>($"select companyID AS Id,companyName as Name,isActive from pktvmedia.bdcompany ;").ToList();
                brandViewModel.agencies= connection.Query<Agency>("select agencyID as Id, agencyName as Name from pktvmedia.bdagency;").ToList();
                brandViewModel.Subcategories = connection.Query<Subcategory>($"select subcategoryID as Id, subcategoryName as Name from pktvmedia.bdsubcategory where categoryID={categoryId};").ToList();
                var subcategoryId =  brandViewModel.Subcategories.FirstOrDefault()?.Id;
               // brandViewModel.Brands = connection.Query<Brand>($"select brandID as Id, brandName as Name, isActive as isActive from pktvmedia.bdbrand ;").ToList();
                //where subcategoryID = { subcategoryId }
                return brandViewModel;
            }
        }
        public void AddBrand(AddBrandViewModel addBrandViewModel)
        {
            int? userId = GlobalUser.UserId;
            if (userId == null) throw new Exception("User ID not set");
            
            var columns = new List<string> { "brandName", "subcategoryID", "isActive", "insertID" };
            var parameters = new List<string> { "@Name", "@SubcategoryId", "@isActive", "@UserId" }; // insertID hardcoded as 1

            if (addBrandViewModel.companyId != null)
            {
                columns.Insert(2, "companyID");  // insert in appropriate order
                parameters.Insert(2, "@CompanyId");
            }

            if (addBrandViewModel.agencyId != null)
            {
                columns.Insert(3, "agencyID");
                parameters.Insert(3, "@AgencyId");
            }

            string query = $"INSERT INTO pktvmedia.bdbrand ({string.Join(",", columns)}) VALUES ({string.Join(",", parameters)})";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);

            // Required parameters
            cmd.Parameters.AddWithValue("@Name", addBrandViewModel.brandName);
            cmd.Parameters.AddWithValue("@SubcategoryId", addBrandViewModel.subcategoryId);
            cmd.Parameters.AddWithValue("@isActive", addBrandViewModel.isActive);
            cmd.Parameters.AddWithValue("@UserId", userId);
            // Optional parameters
            if (addBrandViewModel.companyId != null)
            {
                cmd.Parameters.AddWithValue("@CompanyId", addBrandViewModel.companyId);
            }

            if (addBrandViewModel.agencyId != null)
            {
                cmd.Parameters.AddWithValue("@AgencyId", addBrandViewModel.agencyId);
            }

            conn.Open();
            cmd.ExecuteNonQuery();
            int insertedBrandId = (int)cmd.LastInsertedId;
            string variantQuery = "INSERT INTO pktvmedia.bdvarient (brandID, varientName, isActive, insertID) VALUES (@BrandId, @Name, @IsActive, @UserId)";

            using var variantCmd = new MySqlCommand(variantQuery, conn);
            variantCmd.Parameters.AddWithValue("@BrandId", insertedBrandId);
            variantCmd.Parameters.AddWithValue("@Name", "All");
            variantCmd.Parameters.AddWithValue("@IsActive", 1);
            variantCmd.Parameters.AddWithValue("@UserId", userId);

            variantCmd.ExecuteNonQuery();
        }

        public void UpdateBrand(AddBrandViewModel addBrandViewModel)
        {
            var updates = new List<string>
    {
        "brandName = @Name",
        "subcategoryID = @SubcategoryId",
        "isActive = @isActive"
    };

            if (addBrandViewModel.companyId != null)
            {
                updates.Add("companyID = @CompanyId");
            }

            if (addBrandViewModel.agencyId != null)
            {
                updates.Add("agencyID = @AgencyId");
            }

            string query = $"UPDATE pktvmedia.bdbrand SET {string.Join(", ", updates)} WHERE brandID = @BrandId";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);

            // Required parameters
            cmd.Parameters.AddWithValue("@Name", addBrandViewModel.brandName);
            cmd.Parameters.AddWithValue("@SubcategoryId", addBrandViewModel.subcategoryId);
            cmd.Parameters.AddWithValue("@isActive", addBrandViewModel.isActive);
            cmd.Parameters.AddWithValue("@BrandId", addBrandViewModel.brandId);

            // Optional parameters
            if (addBrandViewModel.companyId != null)
            {
                cmd.Parameters.AddWithValue("@CompanyId", addBrandViewModel.companyId);
            }

            if (addBrandViewModel.agencyId != null)
            {
                cmd.Parameters.AddWithValue("@AgencyId", addBrandViewModel.agencyId);
            }

            conn.Open();
            cmd.ExecuteNonQuery();
        }


        public List<Subcategory> GetSubcategorybycatId(int categoryId)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                var Subcategories = connection.Query<Subcategory>($"select subcategoryID as Id, subcategoryName as Name,isActive,categoryID from pktvmedia.bdsubcategory where categoryID{categoryId};").ToList();
                return Subcategories;

            }
        }
        public void AddSubcategory(AddSubcategoryViewModel addSubcategoryViewModel)
        {
            int? userId = GlobalUser.UserId;
            if (userId == null) throw new Exception("User ID not set");

            string query = "INSERT INTO pktvmedia.bdsubcategory (subcategoryName,categoryID,isActive,insertID) VALUES (@Name,@CategoryId, @isActive,@UserId)";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@Name", addSubcategoryViewModel.Name);
            cmd.Parameters.AddWithValue("@CategoryId", addSubcategoryViewModel.categoryId);
            cmd.Parameters.AddWithValue("@isActive", addSubcategoryViewModel.isActive);
            cmd.Parameters.AddWithValue("@UserId", userId);


            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public void UpdateSubcategory(AddSubcategoryViewModel addSubcategoryViewModel)
        {

            string query = "UPDATE pktvmedia.bdsubcategory SET subcategoryName = @Name, isActive = @isActive,categoryID=@CategoryId WHERE subcategoryID = @Id";
          
            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", addSubcategoryViewModel.Id);
            cmd.Parameters.AddWithValue("@Name", addSubcategoryViewModel.Name);
            cmd.Parameters.AddWithValue("@CategoryId", addSubcategoryViewModel.categoryId);
            cmd.Parameters.AddWithValue("@isActive", addSubcategoryViewModel.isActive);


            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public List<Brand> GetBrandsBySubcategory(int subcategoryId)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();

                var brands = connection.Query<Brand>(@"
                SELECT 
                    b.brandID AS Id,
                    b.brandName AS Name,
                    b.subcategoryID AS SubcategoryId,
                    b.insertDate as CreatedOn,
                    b.edDate as ModifiedOn,
                    s.subcategoryName AS SubcategoryName,
                    s.categoryID AS categoryId,
                    c.companyName AS CompanyName,
                    b.companyID AS CompanyId,
                    a.agencyName AS `Agency Name`,
                    b.agencyID AS agencyId,
                    b.isActive AS `isActive`
                FROM
                    pktvmedia.bdbrand AS b
                LEFT JOIN pktvmedia.bdsubcategory AS s ON b.subcategoryID = s.subcategoryID
                LEFT JOIN pktvmedia.bdcategory AS ca ON s.categoryID = ca.categoryID
                LEFT JOIN pktvmedia.bdcompany AS c ON b.companyID = c.companyID
                LEFT JOIN pktvmedia.bdagency AS a ON b.agencyID = a.agencyID
                WHERE b.subcategoryID = @subcategoryId;",
                    new { subcategoryId } // pass the parameter here
                ).ToList();
                return brands;
            }
        }


       
        public CaptionViewModel GetCaption(int? brandID = null, int? commercialTypeID = null)
        {
            //int? brandID = null, int? commercialTypeID = null
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();

                var captionViewModel = new CaptionViewModel();

                captionViewModel.Brands = connection.Query<Brand>("SELECT    brandID AS Id, brandName AS Name\r\nFROM\r\n    pktvmedia.bdbrand\r\nWHERE\r\n    brandID IN (SELECT DISTINCT\r\n            brandID\r\n        FROM\r\n            pktvmedia.bdcaption\r\n        WHERE\r\n            DATE(insertDate) >= DATE_SUB(CURDATE(), INTERVAL 6 MONTH));").ToList();
                //var brandId = brandID.Value;

                // var brandId = brandID.HasValue ? brandID.Value : 0;
                captionViewModel.CommercialType = connection.Query<CommercialType>("select commercialTypeID as Id,commercialTypeName as Name  from pktvmedia.bdcommercialtype ;").ToList();
                // var commercialTypeId= commercialTypeID.Value;
                //var commercialTypeId = commercialTypeID.HasValue ? commercialTypeID.Value : 0; // or whatever default you want

                var sql = new StringBuilder(@"
                                            SELECT 
                                                c.captionID AS Id,
                                                c.captionName AS Name,
                                                ct.commercialTypeName as CommercialTypeName,
                                                b.brandName as BrandName,
                                                c.commercialTypeID AS commercialTypeId,
                                                c.insertDate as CreatedOn,
                                                c.editDate as ModifiedOn,
                                                b.brandID AS brandId,
                                                c.isActive AS isActive
                                            FROM
                                                pktvmedia.bdcaption as c
                                            LEFT JOIN pktvmedia.bdbrand as b ON b.brandID = c.brandID
                                            LEFT JOIN pktvmedia.bdcommercialtype as ct ON ct.commercialTypeID = c.commercialTypeID
                                            where 1=1
                                            "
);
                var parameters = new DynamicParameters();

                if (brandID.HasValue)
                {
                    sql.Append("AND c.brandID = @BrandId ");
                    parameters.Add("@BrandId", brandID.Value);
                }

                if (commercialTypeID.HasValue)
                {
                    sql.Append("AND c.commercialTypeID = @CommercialTypeId ");
                    parameters.Add("@CommercialTypeId", commercialTypeID.Value);
                }

               





                captionViewModel.Captions = connection
                    .Query<Caption>(sql.ToString(), parameters)
                    .ToList();

                captionViewModel.Variant = connection.Query<Varient>("select varientID as Id,varientName as Name from pktvmedia.bdvarient limit 1;").ToList();

                return captionViewModel;
            }
        }
      
        public (int totalRecords, List<Caption> data) GetPagedCaption(
         
          int pageSize,
          string search,
         int  skip,
          string brandId,
          string commercialId,
          string statusFilter)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();

                var sqlBuilder = new StringBuilder(@"
            FROM pktvmedia.bdcaption AS c
            LEFT JOIN pktvmedia.bdbrand AS b ON b.brandID = c.brandID
            LEFT JOIN pktvmedia.bdcommercialtype AS ct ON ct.commercialTypeID = c.commercialTypeID
            WHERE 1=1
        ");

                var parameters = new DynamicParameters();

                // Filters
                if (!string.IsNullOrWhiteSpace(brandId))
                {
                    sqlBuilder.Append(" AND c.brandID = @BrandId ");
                    parameters.Add("@BrandId", brandId);
                }

                if (!string.IsNullOrWhiteSpace(commercialId))
                {
                    sqlBuilder.Append(" AND c.commercialTypeID = @CommercialTypeId ");
                    parameters.Add("@CommercialTypeId", commercialId);
                }

                if (!string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "all")
                {
                    var statusBool = statusFilter == "active" || statusFilter == "1";
                    sqlBuilder.Append(" AND c.isActive = @Status ");
                    parameters.Add("@Status", statusBool);
                }


                if (!string.IsNullOrWhiteSpace(search))
                {
                    sqlBuilder.Append(" AND (c.captionName LIKE @Search OR b.brandName LIKE @Search) ");
                    parameters.Add("@Search", $"%{search}%");
                }
                //if (lastSeenInsertDate.HasValue)
                //{
                //    sqlBuilder.Append(" AND c.insertDate < @LastSeenInsertDate ");
                //    parameters.Add("@LastSeenInsertDate", lastSeenInsertDate.Value);
                //}

                // Count total records after filtering
                var countSql = $"SELECT COUNT(*) {sqlBuilder}";
                int totalRecords = connection.ExecuteScalar<int>(countSql, parameters);

                // Fetch paged data
                var dataSql = $@"
                                SELECT 
                                    c.captionID AS Id,
                                    c.captionName AS Name,
                                    ct.commercialTypeName AS CommercialTypeName,
                                    b.brandName AS BrandName,
                                    c.commercialTypeID AS commercialTypeId,
                                    c.insertDate as CreatedOn,
                                    c.editDate as ModifiedOn,
                                    b.brandID AS brandId,
                                    c.isActive AS isActive
                                {sqlBuilder}
                                ORDER BY c.insertDate DESC
          
                                LIMIT @PageSize;
                            ";

                parameters.Add("@PageSize", pageSize);
                parameters.Add("@Skip", skip);

                var result = connection.Query<Caption>(dataSql, parameters).ToList();

                return (totalRecords, result);
            }
        }

        public void AddCaption(AddCaptionViewModel addCaptionViewModel)
        {

            int? userId = GlobalUser.UserId;
            if (userId == null) throw new Exception("User ID not set");
            string query = "INSERT INTO pktvmedia.bdcaption (captionName,brandID,commercialTypeID,isActive,insertID) VALUES (@Name,@brandId,@commercialTypeId, @isActive,@UserId)";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);
           
            cmd.Parameters.AddWithValue("@Name", addCaptionViewModel.captionName);
            cmd.Parameters.AddWithValue("@brandId", addCaptionViewModel.brandId);
            cmd.Parameters.AddWithValue("@commercialTypeId", addCaptionViewModel.commercialTypeId);
            cmd.Parameters.AddWithValue("@isActive", addCaptionViewModel.isActive);
            cmd.Parameters.AddWithValue("@UserId", userId);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public void UpdateCaption(AddCaptionViewModel addCaptionViewModel)
        {


            string query = "UPDATE pktvmedia.bdcaption SET captionName=@Name, brandID=@brandId, commercialTypeID=@commercialTypeId, isActive=@isActive WHERE captionID = @Id";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", addCaptionViewModel.Id);
            cmd.Parameters.AddWithValue("@Name", addCaptionViewModel.captionName);
            cmd.Parameters.AddWithValue("@brandId", addCaptionViewModel.brandId);
            cmd.Parameters.AddWithValue("@commercialTypeId", addCaptionViewModel.commercialTypeId);
            cmd.Parameters.AddWithValue("@isActive", addCaptionViewModel.isActive);


            conn.Open();
            cmd.ExecuteNonQuery();

           string queryReporting= "UPDATE pktvReporting.rptTransCommercial SET captionName=@Name  WHERE captionID = @Id";
           using var cmd1 = new MySqlCommand(queryReporting, conn);
           cmd1.Parameters.AddWithValue("@Name", addCaptionViewModel.captionName);
           cmd1.Parameters.AddWithValue("@Id", addCaptionViewModel.Id);
           cmd1.ExecuteNonQuery();

        }
        public List<Category> GetCategory()
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                var categories = new List<Category>();
               categories = connection.Query<Category>("select categoryID as Id, categoryName as Name,isActive,insertDate as CreatedOn,editDate as ModifiedOn from pktvmedia.bdcategory;").ToList();

                return categories;
            }
        }
        public List<CommercialType> GetCommercialType()
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                var commercialType = new List<CommercialType>();
                commercialType = connection.Query<CommercialType>("select commercialTypeID as Id, commercialTypeName as Name,isActive,insertDate as CreatedOn,editDate as ModifiedOn ,isLA from pktvmedia.bdcommercialtype;").ToList();

                return commercialType;
            }
        }

        public CommercialType GetCommercialTypeById(int id)
        {
            using var connection = new MySqlConnection(_connectionString);

            var query = @"
                            SELECT 
                                commercialTypeID,
                                commercialTypeName,
                                isActive,
                                isLA
                            FROM pktvmedia.bdcommercialtype
                            WHERE commercialTypeID = @id;
                        ";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            connection.Open();
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new CommercialType
                {
                    Id = reader.GetInt32("commercialTypeID"),
                    Name = reader.GetString("commercialTypeName"),
                    isActive = reader.GetBoolean("isActive"),
                    isLA = reader.GetBoolean("isLA")
                };
            }

            return null;
        }
        public AddCompanyViewModel GetCompanyById(int companyId)
        {
            using var connection = new MySqlConnection(_connectionString);
            var query = @"
                        SELECT 
                            companyID,
                            companyName,
                            isActive,
                            DefaultAgencyID AS AgencyId
                        FROM pktvmedia.bdcompany
                        WHERE companyID = @companyId;
                    ";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@companyId", companyId);

            connection.Open();
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new AddCompanyViewModel
                {
                    Id = reader.GetInt32("companyID"),
                    Name = reader.GetString("companyName"),
                    isActive = reader.GetBoolean("isActive"),
                    agencyId = reader.GetInt32("AgencyId")
                };
            }

            return null;
        }
        public AddSubcategoryViewModel GetSubcategoryById(int subcategoryId)
        {
            using var connection = new MySqlConnection(_connectionString);
            var query = @"
                        SELECT 
                            subcategoryID,
                            subcategoryName,
                            isActive,
                            categoryID
                        FROM pktvmedia.bdsubcategory
                        WHERE subcategoryID = @subcategoryId;
                    ";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@subcategoryId", subcategoryId);

            connection.Open();
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new AddSubcategoryViewModel
                {
                    Id = reader.GetInt32("subcategoryID"),
                    Name = reader.GetString("subcategoryName"),
                    isActive = reader.GetBoolean("isActive"),
                    categoryId = reader.GetInt32("categoryID")
                };
            }

            return null;
        }

        public void AddCommercialType(CommercialType commercialType)
        {
            int? userId = GlobalUser.UserId;
            if (userId == null) throw new Exception("User ID not set");

            string query = "INSERT INTO pktvmedia.bdcommercialtype (commercialTypeName,isActive,insertID,isLA) VALUES (@Name, @isActive,@UserId,@isLA)";


            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@Name", commercialType.Name);
            cmd.Parameters.AddWithValue("@isActive", commercialType.isActive);
            cmd.Parameters.AddWithValue("@isLA", commercialType.isLA);
            cmd.Parameters.AddWithValue("@UserId", userId);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public void UpdateCommercialType(CommercialType commercialType)
        {
            string query = "UPDATE pktvmedia.bdcommercialtype SET commercialTypeName = @Name, isActive = @isActive,isLA=@isLA WHERE commercialTypeID = @Id";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@Id", commercialType.Id);
            cmd.Parameters.AddWithValue("@Name", commercialType.Name);
            cmd.Parameters.AddWithValue("@isLA", commercialType.isLA);
            cmd.Parameters.AddWithValue("@isActive", commercialType.isActive);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public CompanyViewModel GetCompany(int? agencyID = null)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();

                var companyViewModel = new CompanyViewModel();

               
                companyViewModel.Agencies = connection.Query<Agency>("select agencyID as Id,agencyName as Name,isActive from pktvmedia.bdagency;").ToList();
                var agencyId=agencyID.HasValue ? agencyID.Value : companyViewModel.Agencies.FirstOrDefault()?.Id;
                companyViewModel.Companies = connection.Query<Company>($"select companyID AS Id,companyName as Name,isActive,defaultAgencyID as AgencyId,insertDate as CreatedOn, editDate as ModifiedOn from pktvmedia.bdcompany where defaultAgencyID={agencyId};").ToList();

                return companyViewModel;
            }
        }
        public void AddCompany(AddCompanyViewModel addCompanyViewModel)
        {
            int? userId = GlobalUser.UserId;
            if (userId == null) throw new Exception("User ID not set");

            string query = "INSERT INTO pktvmedia.bdcompany (companyName,defaultAgencyID,isActive,insertID) VALUES (@Name,@AgencyId, @isActive,@UserId)";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@Name", addCompanyViewModel.Name);
            cmd.Parameters.AddWithValue("@AgencyId", addCompanyViewModel.agencyId);
            cmd.Parameters.AddWithValue("@isActive", addCompanyViewModel.isActive);
            cmd.Parameters.AddWithValue("@UserId", userId);


            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public void UpdateCompany(AddCompanyViewModel addCompanyViewModel)
        {

            string query = "UPDATE pktvmedia.bdcompany SET companyName = @Name, isActive = @isActive,defaultAgencyID=@AgencyId WHERE companyID = @Id";

            using var conn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", addCompanyViewModel.Id);
            cmd.Parameters.AddWithValue("@Name", addCompanyViewModel.Name);
            cmd.Parameters.AddWithValue("@AgencyId", addCompanyViewModel.agencyId);
            cmd.Parameters.AddWithValue("@isActive", addCompanyViewModel.isActive);


            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public SubcategoryViewModel GetSubcategory(int? categoryID = null)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();

                var subcategoryViewModel = new SubcategoryViewModel();

                if(categoryID.HasValue)
                {
                    subcategoryViewModel.Subcategories = connection.Query<Subcategory>($"select s.subcategoryID as Id, s.subcategoryName as Name,s.insertDate as CreatedOn,s.editDate as ModifiedOn,s.isActive,c.categoryName as CategoryName,s.categoryID from pktvmedia.bdsubcategory as s left join pktvmedia.bdcategory as c on s.categoryID=c.categoryID where s.categoryID={categoryID};").ToList();

                }
                else
                {
                    subcategoryViewModel.Subcategories = connection.Query<Subcategory>("select s.subcategoryID as Id, s.subcategoryName as Name,s.insertDate as CreatedOn,s.editDate as ModifiedOn,s.isActive,c.categoryName as CategoryName from pktvmedia.bdsubcategory as s left join pktvmedia.bdcategory as c on s.categoryID=c.categoryID where s.categoryID=0;").ToList();

                }

                subcategoryViewModel.Categories = connection.Query<Category>("select categoryID as Id, categoryName as Name from pktvmedia.bdcategory ;").ToList();

                return subcategoryViewModel;
            }
        }
        public VarientViewModel GetVarient()
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();

                var varientViewModel = new VarientViewModel();

                varientViewModel.Brands = connection.Query<Brand>("select brandID as Id, brandName as Name from pktvmedia.bdbrand where year(insertDate) = year(CURDATE());;").ToList();

                varientViewModel.Varients = connection.Query<Varient>("select varientID as Id,varientName as Name,isActive from pktvmedia.bdvarient limit 1;").ToList();

                
                return varientViewModel;
            }
        }
    }
}
