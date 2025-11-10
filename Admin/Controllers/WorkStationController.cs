using Admin.Models;
using Admin.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Admin.Controllers
{
    public class WorkStationController : Controller
    {
        private readonly WorkStationServices _workstationService;
        private readonly LogServices _logService;
        private readonly string _connectionString;
        public WorkStationController(IConfiguration configuration)
        {
            _workstationService = new WorkStationServices(configuration);
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            _logService = new LogServices(configuration);

        }
        public IActionResult WorkStation()
        {
            var  model=_workstationService.GetWorkStation();
            return View(model);
        }
        [Authorize(Roles = "Admin,DPD")]
        [HttpPost]
        public IActionResult AddWorkStation([FromBody] WorkStation workStation)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors)
                                              .Select(e => e.ErrorMessage);
                return BadRequest(new { success = false, errors });
            }

            _workstationService.AddWorkStation(workStation);
            return Ok(new { success = true, message = "WorkStation added successfully" });
        }

        [Authorize(Roles = "Admin,DPD")]
        [HttpPost]
        public IActionResult EditWorkStation([FromBody] WorkStation workStation)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors)
                                              .Select(e => e.ErrorMessage);
                return BadRequest(new { success = false, errors });
            }
            var oldworkstation = _workstationService.GetWorkStationById(workStation.Id);
            if (oldworkstation == null)
            {
                return NotFound("workstation not found.");
            }

            _workstationService.UpdateWorkStation(workStation);
            var newWorkStation = _workstationService.GetWorkStationById(workStation.Id);

            _logService.AddLog(oldworkstation, newWorkStation, "mgWorkStation", workStation.Id);

           
            return Ok(new { success = true, message = "WorkStation updated successfully" });
        }

        public IActionResult WorkStationType()
        {
            var model=_workstationService.GetWorkStationTypes();

            return View(model);
        }
        [Authorize(Roles = "Admin,DPD")]
        [HttpPost]
        public IActionResult AddWorkStationType([FromBody] WorkStationType workStationType)
        {


            if (!ModelState.IsValid)
            {
                if (workStationType.Name == null)
                {
                    TempData["ErrorMessage"] = "Please fill work station type name.";
                }
                return RedirectToAction("WorkStationType");
            }
            _workstationService.AddWorkStationType(workStationType);

            return RedirectToAction("WorkStationType");
        }
        [Authorize(Roles = "Admin,DPD")]
        [HttpPost]
        public IActionResult EditWorkStationType([FromBody] WorkStationType workStationType)
        {


            if (!ModelState.IsValid)
            {

                return BadRequest(ModelState);
            }
            var oldworkstationType = _workstationService.GetWorkStationTypeById(workStationType.Id);
            if (oldworkstationType == null)
            {
                return NotFound("workstationtype not found.");
            }

            _workstationService.UpdateWorkStationType(workStationType);
            var newWorkStationType = _workstationService.GetWorkStationTypeById(workStationType.Id);

            _logService.AddLog(oldworkstationType, newWorkStationType, "mgWorkStationtType", workStationType.Id);
           
            return Ok(new { message = "WorkStation Type updated successfully" });
        }
    }
}
