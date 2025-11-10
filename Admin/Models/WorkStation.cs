using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Admin.Models
{
    public class WorkStationViewModel
    {
        public List<WorkStation> WorkStationList { get; set; }
        public List<WorkStationType> WorkStationTypeList { get; set; }
    }
    public class WorkStation
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Workstation name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Username is required")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }

        [Required(ErrorMessage = "IP address is required")]
        [RegularExpression(@"^(?:[0-9]{1,3}\.){3}[0-9]{1,3}$", ErrorMessage = "Invalid IP address format")]
        public string IP { get; set; }

        [Required(ErrorMessage = "Share path is required")]
        public string Share { get; set; }

        public bool isActive { get; set; }

        [Required(ErrorMessage = "WorkStation type is required")]
        public int WorkStationTypeId { get; set; }
        [ValidateNever]
        public WorkStationType WorkStationType { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }
    public class WorkStationType
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "workstation type name is required.")]
        public string Name { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime ModifiedOn { get; set; }
        public bool isActive { get; set; }
    }
}
