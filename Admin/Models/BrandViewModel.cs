using System.ComponentModel.DataAnnotations;

namespace Admin.Models
{
    public class BrandViewModel
    {
        public List<Brand> Brands { get; set; }
        public List<Category> Categories { get; set; }
        public List<Subcategory> Subcategories { get; set; }
              public List<Company> Companies { get; set; }
        public List<Agency> agencies { get; set; }

    }
    public class Brand
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public int subcategoryId { get; set; }
        public string subcategoryName { get; set; }
        public string categoryName { get; set; }
        public int agencyId { get; set; }
        public string agencyName { get; set; }
        public int companyId { get; set; }
        public int categoryId { get; set; }
        
        public string companyName { get; set; }
        public bool isActive { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime ModifiedOn { get; set; }
    }
    public class Category
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Category name is required.")]
        public string Name { get; set; }
        public bool isActive { get; set; }
        public DateTime CreatedOn {  get; set; }
        public DateTime? ModifiedOn { get; set; }
    }
    public class Subcategory
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "subcategory name is required.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Category is required.")]
        public int categoryId {  get; set; }
        public string CategoryName { get; set; }    
        public bool isActive { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }
    public class AddBrandViewModel
    {
        public int brandId { get; set; }
        [Required]
        public string brandName { get; set; }
        public bool isActive { get; set; }
        public  int? companyId { get; set; }
        public int? agencyId { get; set; }
        [Required]
        public int subcategoryId { get; set; }
        [Required]

        public int categoryId { get; set; }
    }

}
