using Admin.Models;
using Dapper;
using MySql.Data.MySqlClient;

namespace Admin.Services
{
    public class ReportService
    {
        private readonly string _connectionString;

        private readonly string _cableconnectionString;

        public ReportService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MainConnection");
            _cableconnectionString= configuration.GetConnectionString("CableConnection");
        }
        public List<BrandReportViewModel> GetBrandReport(DateOnly from, DateOnly to)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();

                var sql = @"
                            SELECT 
                                b.brandName AS BrandName,
                                DATE_FORMAT(b.insertDate, '%d-%b-%Y   %k:%i') AS CreatedDate,
                                s.subcategoryName as Subcategory,
                                cat.categoryName as Category,
                                i.userName AS CreatedBy,
                                c.companyName as CompanyName,
                                a.agencyName as AgencyName
                            FROM
                                pktvmedia.bdbrand b
                                LEFT JOIN pktvmedia.bdsubcategory s ON b.subcategoryID = s.subcategoryID
                                LEFT JOIN pktvmedia.bdcategory cat ON s.categoryID = cat.categoryID
                                LEFT JOIN pktvmedia.mguser i ON b.insertID = i.userID
                                LEFT JOIN pktvmedia.bdcompany c ON b.companyID = c.companyID
                                LEFT JOIN pktvmedia.bdagency a ON b.agencyID = a.agencyID
                            WHERE
                                DATE(b.insertDate) BETWEEN @From AND @To;";

                var brands = connection
                    .Query<BrandReportViewModel>(sql, new { From = from.ToDateTime(TimeOnly.MinValue), To = to.ToDateTime(TimeOnly.MaxValue) })
                    .ToList();

