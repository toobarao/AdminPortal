using System.ComponentModel.DataAnnotations;

namespace Admin.Models
{
    public class ChannelFamily
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Channel family name is required.")]
        public string Name { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime ModifiedOn { get; set; }
        public bool isActive { get; set; }
    }
    public class ChannelType
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Channel type name is required.")]
        public string Name { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime ModifiedOn { get; set; }
        public bool isActive { get; set; }
    }
    public class Channel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Channel  name is required.")]
        public string Name { get; set; }
        public bool isActive { get; set; }
    }
}
