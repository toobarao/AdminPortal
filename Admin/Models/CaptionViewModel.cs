using System.ComponentModel.DataAnnotations;

namespace Admin.Models
{
    public class CaptionViewModel
    {
        public List<Caption> Captions { get; set; }
        public List<Brand> Brands { get; set; }
        public List<CommercialType> CommercialType { get; set; }
        public List<Varient> Variant { get; set; }
    }
    public class Caption
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool isActive { get; set; }
        public int commercialTypeId {  get; set; }  
        public string CommercialTypeName { get; set; }
        public string BrandName { get; set; }   
        public int brandId { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime ModifiedOn { get; set; }

    }
    public class CommercialType
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Commercial type name is required.")]
        public string Name { get; set; }
        public bool isActive { get; set; }
        public DateTime CreatedOn { get; set; } 
        public DateTime ModifiedOn { get; set; } 
        public bool isLA { get; set; }
    }
    public class Varient
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool isActive { get; set; }

    }
    public class AddCaptionViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Caption name is required.")]
        public string captionName { get; set; }
        [Required(ErrorMessage = "Commercial type is required.")]
        public int commercialTypeId { get; set; }
        [Required(ErrorMessage = "brand is required.")]
        public int brandId { get; set; }
        public bool isActive { get; set; }
    }

}
