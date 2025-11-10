using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Admin.Models
{
    public enum WeekDay
    {
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday,
        Sunday
    }

    public class ProgramViewModel
    {
        public List<Programs> ProgramList { get; set; }
        public List<Channel> channels { get; set; }
        public List<ProgramType> programTypes { get; set; }
        public List<WeekDay> AllWeekDays { get; set; } = Enum.GetValues(typeof(WeekDay)).Cast<WeekDay>().ToList();
    }
    
    public class Programs
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Program name is required")]
      
        public string Name { get; set; }

        [Required(ErrorMessage = "Week day is required")]
        public string weekDay { get; set; }

        [Required(ErrorMessage = "Channel is required")]
        public int ChannelId { get; set; }

        [Required(ErrorMessage = "Program type is required")]
        public int ProgramTypeId { get; set; }
        [ValidateNever]
        public  Channel channel { get; set; }
        [ValidateNever]
        public ProgramType programType { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime ModifiedOn { get; set; }

        public bool isActive { get; set; }
    }
    public class ProgramType
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "program type name is required.")]
        public string Name { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime ModifiedOn { get; set; }
        public bool isActive { get; set; }
    }
}
