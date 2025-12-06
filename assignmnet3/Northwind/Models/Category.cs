using System.ComponentModel.DataAnnotations;

namespace NorthwindMVC.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Display(Name = "Category Name")]
        [Required(ErrorMessage = "Category Name is required.")]
        public string CategoryName { get; set; }

        [Display(Name = "Description")]
        public string Description { get; set; }
        public int unitsOnOrder { get; set; }
    }
}

