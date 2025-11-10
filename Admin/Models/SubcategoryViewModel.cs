using System.ComponentModel.DataAnnotations;

namespace Admin.Models
{
    public class SubcategoryViewModel
    {
        public List<Category> Categories { get; set; }
        public List<Subcategory> Subcategories { get; set; }
    }
    public class AddSubcategoryViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Subcategory name is required.")]
        public string Name { get; set; }
        public bool isActive { get; set; }
        [Required(ErrorMessage = "Category is required.")]
        public int categoryId { get; set; }
    }
   
}
