using System.ComponentModel.DataAnnotations;

namespace wawapi.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Seller ID is required")]
        public string SellerId { get; set; }

        [Required(ErrorMessage = "Category ID is required")]
        public int CategoryId { get; set; }

        public int? BrandId { get; set; }

        [Required(ErrorMessage = "Product name is required")]
        [StringLength(200, ErrorMessage = "Name cannot be longer than 200 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "At least one image is required")]
        public string Images { get; set; } // comma separated image urls

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(0, double.MaxValue, ErrorMessage = "Price must be greater than or equal to 0")]
        public double Price { get; set; }

        [Required(ErrorMessage = "Stock quantity is required")]
        [Range(0, int.MaxValue, ErrorMessage = "Stock quantity must be greater than or equal to 0")]
        public int StockQuantity { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Discounted price must be greater than or equal to 0")]
        public double DiscountedPrice { get; set; } = 0.0;

        public double Rating { get; set; } = 0.0;
        public double OrderCount { get; set; } = 0.0;
        public double Views { get; set; } = 0.0;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsEnabled { get; set; }
    }
}