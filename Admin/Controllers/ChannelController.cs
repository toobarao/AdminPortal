using Admin.Models;
using Admin.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Admin.Controllers
{
    public class ChannelController : Controller
    {
        private readonly ChannelServices _channelService;
        private readonly LogServices _logService;
        private readonly string _connectionString;
        public ChannelController(IConfiguration configuration)
        {
            _channelService = new ChannelServices(configuration);
            _connectionString = configuration.GetConnectionString("MainConnection");
            _logService = new LogServices(configuration);

        }
    
        [HttpPost]
        public IActionResult SubmitAssignment(AddChannelAssignmentViewModel model, string channelAssignmentsJson)
        {
            if (!string.IsNullOrEmpty(channelAssignmentsJson))
            {
                model.channelAssignments = JsonConvert.DeserializeObject<List<ChannelAssigned>>(channelAssignmentsJson);
            }

            // Now model.channelAssignments contains the data you built in JS
            return View(); // or redirect
        }

        public IActionResult ChannelFamily()
        {
            var channelFamily=_channelService.GetChannelFamily();
            return View(channelFamily);
        }
        [Authorize(Roles = "Admin,TS")]
        [HttpPost]
        public IActionResult AddChannelFamily([FromBody] ChannelFamily channelFamily)
        {


            if (!ModelState.IsValid)
            {
                if (channelFamily.Name == null)
                {
                    TempData["ErrorMessage"] = "Please fill channel family name.";
                }
                return RedirectToAction("ChannelFamily");
            }
            _channelService.AddChannelFamily(channelFamily);

            return RedirectToAction("ChannelFamily");
        }
        [Authorize(Roles = "Admin,TS")]
        [HttpPost]
        public IActionResult EditChannelFamily([FromBody] ChannelFamily channelFamily)
        {


            if (!ModelState.IsValid)
            {

                return BadRequest(ModelState);
            }
            var oldchannelFamily = _channelService.GetChannelFamilyById(channelFamily.Id);
            if (oldchannelFamily == null)
            {
                return NotFound("channel family not found.");
            }
            _channelService.UpdateChannelFamily(channelFamily);
            var newChannelFamily = _channelService.GetChannelFamilyById(channelFamily.Id);

            _logService.AddLog(oldchannelFamily, newChannelFamily, "rechannelfamily", channelFamily.Id);

           
            return Ok(new { message = "Channel updated successfully" });
        }
        public IActionResult ChannelNetwork()
        {
            var model = _channelService.GetChannelNetwork();
            return View(model);
        }
        [Authorize(Roles = "Admin,TS")]
        [HttpPost]
        public IActionResult AddChannelNetwork([FromBody] ChannelNetwork channelNetwork)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Return all validation errors
            }

            _channelService.AddChannelNetwork(channelNetwork);
            return Ok(new { message = "Channel Network added successfully" });
        }

        [Authorize(Roles = "Admin,TS")]
        [HttpPost]
        public IActionResult EditChannelNetwork([FromBody] ChannelNetwork channelNetwork)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Validation errors sent back to AJAX
            }
            var oldchannelNetwork = _channelService.GetChannelNetworkById(channelNetwork.Id);
            if (oldchannelNetwork == null)
            {
                return NotFound("channel family not found.");
            }
            _channelService.UpdateChannelNetwork(channelNetwork);
            var newChannelNetwork = _channelService.GetChannelNetworkById(channelNetwork.Id);

            _logService.AddLog(oldchannelNetwork, newChannelNetwork, "rechannelnetwork", channelNetwork.Id);

           
            return Ok(new { message = "Channel Network updated successfully" });
        }

        public IActionResult ChannelType()
        {
            var model = _channelService.GetChannelType();
            return View(model);
        }
        [Authorize(Roles = "Admin,TS")]
        [HttpPost]
        public IActionResult AddChannelType([FromBody] ChannelType channelType)
        {


            if (!ModelState.IsValid)
            {
                if (channelType.Name == null)
                {
                    TempData["ErrorMessage"] = "Please fill channel type name.";
                }
                return RedirectToAction("ChannelType");
            }
            _channelService.AddChannelType(channelType);

            return RedirectToAction("ChannelFamily");
        }
        [Authorize(Roles = "Admin,TS")]
        [HttpPost]
        public IActionResult EditChannelType([FromBody] ChannelType channelType)
        {


            if (!ModelState.IsValid)
            {

                return BadRequest(ModelState);
            }
            var oldchannelType = _channelService.GetChannelTypeById(channelType.Id);
            if (oldchannelType == null)
            {
                return NotFound("channel type not found.");
            }
            _channelService.UpdateChannelType(channelType);
            var newChannelType = _channelService.GetChannelTypeById(channelType.Id);

            _logService.AddLog(oldchannelType, newChannelType, "rechanneltype", channelType.Id);

           
            return Ok(new { message = "Channel Type updated successfully" });
        }
      
       
        public IActionResult FeatureSetting()
        {
            var model = _channelService.GetFeatureSettings();
            return View(model);
        }
        [Authorize(Roles = "Admin,TS")]
        [HttpPost]
        public IActionResult AddFeatureSetting([FromBody] FeatureSetting featureSetting)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _channelService.AddFeatureSetting(featureSetting);
            return Ok(new { message = "Feature Setting added successfully" });
        }

        [Authorize(Roles = "Admin,TS")]
        [HttpPost]
        public IActionResult EditFeatureSetting([FromBody] FeatureSetting featureSetting)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var oldfeaturesetting = _channelService.GetFeatureSettingById(featureSetting.Id);
            if (oldfeaturesetting == null)
            {
                return NotFound("feature setting not found.");
            }
            _channelService.UpdateFeatureSetting(featureSetting);
            var newfeaturesetting = _channelService.GetFeatureSettingById(featureSetting.Id);

            _logService.AddLog(oldfeaturesetting, newfeaturesetting, "refeaturesetting", featureSetting.Id);

           
            return Ok(new { message = "Feature Setting updated successfully" });
        }

        public IActionResult FTPSetting()
        {
            var model = _channelService.GetFTPSettings();
            return View(model);
        }
        [Authorize(Roles = "Admin,TS")]
        [HttpPost]
        public IActionResult AddFTPSetting([FromBody] FTPSetting fTPSetting)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Return validation errors for AJAX
            }

            _channelService.AddFTPSettings(fTPSetting);
            return Ok(new { message = "FTPSetting added successfully" });
        }

        [Authorize(Roles = "Admin,TS")]
        [HttpPost]
        public IActionResult EditFTPSetting([FromBody] FTPSetting fTPSetting)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new { errors });
            }
            var oldftpsetting = _channelService.GetFTPSettingById(fTPSetting.Id);
            if (oldftpsetting == null)
            {
                return NotFound("ftpsetting not found.");
            }
            _channelService.UpdateFTPSettings(fTPSetting);
            var newftpsetting = _channelService.GetFTPSettingById(fTPSetting.Id);

            _logService.AddLog(oldftpsetting, newftpsetting, "reftpsetting", fTPSetting.Id);

           
            return Ok(new { message = "FTP Setting updated successfully" });
        }

        public IActionResult ChannelConfig()
        {
            var model = _channelService.GetChannelConfig();
            return View(model);
        }
       
        [Authorize(Roles = "Admin,TS")]
        [HttpPost]
        public IActionResult AddChannelConfig([FromForm] ChannelConfig channelConfig)
        {
            if (!ModelState.IsValid)
            {
                var errorList = ModelState.Values.SelectMany(v => v.Errors)
                                                 .Select(e => e.ErrorMessage)
                                                 .ToList();

                return BadRequest(new { success = false, errors = errorList });
            }

            _channelService.AddChannelConfig(channelConfig);

            return Ok(new { success = true, message = "Channel added successfully" });
        }

        [Authorize(Roles = "Admin,TS")]
        [HttpPost]
        public IActionResult EditChannelConfig([FromForm] ChannelConfig channelConfig)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new { success = false, errors });
            }
            var oldchannelconfig = _channelService.GetChannelConfigById(channelConfig.Id);
            if (oldchannelconfig == null)
            {
                return NotFound("Channel Config not found.");
            }
            _channelService.UpdateChannelConfig(channelConfig);
            var newchannelconfig = _channelService.GetChannelConfigById(channelConfig.Id);

            _logService.AddLog(oldchannelconfig, newchannelconfig, "rechannel", channelConfig.Id);

          
            return Ok(new { success = true, message = "Channel updated successfully" });
        }

    }
}
