using System.ComponentModel.DataAnnotations;

namespace Admin.Models
{
    public class UserViewModel
    {
        public List<User> users {  get; set; }
        public List<Groups> groups { get; set; }
    }
    public class User
    {
        
        public int Id { get; set; }
        public string Name { get; set; }
        public string LoginId { get; set; }
        public bool isActive { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public string GroupNames { get; set; }
        public string GroupIds { get; set; }    
    }
    public class Groups
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public bool isActive { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }
    public class AddUserViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "User name is required.")]
        public string Name { get; set; }

        public bool isActive { get; set; }

        public List<int> GroupIds { get; set; }


        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirm Password is required.")]
        [Compare("Password", ErrorMessage = "Password and Confirm Password do not match.")]
        public string ConfirmPassword { get; set; }
    }
    public class EditUserViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "User name is required.")]
        public string Name { get; set; }

        public bool isActive { get; set; }

        public List<int> GroupIds { get; set; }
    }
    public class UserGroupDetailsModel
    {
        public List<User> users { get; set; }
        public List<Groups> groups { get; set; }
    }
    public class UserPassword
    {
        public int UserId { get; set; }
        public string Password { get; set; }
    }
}
