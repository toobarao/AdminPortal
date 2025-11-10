using System.Security.Claims;
using System.Text;
using Admin.Models;
using Admin.Services;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace Admin.Controllers
{
    public class ProgramController : Controller
    {
        private readonly ProgramServices _programService;
        private readonly string _connectionString;
        private readonly LogServices _logService;

        public ProgramController(IConfiguration configuration)
        {
            _programService = new ProgramServices(configuration);
            _connectionString = configuration.GetConnectionString("MainConnection");
            _logService = new LogServices(configuration);

        }
        public IActionResult Programs()
        {
            
            var model=_programService.GetProgram();
            return View(model);
        }
        [HttpPost]
        public IActionResult GetProgramsPaged()
        {
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Request.Form["start"].FirstOrDefault();   // skip
            var length = Request.Form["length"].FirstOrDefault(); // page size
            var statusFilter = Request.Form["statusFilter"].FirstOrDefault();
            var searchValue = Request.Form["search[value]"].FirstOrDefault();
            var programTypeFilter = Request.Form["programTypeFilter"].FirstOrDefault();
            var channelFilter = Request.Form["channelFilter"].FirstOrDefault();
            var weekDayFilter = Request.Form["weekDayFilter"].FirstOrDefault();

            int pageSize = length != null ? Convert.ToInt32(length) : 25;
            int skip = start != null ? Convert.ToInt32(start) : 0;

            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();

                // COUNT(*) for total records
                var totalRecords = connection.ExecuteScalar<int>("SELECT COUNT(*) FROM pktvmedia.trprogram");

                // Build query
                    var sql = new StringBuilder(@"
                                                SELECT 
                                                    p.programID AS Id, 
                                                    p.channelID as ChannelId,
                                                    p.programTypeID AS ProgramTypeId,
                                                    p.programName AS Name, 
                                                    LOWER(p.weekDay) AS weekDay,
                                                    p.isActive AS isActive,
                                                    p.insertDate AS CreatedOn,
                                                    p.editDate AS ModifiedOn,
                                                    c.channelName AS ChannelName,
                                                    pt.programTypeName AS ProgramTypeName
                                                FROM pktvmedia.trprogram p
                                                LEFT JOIN pktvmedia.rechannel c ON p.channelID = c.channelID
                                                LEFT JOIN pktvmedia.trprogramtype pt ON p.programTypeID = pt.programTypeID
                                                WHERE 1=1
                                            ");

                var parameters = new DynamicParameters();
                if (statusFilter == "active")
                {
                    sql.Append(" AND p.isActive = 1 ");
                }
                else if (statusFilter == "inactive")
                {
                    sql.Append(" AND p.isActive = 0 ");
                }
                if (!string.IsNullOrEmpty(programTypeFilter))
                {
                    sql.Append(" AND p.programTypeID = @ProgramTypeId ");
                    parameters.Add("@ProgramTypeId", programTypeFilter);
                }

                // 🔹 Channel filter
                if (!string.IsNullOrEmpty(channelFilter))
                {
                    sql.Append(" AND p.channelID = @ChannelId ");
                    parameters.Add("@ChannelId", channelFilter);
                }

                // 🔹 Weekday filter
                if (!string.IsNullOrEmpty(weekDayFilter))
                {
                    sql.Append(" AND LOWER(p.weekDay) = @WeekDay ");
                    parameters.Add("@WeekDay", weekDayFilter.ToLower());
                }

                // apply search filter if provided
                if (!string.IsNullOrEmpty(searchValue))
                {
                    sql.Append(" AND (p.programName LIKE @Search OR c.channelName LIKE @Search)");
                    parameters.Add("@Search", "%" + searchValue + "%");
                }

                sql.Append(" ORDER BY p.programID LIMIT @Skip, @Take;");
                parameters.Add("@Skip", skip);
                parameters.Add("@Take", pageSize);

                var data = connection.Query(sql.ToString(), parameters).ToList();

                // Count after filtering
                var filteredCount = string.IsNullOrEmpty(searchValue)
                    ? totalRecords
                    : connection.ExecuteScalar<int>(
                        "SELECT COUNT(*) FROM pktvmedia.trprogram p LEFT JOIN pktvmedia.rechannel c ON p.channelID = c.channelID WHERE p.programName LIKE @Search OR c.channelName LIKE @Search",
                        new { Search = "%" + searchValue + "%" });

                return Json(new
                {
                    draw = draw,
                    recordsTotal = totalRecords,
                    recordsFiltered = filteredCount,
                    data = data.Select(p => new {
                        id = p.Id,   // ✅ lowercase 'id'
                        channelName = p.ChannelName,
                        weekDay = p.weekDay,
                        programTypeName = p.ProgramTypeName,
                        name = p.Name,
                        createdOn = p.CreatedOn.ToString("yyyy-MM-dd"),
                        modifiedOn = p.ModifiedOn,
                        channelId=p.ChannelId,
                        programTypeId=p.ProgramTypeId,
                        isActive =p.isActive,
                        //actions = $"<button class='btn btn-secondary edit-program-btn' " +
                        //$"data-id='{p.Id} data-name={p.Name} data-channel={p.ChannelName} data-programtype={p.ProgramTypeName} data-weekday={p.weekDay} data-active={p.isActive}'>Edit</button>"
                    })
                });
            }
        }

        public JsonResult GetPrograms(int? programTypeId, int? channelId,string? weekDays)
        {
           
            var programs = _programService.GetProgram(programTypeId,channelId, weekDays);

            return Json(programs);
        }
        [Authorize(Roles = "Admin,DPD")]
        [HttpPost]
        public IActionResult AddProgram(Programs program)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors)
                                              .Select(e => e.ErrorMessage);
                return BadRequest(new { success = false, errors });
            }

            _programService.AddProgram(program);
            return Ok(new { success = true, message = "Program added successfully" });
        }

        [Authorize(Roles = "Admin,DPD")]
        [HttpPost]
        public IActionResult EditProgram(Programs program)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors)
                                              .Select(e => e.ErrorMessage);
                return BadRequest(new { success = false, errors });
            }
            var oldprogram = _programService.GetProgramById(program.Id);
            if (oldprogram == null)
            {
                return NotFound("program not found.");
            }

            _programService.UpdateProgram(program);
            var newProgram = _programService.GetProgramById(program.Id);

            _logService.AddLog(oldprogram, newProgram, "trprogram", program.Id);
            
            return Ok(new { success = true, message = "Program updated successfully" });
        }

        public IActionResult ProgramType()
        {
            var model = _programService.GetProgramTypes();
            return View(model);
        }
        [Authorize(Roles = "Admin,DPD")]
        [HttpPost]
        public IActionResult AddProgramType([FromBody] ProgramType programType)
        {


            if (!ModelState.IsValid)
            {
                if (programType.Name == null)
                {
                    TempData["ErrorMessage"] = "Please fill program type name.";
                }
                return RedirectToAction("ProgramType");
            }
            _programService.AddProgramType(programType);

            return RedirectToAction("ProgramType");
        }
        [Authorize(Roles = "Admin,DPD")]
        [HttpPost]
        public IActionResult EditProgramType([FromBody] ProgramType programType)
        {


            if (!ModelState.IsValid)
            {

                return BadRequest(ModelState);
            }
            var oldprogramType = _programService.GetProgramTypeById(programType.Id);
            if (oldprogramType == null)
            {
                return NotFound("program type not found.");
            }

            _programService.UpdateProgramType(programType);
            var newProgramType = _programService.GetProgramTypeById(programType.Id);

            _logService.AddLog(oldprogramType, newProgramType, "trprogramtype", programType.Id);
          
            return Ok(new { message = "Program Type updated successfully" });
        }
    }
}
