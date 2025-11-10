using System.Dynamic;
using System.Text;
using Admin.Models;
using Admin.Services;
using ExcelDataReader;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Dynamic;
using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Org.BouncyCastle.Bcpg;
using System.Security.Cryptography.Xml;

namespace Admin.Controllers
{
    public class RosterController : Controller
    {
        private readonly ChannelServices _channelService;
        private readonly LogServices _logService;

        public RosterController(IConfiguration configuration)
        {
            _channelService = new ChannelServices(configuration);
            _logService = new LogServices(configuration);


        }
        [Authorize(Roles = "Admin,DPD")]
        public IActionResult Index()
        {
          
            var rosterviewmodal = new RosterViewModel();

            rosterviewmodal.QCOList = _channelService.GetQCOList();
            rosterviewmodal.isPosted = true;
            rosterviewmodal.channels = _channelService.GetChannelList();
            rosterviewmodal.rosterTableViewModel = null;


            return View(rosterviewmodal);
        }
        [Authorize(Roles = "Admin,DPD")]
        [HttpGet]
        public JsonResult CheckRosterPosted(string month)
        {
            var isPosted = _channelService.CheckRosterPosted(month);
            var isClosed = _channelService.CheckRosterClosed(month);
            return Json(new { success = true, isPosted = isPosted, isClosed = isClosed });

        }


