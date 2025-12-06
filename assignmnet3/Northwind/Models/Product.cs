using System.ComponentModel.DataAnnotations;

namespace NorthwindMVC.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Display(Name = "Product Name")]
        [Required(ErrorMessage = "Product Name is required.")]
        public string ProductName { get; set; }

        [Display(Name = "Supplier ID")]
        public int SupplierId { get; set; }

        [Display(Name = "Category ID")]
        public int CategoryId { get; set; }

        [Display(Name = "Quantity Per Unit")]
        public string QuantityPerUnit { get; set; }

        [Display(Name = "Unit Price")]
        [DataType(DataType.Currency)]
        [Required(ErrorMessage = "Unit Price is required.")]
        public decimal UnitPrice { get; set; }

        [Display(Name = "Units In Stock")]
        [Required(ErrorMessage = "Units In Stock is required.")]
        public int UnitsInStock { get; set; }

        [Display(Name = "Units On Order")]
        public int UnitsOnOrder { get; set; }

        [Display(Name = "Reorder Level")]
        public int ReorderLevel { get; set; }

        [Display(Name = "Discontinued")]
        public bool Discontinued { get; set; }

        // Navigation property to Category
        public Category Category { get; set; }
    }
}