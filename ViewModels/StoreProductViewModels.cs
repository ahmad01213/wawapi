using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

namespace WawApi.ViewModels
{
    public class GetProductsRequest
    {
        public string? Search { get; set; }
        public bool? IsEnabled { get; set; }
        public double? MinPrice { get; set; }
        public double? MaxPrice { get; set; }
        public string SortBy { get; set; } = "date_desc"; // date_desc, price_asc, price_desc, name_asc, name_desc
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class StoreProductsPageResponse
    {
        public List<StoreProductResponse> Products { get; set; }
        public int TotalProducts { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }

    public class StoreProductResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public double DiscountedPrice { get; set; }
        public string Images { get; set; }
        public int StockQuantity { get; set; }
        public bool IsEnabled { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class AddProductRequest
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public int CategoryId { get; set; }
        public int BrandId { get; set; }
        public double DiscountedPrice { get; set; }
        public string Images { get; set; }
        public int StockQuantity { get; set; }
    }

    public class UpdateProductRequest
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public double DiscountedPrice { get; set; }
        public string Images { get; set; }
        public int StockQuantity { get; set; }
    }

    public class UploadProductImagesRequest
    {
        public List<IFormFile> Images { get; set; }
    }

    public class UploadProductImagesResponse
    {
        public string ImagesUrls { get; set; }
    }
} 