                return brands;
            }
        }

        public List<ProgramWithBMViewModel> GetProgramWithBMReport(DateOnly from, DateOnly to)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();

                var sql = @"SELECT 
                                p.programName AS ProgramName,
                                c.channelName AS ChannelName,
                                pt.programTypeName AS ProgramTypeName,
                                u.userName AS CreatedBy,
                                p.insertDate AS CreatedDate,
                                BMBY,
                                BMDate,
                                p.weekDay AS Delays

                             FROM pktvmedia.trprogram as p
                             left join pktvmedia.rechannel as c on p.channelID=c.channelID
                             left join pktvmedia.trprogramtype as pt on pt.programTypeID=p.programTypeID
                             left join pktvmedia.mguser as u on p.insertID=u.userID
                             where Date(p.insertDate) BETWEEN @From AND @To;";
                var brands = connection
                    .Query<ProgramWithBMViewModel>(sql, new { From = from.ToDateTime(TimeOnly.MinValue), To = to.ToDateTime(TimeOnly.MaxValue) })
                    .ToList();

                return brands;
            }
        }
        public List<KantaarLogsUploadStatus> GetKantaarLogsUploads(string DateWorking)
        {
            DateTime date = Convert.ToDateTime(DateWorking);
            int totalDays = DateTime.DaysInMonth(date.Year, date.Month);
            string firstDate = Convert.ToDateTime(DateWorking).ToString("yyyy-MM-01");
            string endDate = Convert.ToDateTime(DateWorking).ToString("yyyy-MM-" + totalDays.ToString().PadLeft(2, '0') + "");
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                var sql = @"
                            SELECT * 
                            FROM pktvmedia.kantaarLogsUploadStatus 
                            WHERE transmissionDate BETWEEN @From AND @To 
                            ORDER BY transmissionDate DESC;
                        ";

                var logs = connection
                    .Query<KantaarLogsUploadStatus>(sql, new { From = firstDate, To = endDate })
                    .ToList();

                return logs;
            }

        }

        public List<TVCAlert> GetTVCAlert(string DateWorking)
        {
            
           
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                var sql = @"
                                SELECT
                                bdbrand.brandName,
                                bdcategory.categoryName,
                                bdcategory.categoryID,
                                bdsubcategory.subcategoryName,
                                bdcaption.captionName,
                                bdcaption.captionID,
                                DATE_FORMAT( bddirectory.insertDate, '%Y-%m-%d %H:%i:%s') as insertDate,
                               
                                bddirectory.startTime,
                                bddirectory.filePath,
                                bddirectory.fileName,
                               DATE_FORMAT(bddirectory.firstRunDate, '%Y-%m-%d %H:%i:%s') AS transmissionDate,
                                bdcaption.Duration AS Duration,
                                SEC_TO_TIME(bddirectory.duration) AS VideoDuration,
                                rechannel.channelName,
                                bdcommercialtype.commercialTypeName,
                                (SELECT username FROM pktvmedia.mguser WHERE userID = pktvmedia.bddirectory.insertID) AS operatorName
                            FROM 
                                pktvmedia.bddirectory
                            JOIN 
                                pktvmedia.bdcaption ON pktvmedia.bdcaption.captionID = pktvmedia.bddirectory.captionID
                            JOIN 
                                pktvmedia.bdcommercialtype ON bdcaption.commercialTypeID = pktvmedia.bdcommercialtype.commercialTypeID
                            JOIN 
                                pktvmedia.rechannel ON pktvmedia.rechannel.channelID = pktvmedia.bddirectory.channelID
                            JOIN 
                                pktvmedia.bdbrand ON pktvmedia.bdbrand.brandID = pktvmedia.bdcaption.brandID
                            JOIN 
                                pktvmedia.bdsubcategory ON pktvmedia.bdbrand.subcategoryID = pktvmedia.bdsubcategory.subcategoryID
                            JOIN 
                                pktvmedia.bdcategory ON pktvmedia.bdsubcategory.categoryID = pktvmedia.bdcategory.categoryID
                            WHERE 
                                pktvmedia.bddirectory.insertDate BETWEEN CONCAT(@workingDate, ' 00:00:00') AND CONCAT(@workingDate, ' 23:59:59')
                                AND pktvmedia.bddirectory.isExtracted = 1
                                AND (
                                    pktvmedia.bddirectory.fileName LIKE '%.flv' 
                                    OR pktvmedia.bddirectory.fileName LIKE '%.mp4'
                                )
                            ORDER BY 
                                pktvmedia.bddirectory.insertDate DESC;

                        ";

                var alerts = connection
                    .Query<TVCAlert>(sql, new { workingDate = DateWorking })
                    .ToList();

                return alerts;
            }

        }

        public List<UnknownCompanyAgency> GetUnknownCompanyAgency(string DateWorking)
        {
            DateTime date = Convert.ToDateTime(DateWorking);

            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();

                var baseSql = @"
                               SELECT 
                                bdbrand.brandID,
                                bdbrand.brandName,
                                bdcompany.companyID,
                                bdcompany.companyName,
                                bdagency.agencyID,
                                bdagency.agencyName
                            FROM pktvmedia.bdbrand
                            INNER JOIN pktvmedia.bdagency 
                                ON bdbrand.agencyID = bdagency.agencyID
                            INNER JOIN pktvmedia.bdcompany 
                                ON bdbrand.companyID = bdcompany.companyID
                            WHERE 
                                bdbrand.isActive = 1
                                AND bdbrand.insertDate > @workingDate
                                AND (
                                    bdbrand.agencyID = 69 OR
                                    bdbrand.companyID = 4916
                                )
                            ORDER BY bdbrand.brandName;

                                                        ";

                var fullList = connection.Query<UnknownCompanyAgency>(baseSql, new { workingDate = DateWorking }).ToList();

              
                return fullList;
            }
        }

        public List<NonBenchmarkCommercials> GetNonbenchmarkCommercials(string DateWorking)
        {
            DateTime date = Convert.ToDateTime(DateWorking);

            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();

                var baseSql = @"
                                SELECT 
                                bdcaption.captionID, 
                                bdcaption.captionName, 
                                trcommercial.channelID, 
                                rechannel.channelName, 
                                COUNT(bdcaption.captionID) AS AdCount, 
                                bdcommercialtype.commercialTypeName, 
                                trcommercial.duration, 
                                bdcaption.isBenchMarked
                            FROM 
                                pktvmedia.trcommercial
                            INNER JOIN pktvmedia.bdcaption 
                                ON pktvmedia.trcommercial.captionID = pktvmedia.bdcaption.captionID
                            INNER JOIN pktvmedia.rechannel 
                                ON pktvmedia.trcommercial.channelID = pktvmedia.rechannel.channelID
                            INNER JOIN pktvmedia.bdcommercialtype 
                                ON pktvmedia.bdcaption.commercialTypeID = pktvmedia.bdcommercialtype.commercialTypeID
                            WHERE 
                                pktvmedia.trcommercial.transDate = @workingDate
                                AND pktvmedia.bdcaption.isBenchMarked = 0
                            GROUP BY 
                                pktvmedia.trcommercial.captionID, 
                                pktvmedia.trcommercial.channelID, 
                                pktvmedia.trcommercial.duration
                            ORDER BY 
                                pktvmedia.bdcommercialtype.commercialTypeID ASC, 
                                pktvmedia.bdcaption.captionID ASC, 
                                pktvmedia.trcommercial.channelID ASC; ";

                var fullList = connection.Query<NonBenchmarkCommercials>(baseSql, new { workingDate = DateWorking }).ToList();


                return fullList;
            }
        }

        public List<NonBenchmarkPrograms> GetNonbenchmarkPrograms(string DateWorking)
        {
            DateTime date = Convert.ToDateTime(DateWorking);

            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();

                var baseSql = @"
                              SELECT 
                            trprogram.programID,
                            trprogram.programName,
                            rechannel.channelID,
                            rechannel.channelName,
                            COUNT(trprogram.programID) AS ProgCount,
                            trprogramtype.programTypeName,
                            trschedule.duration,
                            trprogram.isBM
                        FROM 
                            pktvmedia.trschedule
                        INNER JOIN pktvmedia.trprogram ON trschedule.programID = trprogram.programID
                        INNER JOIN pktvmedia.rechannel ON trschedule.channelID = rechannel.channelID
                        INNER JOIN pktvmedia.trprogramtype ON trprogram.programTypeID = trprogramtype.programTypeID
                        WHERE 
                            pktvmedia.trschedule.transmissionDate = @workingDate  
                            AND trprogram.isBM = 0
                        GROUP BY 
                           pktvmedia.trprogram.programID,
                            pktvmedia.rechannel.channelID,
                            pktvmedia.trschedule.duration
                        ORDER BY 
                            pktvmedia.trprogramtype.programTypeID ASC,
                            pktvmedia.trprogram.programID ASC,
                            pktvmedia.rechannel.channelID ASC;  ";

                var fullList = connection.Query<NonBenchmarkPrograms>(baseSql, new { workingDate = DateWorking }).ToList();


                return fullList;
            }
        }

    
        public List<CompaignRelaunch> getCompaignRelauch(string DateWorking)
        {
            DateTime date = Convert.ToDateTime(DateWorking);

            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                    var baseSql = @"
                                    SELECT 
                                        B.brandID, 
                                        B.brandName, 
                                        B.captionID, 
                                        B.captionName, 
                                        B.commercialTypeName, 
                                        B.channelName, 
                                        B.startTime, 
                                        A.brandID AS MonthBrandIDs, 
                                        A.captionID AS MonthCaptioIDs
                                    FROM (
                                        SELECT 
                                            COUNT(pktvReporting.rptTransCommercial.commercialID) AS commercialCount,
                                            pktvReporting.rptTransCommercial.brandID, 
                                            pktvReporting.rptTransCommercial.captionID
                                        FROM pktvReporting.rptTransCommercial
                                        WHERE pktvReporting.rptTransCommercial.TransDate >= DATE_SUB(@workingDate, INTERVAL 1 MONTH)
                                          AND pktvReporting.rptTransCommercial.TransDate < @workingDate
                                        GROUP BY pktvReporting.rptTransCommercial.brandID, pktvReporting.rptTransCommercial.captionID
                                    ) A
                                    RIGHT OUTER JOIN (
                                        SELECT 
                                            COUNT(pktvReporting.rptTransCommercial.commercialID) AS commercialCount,
                                            pktvReporting.rptTransCommercial.brandID, 
                                            pktvmedia.bdbrand.brandName, 
                                            pktvReporting.rptTransCommercial.captionID, 
                                            OldCaption.captionName, 
                                            pktvmedia.bdcommercialtype.commercialTypeName, 
                                            pktvReporting.rptTransCommercial.channelName, 
                                            pktvReporting.rptTransCommercial.startTime
                                        FROM pktvReporting.rptTransCommercial
                                        INNER JOIN (
                                            SELECT 
                                                pktvmedia.bdcaption.captionID, 
                                                pktvmedia.bdcaption.brandID, 
                                                pktvmedia.bdcaption.captionName, 
                                                pktvmedia.bdcaption.commercialTypeID, 
                                                pktvmedia.bdcaption.insertDate
                                            FROM pktvmedia.bdcaption
                                            WHERE pktvmedia.bdcaption.isActive = 1
                                              AND pktvmedia.bdcaption.insertDate < DATE_SUB(@workingDate, INTERVAL 1 MONTH)
                                        ) OldCaption ON pktvReporting.rptTransCommercial.captionID = OldCaption.captionID
                                        LEFT OUTER JOIN pktvmedia.bdbrand ON OldCaption.brandID = pktvmedia.bdbrand.brandID
                                        LEFT OUTER JOIN pktvmedia.bdcommercialtype ON OldCaption.commercialTypeID = pktvmedia.bdcommercialtype.commercialTypeID
                                        WHERE pktvReporting.rptTransCommercial.TransDate = @workingDate
                                        GROUP BY 
                                            pktvReporting.rptTransCommercial.brandID, 
                                            pktvReporting.rptTransCommercial.captionID
                                        ORDER BY 
                                            pktvReporting.rptTransCommercial.TransDate, 
                                            pktvReporting.rptTransCommercial.channelID, 
                                            pktvReporting.rptTransCommercial.startTime
                                    ) B ON A.brandID = B.brandID AND A.captionID = B.captionID
                                    WHERE A.brandID IS NULL
                                    ORDER BY B.channelName, B.startTime;";

                var baseSql2 = @"
                                    SELECT 
                                        B.brandID, 
                                        B.brandName, 
                                        B.captionID, 
                                        B.captionName, 
                                        B.commercialTypeName, 
                                        B.channelName, 
                                        B.startTime, 
                                        A.brandID AS MonthBrandIDs, 
                                        A.captionID AS MonthCaptionIDs
                                    FROM (
                                        SELECT 
                                            COUNT(pktvReporting.rptTransCommercial.commercialID) AS commercialCount,
                                            pktvReporting.rptTransCommercial.brandID, 
                                            pktvReporting.rptTransCommercial.captionID
                                        FROM pktvReporting.rptTransCommercial
                                        WHERE pktvReporting.rptTransCommercial.TransDate >= DATE_SUB(@workingDate, INTERVAL 1 MONTH)
                                          AND pktvReporting.rptTransCommercial.TransDate < @workingDate
                                        GROUP BY pktvReporting.rptTransCommercial.brandID, pktvReporting.rptTransCommercial.captionID
                                    ) A
                                    RIGHT OUTER JOIN (
                                        SELECT 
                                            COUNT(pktvReporting.rptTransCommercial.commercialID) AS commercialCount,
                                            pktvReporting.rptTransCommercial.brandID, 
                                            pktvmedia.bdbrand.brandName, 
                                            pktvReporting.rptTransCommercial.captionID, 
                                            OldCaption.captionName, 
                                            pktvmedia.bdcommercialtype.commercialTypeName, 
                                            pktvReporting.rptTransCommercial.channelName, 
                                            pktvReporting.rptTransCommercial.startTime
                                        FROM pktvReporting.rptTransCommercial
                                        INNER JOIN (
                                            SELECT 
                                                pktvmedia.bdcaption.captionID, 
                                                pktvmedia.bdcaption.brandID, 
                                                pktvmedia.bdcaption.captionName, 
                                                pktvmedia.bdcaption.commercialTypeID, 
                                                pktvmedia.bdcaption.insertDate
                                            FROM pktvmedia.bdcaption
                                            WHERE pktvmedia.bdcaption.isActive = 1
                                              AND pktvmedia.bdcaption.insertDate < DATE_SUB(@workingDate, INTERVAL 1 MONTH)
                                        ) OldCaption ON pktvReporting.rptTransCommercial.captionID = OldCaption.captionID
                                        LEFT OUTER JOIN pktvmedia.bdbrand ON OldCaption.brandID = pktvmedia.bdbrand.brandID
                                        LEFT OUTER JOIN pktvmedia.bdcommercialtype ON OldCaption.commercialTypeID = pktvmedia.bdcommercialtype.commercialTypeID
                                        WHERE pktvReporting.rptTransCommercial.TransDate = @workingDate
                                        GROUP BY 
                                            pktvReporting.rptTransCommercial.brandID, 
                                            pktvReporting.rptTransCommercial.captionID
                                        ORDER BY 
                                            pktvReporting.rptTransCommercial.TransDate, 
                                            pktvReporting.rptTransCommercial.channelID, 
                                            pktvReporting.rptTransCommercial.startTime
                                    ) B ON A.brandID = B.brandID AND A.captionID = B.captionID
                                    WHERE A.brandID IS NULL
                                    ORDER BY B.channelName, B.startTime;

                              ";

                var fullList = connection.Query<CompaignRelaunch>(baseSql, new { workingDate = DateWorking }).ToList();


                return fullList;
            }
        }

        public List<SMSSummary> getSMSSummary()
        {
            List<SmsJob> tvcJobs = new List<SmsJob>();
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new MySqlCommand(@"
            SELECT insertDate, jobsID, 'TVC' AS source 
            FROM phonebook.sms_jobs 
            WHERE insertDate > DATE_SUB(NOW(), INTERVAL 5 MONTH)", conn);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tvcJobs.Add(new SmsJob
                        {
                            InsertDate = reader.GetDateTime("insertDate"),
                            JobsID = reader.GetInt32("jobsID"),
                            Source = "TVC"
                        });
                    }
                }
            }

            List<SmsJob> cableJobs = new List<SmsJob>();
            using (var conn = new MySqlConnection(_cableconnectionString))
            {
                conn.Open();
                var cmd = new MySqlCommand(@"
            SELECT insertDate, jobsID, 'Cable' AS source 
            FROM sms_jobs 
            WHERE insertDate > DATE_SUB(NOW(), INTERVAL 5 MONTH)", conn);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cableJobs.Add(new SmsJob
                        {
                            InsertDate = reader.GetDateTime("insertDate"),
                            JobsID = reader.GetInt32("jobsID"),
                            Source = "Cable"
                        });
                    }
                }
            }

            var allJobs = tvcJobs.Concat(cableJobs);

            List<SMSSummary> grouped = allJobs
                .GroupBy(x => new { x.InsertDate.Year, x.InsertDate.Month })
                .Select(g => new SMSSummary
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    TVCSms = g.Count(x => x.Source == "TVC"),
                    CableSms = g.Count(x => x.Source == "Cable"),
                    TotalSms = g.Count()
                })
                .OrderBy(g => g.Year)
                .ThenBy(g => g.Month)
                .ToList();

            return grouped;
        }

    }

}
