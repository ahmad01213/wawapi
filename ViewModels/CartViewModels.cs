using System.Collections.Generic;
using wawapi.Models;

namespace WawApi.ViewModels
{
    public class AddToCartRequest
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public class UpdateCartRequest
    {
        public int CartItemId { get; set; }
        public int Quantity { get; set; }
    }

    public class CartItemResponse
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductImage { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
        public double TotalPrice { get; set; }
    }

    public class CartResponse
    {
        public List<CartItemResponse> Items { get; set; }
        public double TotalAmount { get; set; }
        public List<Product> RecommendedProducts { get; set; }
    }

    public class ProductRecommendationResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public double Price { get; set; }
        public double DiscountedPrice { get; set; }
        public double Rating { get; set; }
    }
} 