        [Authorize(Roles = "Admin,DPD")]
        [HttpGet]
        public string GetUserAssignChannel(int UserId)
        {
            var channels = _channelService.GetUserChannel(UserId);
            return channels;
        }
        [Authorize(Roles = "Admin,DPD")]
        [HttpGet]
        public JsonResult GetUserTransferChannel(int user, int? transferTo, string? rosterdate,string? transferReason)
        {
            var transferChannels= _channelService.GetUserTransferChannel(user, transferTo, rosterdate, transferReason);

            return Json(transferChannels); // For GET requests
        }
        [Authorize(Roles = "Admin,DPD")]
        [HttpPost]
        public JsonResult GenerateRoster(string monthYear,int option)
        {
            var model = new RosterViewModel();

           model.QCOList = _channelService.GetQCOList();
           
            model.channels = _channelService.GetChannelList();
           
            //option = 1;
            if (option == 1)
            {
                var isPosted = _channelService.CheckRosterPosted(monthYear);
                var isClosed = _channelService.CheckRosterClosed(monthYear);

                
                var rostertableviewmodal = new RosterTableViewModel();
                var rosterinfo = new RosterInfo();

                if (isPosted != false)
                {
                    rosterinfo.isPosted = isPosted;
                    rosterinfo.isClosed = isClosed;
                    rosterinfo.MonthTitle = monthYear;
                    rostertableviewmodal.RosterTables = _channelService.GetMonthlyRoster(monthYear);
                    rostertableviewmodal.rosterInfo = rosterinfo;
                    model.rosterTableViewModel = rostertableviewmodal;

                }
                else
                {

                    rosterinfo.isPosted = isPosted;
                    rosterinfo.isClosed = isClosed;
                    rosterinfo.MonthTitle = monthYear;

                    int dayCount = 30;
                    if (!string.IsNullOrEmpty(monthYear) && DateTime.TryParse($"{monthYear}-01", out DateTime parsedDate))
                    {
                        int year = parsedDate.Year;
                        int month = parsedDate.Month;

                        dayCount = DateTime.DaysInMonth(year, month);


                    }
                   
                  
                    var qcolist = _channelService.GetQCOList();

                    var userslist = new List<RosterTable>();
                   
                    foreach (var item in qcolist)
                    {
                        var userlist = new RosterTable();
                        userlist.Id = item.Id;
                        userlist.Username = item.Name;
                        var duties = new List<string>();
                     
                        for (int i = 1; i <= dayCount; i++)
                        {
                            DateTime DayOfMonth = DateTime.ParseExact(monthYear + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture);
                            DayOfWeek dayOfWeek = DayOfMonth.DayOfWeek;

                            duties.Add("D");
                        }
                        userlist.Duties = duties;
                        userslist.Add(userlist);


                    }

                    rostertableviewmodal.RosterTables = userslist;
                    rostertableviewmodal.rosterInfo = rosterinfo;
                    var channels = _channelService.GetChannelList();
                    model.channels = channels;
                    model.QCOList = qcolist;
                    model.rosterTableViewModel = rostertableviewmodal;
                }
                return Json(model.rosterTableViewModel);
            }
            else
            {
                var rostertableviewmodal = new RosterTableViewModel();
                var rosterinfo = new RosterInfo();

                DateTime parsed = DateTime.ParseExact(monthYear, "yyyy-MM", null);
                string currMonthYear = parsed.AddMonths(1).ToString("yyyy-MM");


                rosterinfo.isPosted = _channelService.CheckRosterPosted(currMonthYear);
                rosterinfo.isClosed = _channelService.CheckRosterClosed(currMonthYear);
                rosterinfo.MonthTitle = currMonthYear;


              
                var rosterviewmodal = _channelService.GetMonthlyRoster(monthYear);

                DateTime parsedPrevMonth = DateTime.Parse($"{monthYear}-01");
                DateTime parsedCurrMonth = parsedPrevMonth.AddMonths(1);


                int prevMonthDays = DateTime.DaysInMonth(parsedPrevMonth.Year, parsedPrevMonth.Month);
                int currMonthDays = DateTime.DaysInMonth(parsedCurrMonth.Year, parsedCurrMonth.Month);

                // Get previous month's roster
                var previousRoster = _channelService.GetMonthlyRoster(monthYear);
                var rosterTable = new List<RosterTable>();

                // Clone duties
                foreach (var prevUser in previousRoster)
                {
                    var newUser = new RosterTable
                    {
                        Id = prevUser.Id,
                        Username = prevUser.Username,
                        Duties = new List<string>()
                    };

                    for (int i = 0; i < currMonthDays; i++)
                    {
                        if (i < prevUser.Duties.Count)
                        {
                            newUser.Duties.Add(prevUser.Duties[i]);
                        }
                        else
                        {
                            newUser.Duties.Add("D"); // Default duty if prev month had fewer days
                        }
                    }

                    rosterTable.Add(newUser);
                }
                rostertableviewmodal.rosterInfo = rosterinfo;
                rostertableviewmodal.RosterTables = previousRoster;
                model.rosterTableViewModel= rostertableviewmodal;

                return Json(model.rosterTableViewModel);
              

            }
            //return View("Index", rosterviewmodal);
        }
        [HttpPost]
        [Authorize(Roles = "Admin,DPD")]
        public JsonResult TransferChannel(IFormCollection form)
        {
            // Original: Dictionary<channelId, List<userId>>
            var channelUserMap = JsonConvert.DeserializeObject<Dictionary<int, List<int>>>(form["channelUserMap"]);

            // Inverted: Dictionary<userId, List<channelId>>
            var userChannelMap = new Dictionary<int, List<int>>();

            foreach (var kvp in channelUserMap)
            {
                int channelId = kvp.Key;
                List<int> userIds = kvp.Value;

                foreach (int userId in userIds)
                {
                    if (!userChannelMap.ContainsKey(userId))
                        userChannelMap[userId] = new List<int>();

                    userChannelMap[userId].Add(channelId);
                }
            }

            var addChannelTransfer = new AddChannelTransfer
            {
                UserId = int.Parse(form["UserId"]),
                TransferDate = DateOnly.Parse(form["TransferDate"]),
                TransferReason = form["TransferReason"],
               UserChannelMap=userChannelMap,
            };


            if (ModelState.IsValid)
            {
                #region log
                List<UserChannelTransfer> oldtransfers = new List<UserChannelTransfer>();

                foreach (var user in addChannelTransfer.UserChannelMap)
                {
                    
                        var oldChannelTransfer = _channelService.GetUserChannelTransfer(
                             user.Key,
                              addChannelTransfer.TransferDate.ToString("yyyy-MM-dd"),
                           
                                 addChannelTransfer.UserId


                        );
                       
                        if (oldChannelTransfer !=null)
                        {
                            oldtransfers.Add(oldChannelTransfer);
                        }
                    
                }





                _channelService.AddChannelTransfer(addChannelTransfer);



                List<UserChannelTransfer> newtransfers = new List<UserChannelTransfer>();
                foreach (var user in addChannelTransfer.UserChannelMap)
                {
                  
                        var newChannelTransfer = _channelService.GetUserChannelTransfer(
                              user.Key,
                          
                            addChannelTransfer.TransferDate.ToString("yyyy-MM-dd"),
                               addChannelTransfer.UserId


                        );

                        if (newChannelTransfer != null)
                        {
                            newtransfers.Add(newChannelTransfer);
                        }
                    
                }
                foreach(var transfer in oldtransfers)
                {
                    var ntransfer = newtransfers.Where(x => x.RecordId ==transfer.RecordId).First();
                    if (ntransfer != null)
                    {
                        _logService.AddLog(transfer, ntransfer, "ChannelTransfer", transfer.RecordId);
                    }
                }
                #endregion


                return Json(new { success = true, message = "Your Channel Transfer is Sucessful" });
            }
            else
            {
                return Json(new { success = false, message = "Please Fill All Fields" });
            }
        }
        [HttpPost]
        [Authorize(Roles = "Admin,DPD")]
        public IActionResult AddChannels([FromBody] AddChannelViewModel addChannelsViewModel)
        {
          
            var channels = _channelService.GetUserChannel(addChannelsViewModel.UserId);
            var oldChannelAssignment = _channelService.GetUserChannelAssignment(addChannelsViewModel.UserId);
            _channelService.AssignChannel(addChannelsViewModel);
            var newChannelAssignment = _channelService.GetUserChannelAssignment(addChannelsViewModel.UserId);

            if (oldChannelAssignment != null)
            {
                _logService.AddLog(oldChannelAssignment, newChannelAssignment, "UserChannelAssignments", oldChannelAssignment.RecordId);
            }
         


            return RedirectToAction("Index");
        }
        [HttpPost]
        [Authorize(Roles = "Admin,DPD")]
        public JsonResult SubmitRoster([FromBody] RosterSubmissionViewModel model)
        {
            var isPosted = _channelService.CheckRosterPosted(model.MonthYear);
            var isClosed = _channelService.CheckRosterClosed(model.MonthYear);
            if (!isPosted && model.UserRosters.Count > 0)
            {
                _channelService.AddRoster(model);
                return Json(new { success = true, message = "Roster submitted successfully.", isPosted = true, isClosed = isClosed, rosterMonth = model.MonthYear });
            }
            else if (model.UserRosters.Count <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Roster has not been generated. Please generate the roster before proceeding.",
                    isPosted = true,
                    isClosed = isClosed,
                    rosterMonth = model.MonthYear
                });

            }
            else
            {

                return Json(new { success = false, message = "This Roster is already posted.", isPosted = true, isClosed = isClosed, rosterMonth = model.MonthYear });
            }
        }


        [HttpPost]
        [Authorize(Roles = "Admin,DPD")]
        public IActionResult CloseRoster(string rosterMonth)
        {
            dynamic response = new ExpandoObject();

            if (string.IsNullOrWhiteSpace(rosterMonth) || rosterMonth.Trim().ToLower() == "undefined")
            {
                response.success = false;
                response.message = "Roster has not been generated. Please generate the roster before proceeding.";
                return Json(response);
            }

            var isPosted = _channelService.CheckRosterPosted(rosterMonth);
            var isClosed = _channelService.CheckRosterClosed(rosterMonth);

            if (isPosted)
            {
                _channelService.CloseRoster(rosterMonth);

                response.success = true;
                response.message = "Roster closed successfully.";
                response.isPosted = true;
                response.isClosed = true;
                response.rosterMonth = rosterMonth;
            }
            else
            {
                response.success = false;
                response.message = "Roster is not posted yet.";
                response.isPosted = false;
                response.isClosed = isClosed;
                response.rosterMonth = rosterMonth;
            }

            return Json(response);
        }

       
        [Authorize(Roles = "Admin,DPD")]
        public IActionResult UserChannelAssignment()
        {
            var model = new AssignChannelViewModel();
            model.assignChannelModels=_channelService.GetAllUserChannels();
            model.channels = _channelService.GetChannelList();
            return View("ChannelAssignments",model);
          
        }
        [HttpPost]
        [Authorize(Roles = "Admin,DPD")]
        public IActionResult QuickTransfer([FromBody]TransferChannelViewModel transferChannelViewModel)
        {
            if (ModelState.IsValid)
            {
                var userChannelMap = new Dictionary<int, List<int>>();

             
                var channelList = transferChannelViewModel.Channels
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)  
                    .Select(int.Parse)                                 // convert to int
                    .ToList();

                // Insert into dictionary with TransferTo as key
                userChannelMap[int.Parse(transferChannelViewModel.TransferTo)] = channelList;


               

                var addChannelTransfer = new AddChannelTransfer
                {
                    UserId = int.Parse(transferChannelViewModel.TransferBy),
                    TransferDate = DateOnly.Parse(transferChannelViewModel.RosterDate),
                    TransferReason = transferChannelViewModel.TransferReason,
                    UserChannelMap = userChannelMap,
                };
                var firstKey = addChannelTransfer.UserChannelMap.Keys.FirstOrDefault();

                var oldTransfer = _channelService.GetUserChannelTransfer(firstKey,addChannelTransfer.TransferDate.ToString("yyyy-MM-dd"),addChannelTransfer.UserId);
                _channelService.AddChannelTransfer(addChannelTransfer);
                var newTransfer = _channelService.GetUserChannelTransfer(firstKey, addChannelTransfer.TransferDate.ToString("yyyy-MM-dd"), addChannelTransfer.UserId);
                if (oldTransfer != null)
                {
                    _logService.AddLog(oldTransfer, newTransfer, "ChannelTransfer", oldTransfer.RecordId);
                }
                return Json(new { success = true, message = "Your Channel Transfer is Sucessful" });
            }
            else
            {
                return Json(new { success = false, message = "Please Fill All Fields" });
            }
        }



    }
}
