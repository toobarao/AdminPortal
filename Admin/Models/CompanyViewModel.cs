using System.ComponentModel.DataAnnotations;

namespace Admin.Models
{
    public class CompanyViewModel
    {
        public List<Company> Companies { get; set; }
        public List<Agency> Agencies { get; set; }
    }
    public class Company
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool isActive { get; set; }
        public int AgencyId { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime ModifiedOn { get; set; }
        
    }
    public class Agency
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="Agency Name is Required")]
        public string Name { get; set; }
        public DateTime createdOn { get; set; }
        public DateTime ModifiedOn { get; set; }
        public bool isActive { get; set; }
    }
    public class AddCompanyViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "company name is required.")]
        public string Name { get; set; }
        public bool isActive { get; set; }
        [Required(ErrorMessage = "agency is required.")]
        public int agencyId { get; set; }   

    }
}
