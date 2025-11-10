using System.ComponentModel.DataAnnotations;

namespace Admin.Models
{
    public class ChannelNetwork
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Channel network name is required.")]
    
        public string Name { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime ModifiedOn { get; set; }

        public bool isActive { get; set; }
    }

}
