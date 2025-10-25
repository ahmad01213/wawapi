using System;
using System.Collections.Generic;

namespace WawApi.ViewModels
{
    public class CategoryResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public int? ParentCategoryId { get; set; }
        public List<CategoryResponse> SubCategories { get; set; }
        public int ProductCount { get; set; }
    }

    public class CategoryWithProductsResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public List<ProductResponse> Products { get; set; }
    }

    public class ProductResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public double Price { get; set; }
        public double DiscountedPrice { get; set; }
        public double Rating { get; set; }
        public int OrderCount { get; set; }
    }
} 