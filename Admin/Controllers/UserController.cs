using System.Security.Claims;
using Admin.Models;
using Admin.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MySql.Data.MySqlClient;
using Dapper;

namespace Admin.Controllers
{
    public class UserController : Controller
    {
        private readonly UserServices _userService;
        private readonly string _connectionString;
        private readonly LogServices _logService;
        public UserController(IConfiguration configuration)
        {
            _userService = new UserServices(configuration);
            _connectionString = configuration.GetConnectionString("MainConnection");
            _logService = new LogServices(configuration);

        }

        [HttpPost]
        public IActionResult GetUsersData()
        {
            var result = _userService.GetUsersData(Request.Form);
            return Json(result);
        }
        //ORDER BY { sortColumnName}
        //{ sortDirection}
        [Authorize]
        public IActionResult Users()
        {
            var model=_userService.GetUsers();

            return View(model);
        }
        [Authorize(Roles = "Admin,DPD")]
        [HttpPost]
        public IActionResult AddUser(AddUserViewModel addUserViewModel)
        {
            if (!ModelState.IsValid)
            {

                var errorMessages = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new { errors = errorMessages });
            }

            _userService.AddUser(addUserViewModel);
            return Ok(new { message = "User added successfully." });
        }
        [Authorize(Roles = "Admin,DPD")]
        [HttpPost]
        public IActionResult EditPassword([FromBody] UserPassword dto)
        {
            if(!string.IsNullOrWhiteSpace(dto.Password))
            {
                _userService.EditPassword(dto.UserId,dto.Password);

            }
            return Ok(new { message = "password change successfully." });
        }

        [Authorize(Roles = "Admin,DPD")]
        [HttpPost]
        public IActionResult EditUser(EditUserViewModel editUserViewModel)
        {


            if (!ModelState.IsValid)
            {

                var errorMessages = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new { errors = errorMessages });
            }
            var oldUser = _userService.GetUserById(editUserViewModel.Id);
            if (oldUser == null)
            {
                return NotFound("user not found.");
            }
            
            _userService.EditUser(editUserViewModel);
            var newUser = _userService.GetUserById(editUserViewModel.Id);

            _logService.AddLog(oldUser, newUser, "mguser", editUserViewModel.Id);
          

            return Ok(new { message = "User edit successfully." });
        }

         [Authorize]
        public IActionResult Groups()
        {
            var model=_userService.GetGroups();
            return View(model);
        }
        [Authorize(Roles = "Admin,DPD")]
        [HttpPost]
        public IActionResult AddGroup([FromBody] Groups group)
        {
            if (!ModelState.IsValid)
            {
                if (string.IsNullOrWhiteSpace(group.Name))
                {
                    return BadRequest(new { message = "Please enter a valid group name." });
                }


            }
            _userService.AddGroup(group);
            return Ok(new { message = "Group added successfully." });
           

        }
        [Authorize(Roles = "Admin,DPD")]
        [HttpPost]
        public IActionResult EditGroup([FromBody] Groups group)
        {


            if (!ModelState.IsValid)
            {

                return BadRequest(ModelState);
            }
            var oldUser = _userService.GetGroupById(group.Id);
            if (oldUser == null)
            {
                return NotFound("group not found.");
            }

            _userService.UpdateGroup(group);
            var newUser = _userService.GetGroupById(group.Id);

            _logService.AddLog(oldUser, newUser, "mgGroup", group.Id);

           
            return Ok(new { message = "Group updated successfully" });
        }
        [Authorize]
        public IActionResult UserGroupDetail()
        {
            var model = _userService.GetGroupDetail();
            return View(model);
        }
        public IActionResult GroupRights()
        {
          
            return View();
        }
        public IActionResult Login()
        {
          
            return View();
        }
        //[HttpPost]
        //public async Task<IActionResult> Login(string username,string password)
        //{
        //    var result = await _userService.LoginUserAsync(username, password);

        //    if (result.success)
        //    {
        //        var claims = new List<Claim>
        //        {
        //            new Claim(ClaimTypes.Name, result.username),
        //            new Claim(ClaimTypes.NameIdentifier, result.userId.ToString()),
        //            new Claim("GroupIds", string.Join(",", result.groupIds))
        //        };

        //        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        //        var principal = new ClaimsPrincipal(identity);

        //        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        //        GlobalUser.UserId = result.userId;

        //        return RedirectToAction("Index", "Home");
        //    }

        //    ModelState.AddModelError("", "Invalid login");
        //    return View();
        //    //if (_userService.LoginUser(username, password))
        //    //    return RedirectToAction("Users");
        //    //return View();
        //}
        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            var result = await _userService.LoginUserAsync(username, password);

            if (result.success)
            {
                var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, result.username),
            new Claim(ClaimTypes.NameIdentifier, result.userId.ToString()),
            new Claim("GroupIds", string.Join(",", result.groupIds))
        };

                // Map GroupIds to Roles
                if (result.groupIds.Contains(55))
                    claims.Add(new Claim(ClaimTypes.Role, "Admin"));

                if (result.groupIds.Contains(57))
                    claims.Add(new Claim(ClaimTypes.Role, "TS"));

                if (result.groupIds.Contains(56))
                    claims.Add(new Claim(ClaimTypes.Role, "CS"));

                if (result.groupIds.Contains(58))
                    claims.Add(new Claim(ClaimTypes.Role, "DPD"));

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
                GlobalUser.UserId = result.userId;

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", "Invalid login");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "User"); // or any other page
        }

    }
}
