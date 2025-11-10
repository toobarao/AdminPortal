using System.Collections.Generic;
using System.ComponentModel;
using Admin.Services;
using Microsoft.AspNetCore.Mvc;
using MySqlX.XDevAPI.Relational;
using OfficeOpenXml;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace Admin.Controllers
{
    public class ReportController : Controller
    {
        private readonly ReportService _reportService;
        private readonly string _connectionString;
        public ReportController(IConfiguration configuration)
        {
            _reportService = new ReportService(configuration);
            _connectionString = configuration.GetConnectionString("MainConnection");

            // ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult BrandReport()
        {
            return View();
        }

        [HttpPost]
        public JsonResult GetBrandReport(string fromDate, string toDate)
        {
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Convert.ToInt32(Request.Form["start"].FirstOrDefault() ?? "0");
            var length = Convert.ToInt32(Request.Form["length"].FirstOrDefault() ?? "10");
            var searchValue = Request.Form["search[value]"].FirstOrDefault()?.ToLower();

            var from = string.IsNullOrEmpty(fromDate)
                ? DateOnly.FromDateTime(DateTime.Now)
                : DateOnly.Parse(fromDate);

            var to = string.IsNullOrEmpty(toDate)
                ? DateOnly.FromDateTime(DateTime.Now)
                : DateOnly.Parse(toDate);

            var data = _reportService.GetBrandReport(from, to);

            // Optional filtering (search)
            if (!string.IsNullOrEmpty(searchValue))
            {
                data = data.Where(d =>
                    d.BrandName.ToLower().Contains(searchValue) ||
                    d.CompanyName.ToLower().Contains(searchValue) ||
                    d.AgencyName.ToLower().Contains(searchValue) ||
                    d.CreatedBy.ToLower().Contains(searchValue) ||
                    d.Subcategory.ToLower().Contains(searchValue)
                ).ToList();
            }

            var totalRecords = data.Count;

            var pagedData = data
                .Skip(start)
                .Take(length)
                .ToList();

            var columns = new[]
                                {
                            new { data = "brandName", title = "Brand" },
                            new { data = "companyName", title = "Company" },
                            new { data = "agencyName", title = "Agency" },
                            new { data = "createdBy", title = "Created By" },
                            new { data = "createdDate", title = "Created Date" },
                            new { data = "subcategory", title = "Subcategory" },
                              new { data = "category", title = "Category" }
                        };

            return Json(new
            {
                draw = draw,
                recordsTotal = totalRecords,
                recordsFiltered = totalRecords, // If you're not applying additional filters
                columns = columns,
                data = pagedData
            });
        }
       

        [HttpPost]
        public JsonResult GetProgramWithBM(string fromDate, string toDate)
        {
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Convert.ToInt32(Request.Form["start"].FirstOrDefault());
            var length = Convert.ToInt32(Request.Form["length"].FirstOrDefault());
            var searchValue = Request.Form["search[value]"].FirstOrDefault()?.ToLower();

            var from = string.IsNullOrEmpty(fromDate) ? DateOnly.FromDateTime(DateTime.Now) : DateOnly.Parse(fromDate);
            var to = string.IsNullOrEmpty(toDate) ? DateOnly.FromDateTime(DateTime.Now) : DateOnly.Parse(toDate);

            var data = _reportService.GetProgramWithBMReport(from, to);

            // Optional: filter by search term
            if (!string.IsNullOrEmpty(searchValue))
            {
                data = data.Where(d =>
                    d.ProgramName.ToLower().Contains(searchValue) ||
                    d.ProgramTypeName.ToLower().Contains(searchValue) ||
                    d.ChannelName.ToLower().Contains(searchValue) ||
                    d.CreatedBy.ToLower().Contains(searchValue)
                ).ToList();
            }

            var totalRecords = data.Count;
            var pagedData = data.Skip(start).Take(length).ToList();

            // Define dynamic column metadata
            var columns = new List<object>
                            {
                                new { data = "channelName", title = "Channel" },
                                new { data = "programName", title = "Program" },
                                new { data = "programTypeName", title = "program Type" },
                                new { data = "createdDate", title = "Created Date" },
                                new { data = "createdBy", title = "Created By" },
                                new { data = "bmby", title = "BM By" },
                                new { data = "bmDate", title = "BM Date" },
                                new { data = "delays", title = "Delays" }
                            };

            return Json(new
            {
                draw = draw,
                recordsTotal = totalRecords,
                recordsFiltered = totalRecords,
                columns = columns,
                data = pagedData
            });
        }


        [HttpPost]
        public JsonResult GetKantaarLogUploads(string fromDate, string toDate, string transmissionMonth)
        {
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Convert.ToInt32(Request.Form["start"].FirstOrDefault() ?? "0");
            var length = Convert.ToInt32(Request.Form["length"].FirstOrDefault() ?? "10");
            var searchValue = Request.Form["search[value]"].FirstOrDefault()?.ToLower();

            //DateTime from = string.IsNullOrEmpty(fromDate) ? DateTime.Now.AddDays(-30) : Convert.ToDateTime(fromDate);
            //DateTime to = string.IsNullOrEmpty(toDate) ? DateTime.Now : Convert.ToDateTime(toDate);

            var data = _reportService.GetKantaarLogsUploads(transmissionMonth);

            // Filter data between from and to dates
            //var data = allData
            //    .Where(x => x.TransmissionDate.Date >= from.Date && x.TransmissionDate.Date <= to.Date)
            //    .ToList();

            // Optional filtering (search)
            if (!string.IsNullOrEmpty(searchValue))
            {
                data = data.Where(d =>
                    (d.Extract?.ToLower().Contains(searchValue) ?? false) ||
                    (d.Upload?.ToLower().Contains(searchValue) ?? false) ||
                    (d.DownloadRating?.ToLower().Contains(searchValue) ?? false) ||
                    (d.Email?.ToLower().Contains(searchValue) ?? false) ||
                    (d.Status?.ToLower().Contains(searchValue) ?? false)
                ).ToList();
            }

            var totalRecords = data?.Count;

            var pagedData = data
                .Skip(start)
                .Take(length)
                .ToList();
            var columns = new[]
                {
                    new { data = "transmissionDateFormatted", title = "Transmission Date" },
                    new { data = "insertDateFormatted", title = "Insert Date" },
                    
                    new { data = "extract", title = "Extract" },
                    new { data = "upload", title = "Upload" },
                    new { data = "downloadRating", title = "Download Rating" },
                    new { data = "email", title = "Email" },
                    new { data = "difference", title = "Difference" },
                    new { data = "status", title = "Status" }
                };


            return Json(new
            {
                draw = draw,
                recordsTotal = totalRecords,
                recordsFiltered = totalRecords,
                columns = columns,
                data = pagedData
            });
        }


        [HttpPost]
        public JsonResult GetTVCAlert(string workingDate)
        {
            string fromDate="", toDate="";
            // Pagination parameters
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Convert.ToInt32(Request.Form["start"].FirstOrDefault() ?? "0");
            var length = Convert.ToInt32(Request.Form["length"].FirstOrDefault() ?? "10");
            var searchValue = Request.Form["search[value]"].FirstOrDefault()?.ToLower();

            // Date parsing
            DateTime from = string.IsNullOrEmpty(fromDate) ? DateTime.Now.AddDays(-30) : Convert.ToDateTime(fromDate);
            DateTime to = string.IsNullOrEmpty(toDate) ? DateTime.Now : Convert.ToDateTime(toDate);

            // Get all alerts (filtered by date inside service or here)
            var data = _reportService.GetTVCAlert(workingDate); // assuming it fetches a single day

            // Further filter by date range
            //var data = allData
            //    .Where(x => x.TransmissionDate.Date >= from.Date && x.TransmissionDate.Date <= to.Date)
            //    .ToList();

            // Apply search filter if needed
            if (!string.IsNullOrEmpty(searchValue))
            {
                data = data.Where(d =>
                    (d.BrandName?.ToLower().Contains(searchValue) ?? false) ||
                    (d.CategoryName?.ToLower().Contains(searchValue) ?? false) ||
                    (d.SubcategoryName?.ToLower().Contains(searchValue) ?? false) ||
                    (d.CaptionName?.ToLower().Contains(searchValue) ?? false) ||
                    (d.ChannelName?.ToLower().Contains(searchValue) ?? false) ||
                    (d.CommercialTypeName?.ToLower().Contains(searchValue) ?? false) ||
                    (d.OperatorName?.ToLower().Contains(searchValue) ?? false) ||
                    (d.FileName?.ToLower().Contains(searchValue) ?? false)
                ).ToList();
            }

            var totalRecords = data.Count;

            // Apply pagination
            var pagedData = data.Skip(start).Take(length).ToList();

            // Optional: send column config to client (optional if defined in JS)
            var columns = new[]
                            {
                        new { data = "transmissionDate", title = "T.Date" },
                        new { data = "insertDate", title = "Sent On" },
                        new { data = "brandName", title = "Brand" },
                        new { data = "categoryName", title = "Category" },
                        new { data = "subcategoryName", title = "Subcategory" },
                        new { data = "captionName", title = "Caption" },
                        new { data = "channelName", title = "Channel" },
                        new { data = "commercialTypeName", title = "Comm.Type" },
                        new { data = "operatorName", title = "Operator" },
                         new { data = "duration", title = "Duration" }

                    };

            return Json(new
            {
                draw = draw,
                recordsTotal = totalRecords,
                recordsFiltered = totalRecords,
                columns = columns,
                data = pagedData
            });
        }
        [HttpPost]
        public JsonResult GetUnknownCompanyAgencyData(string fromDate, string toDate,string workingDate)
        {
            string dateWorking = fromDate;
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Convert.ToInt32(Request.Form["start"].FirstOrDefault() ?? "0");
            var length = Convert.ToInt32(Request.Form["length"].FirstOrDefault() ?? "10");
            var searchValue = Request.Form["search[value]"].FirstOrDefault()?.ToLower();

            // Call service method with pagination
       
            var data = _reportService.GetUnknownCompanyAgency(workingDate);
            var totalRecords = data.Count;

            // Apply pagination
            var pagedData = data.Skip(start).Take(length).ToList();

            var columns = new[]
            {
                new { data = "brandID", title = "Brand ID" },
                new { data = "brandName", title = "Brand Name" },
                new { data = "companyID", title = "Company ID" },
                 new { data = "companyName", title = "Company Name" },
                new { data = "agencyID", title = "Agency ID" },
                new { data = "agencyName", title = "Agency Name" }
            };

            return Json(new
            {
                draw = draw,
                recordsTotal = totalRecords,
                recordsFiltered = totalRecords,
                columns = columns,
                data = pagedData
            });
        }

        [HttpPost]
        public JsonResult GetNonBenchmarkAdsProgram(string fromDate, string toDate,string transDate,string benchmarkType)
        {
            if (benchmarkType=="program")
            {
                string dateWorking = transDate;
                var draw = Request.Form["draw"].FirstOrDefault();
                var start = Convert.ToInt32(Request.Form["start"].FirstOrDefault() ?? "0");
                var length = Convert.ToInt32(Request.Form["length"].FirstOrDefault() ?? "10");
                var searchValue = Request.Form["search[value]"].FirstOrDefault()?.ToLower();

                // Call service method with pagination

                var data = _reportService.GetNonbenchmarkPrograms(transDate);
                var totalRecords = data.Count;

                // Apply pagination
                var pagedData = data.Skip(start).Take(length).ToList();
                var columns = new[]
                {
                   
                    new { data = "programName", title = "Program Name" },
                   
                    new { data = "channelName", title = "Channel Name" },
                    new { data = "progCount", title = " Count" },
                    new { data = "programTypeName", title = "Program Type" },
                    new { data = "duration", title = "Duration" },
                   
                };


             


                return Json(new
                {
                    draw = draw,
                    recordsTotal = totalRecords,
                    recordsFiltered = totalRecords,
                    columns = columns,
                    data = pagedData
                });
            }
            else
            {
                string dateWorking = transDate;
                var draw = Request.Form["draw"].FirstOrDefault();
                var start = Convert.ToInt32(Request.Form["start"].FirstOrDefault() ?? "0");
                var length = Convert.ToInt32(Request.Form["length"].FirstOrDefault() ?? "10");
                var searchValue = Request.Form["search[value]"].FirstOrDefault()?.ToLower();

           

                var data = _reportService.GetNonbenchmarkCommercials(dateWorking);
                var totalRecords = data.Count;

                // Apply pagination
                var pagedData = data.Skip(start).Take(length).ToList();
                var columns = new[]
                {
                   
                    new { data = "captionName", title = "Caption Name" },
                   
                    new { data = "channelName", title = "Channel Name" },
                    new { data = "adCount", title = "Count" },
                    new { data = "commercialTypeName", title = "Ad Type" },
                    new { data = "duration", title = "Duration" },
                   
                };

                return Json(new
                {
                    draw = draw,
                    recordsTotal = totalRecords,
                    recordsFiltered = totalRecords,
                    columns = columns,
                    data = pagedData
                });
            }
           
        }

     
        public IActionResult SMSSummaryReport()
        {
            var model = _reportService.getSMSSummary();
            return View(model);
        }

        [HttpPost]
        public JsonResult GetCompaignRelaunch(string fromDate, string toDate, string workingDate)
        {
            string dateWorking = fromDate;
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Convert.ToInt32(Request.Form["start"].FirstOrDefault() ?? "0");
            var length = Convert.ToInt32(Request.Form["length"].FirstOrDefault() ?? "10");
            var searchValue = Request.Form["search[value]"].FirstOrDefault()?.ToLower();

            // Call service method with pagination

            var data = _reportService.getCompaignRelauch(workingDate);
            var totalRecords = data.Count;

            // Apply pagination
            var pagedData = data.Skip(start).Take(length).ToList();

            var columns = new[]
                {
                           
                new { data = "brandName", title = "Brand Name" },
                            
                new { data = "captionName", title = "Caption Name" },
                new { data = "commercialTypeName", title = "Commercial Type" },
                new { data = "channelName", title = "Channel Name" },
                new { data = "startTime", title = "Start Time" },
                           
            };
             return Json(new
            {
                draw = draw,
                recordsTotal = totalRecords,
                recordsFiltered = totalRecords,
                columns = columns,
                data = pagedData
            });
        }

        [HttpPost]
        public IActionResult ExportReportToExcel([FromForm] string reportType, [FromForm] string fromDate, [FromForm] string toDate,
                                         [FromForm] string transDate, [FromForm] string benchmarkType,
                                         [FromForm] string workingDate, [FromForm] string transmissionMonth)
        {
            var from = string.IsNullOrEmpty(fromDate)
             ? DateOnly.FromDateTime(DateTime.Now)
             : DateOnly.Parse(fromDate);

            var to = string.IsNullOrEmpty(toDate)
                ? DateOnly.FromDateTime(DateTime.Now)
                : DateOnly.Parse(toDate);
            var data = reportType switch
            {
                "Program with BM" => (object)_reportService.GetProgramWithBMReport(from, to),
                "Brands" => (object)_reportService.GetBrandReport(from, to),
                "Unknown [Company/Agency]" => (object)_reportService.GetUnknownCompanyAgency(workingDate),
                "Compaign Relaunch" => (object)_reportService.getCompaignRelauch(workingDate),
                "TVC Alert Summary" => (object)_reportService.GetTVCAlert(workingDate),
                "Kantaar Logs Upload" => (object)_reportService.GetKantaarLogsUploads(transmissionMonth),
                "Non-Benchmark Ads/Program" => benchmarkType == "ads"
                    ? (object)_reportService.GetNonbenchmarkCommercials(transDate)
                    : (object)_reportService.GetNonbenchmarkPrograms(transDate),

                _ => throw new ArgumentException("Invalid report type")
            };

           
        
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Report");

            if (data is IEnumerable<object> list)
            {
                var properties = list.First().GetType().GetProperties();
                int col = 1;

                // Write headers
                foreach (var prop in properties)
                    worksheet.Cells[1, col++].Value = prop.Name;

                // Write data
                int row = 2;
                foreach (var item in list)
                {
                    col = 1;
                    foreach (var prop in properties)
                    {
                        worksheet.Cells[row, col++].Value = prop.GetValue(item);
                    }
                    row++;
                }
            }


            var stream = new MemoryStream();
            package.SaveAs(stream);
            stream.Position = 0;

            var fileName = "Report.xlsx";
            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);

        }

    }
}
