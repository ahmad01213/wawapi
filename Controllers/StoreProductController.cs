using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wawapi.Data;
using WawApi.ViewModels;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using System.IO;
using wawapi.Models;

namespace WawApi.Controllers
{
    [ApiController]
    [Route("api/store/products")]
    [Authorize(Roles = "store")]
    public class StoreProductController : ControllerBase
    {
        private readonly AppDBcontext _context;
        private readonly IWebHostEnvironment _environment;

        public StoreProductController(AppDBcontext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        private string GetStoreId()
        {
            var storeIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (storeIdClaim == null)
                throw new UnauthorizedAccessException("Store ID not found in token");
            return storeIdClaim.Value;
        }

        [HttpGet]
        public async Task<ActionResult<StoreProductsPageResponse>> GetProducts([FromQuery] GetProductsRequest request)
        {
            var storeId = GetStoreId();

            var query = _context.Products.Where(p => p.SellerId == storeId);

            // Apply filters
            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                query = query.Where(p => p.Name.Contains(request.Search) || 
                                       p.Description.Contains(request.Search));
            }

            if (request.IsEnabled.HasValue)
            {
                query = query.Where(p => p.IsEnabled == request.IsEnabled.Value);
            }

            if (request.MinPrice.HasValue)
            {
                query = query.Where(p => p.Price >= request.MinPrice.Value);
            }

            if (request.MaxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= request.MaxPrice.Value);
            }

            // Apply sorting
            query = request.SortBy?.ToLower() switch
            {
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                "name_asc" => query.OrderBy(p => p.Name),
                "name_desc" => query.OrderByDescending(p => p.Name),
                _ => query.OrderByDescending(p => p.CreatedAt)
            };

            var totalProducts = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalProducts / (double)request.PageSize);

            var products = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(p => new StoreProductResponse
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    DiscountedPrice = p.DiscountedPrice,
                    Images = p.Images,
                    StockQuantity = p.StockQuantity,
                    IsEnabled = p.IsEnabled,
                    CreatedAt = p.CreatedAt
                })
                .ToListAsync();

            return Ok(new StoreProductsPageResponse
            {
                Products = products,
                TotalProducts = totalProducts,
                CurrentPage = request.Page,
                TotalPages = totalPages
            });
        }

        [HttpPost]
        public async Task<ActionResult<StoreProductResponse>> AddProduct([FromForm] AddProductRequest request)
        {
            var storeId = GetStoreId();

            var product = new Product
            {
                SellerId = storeId,
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                DiscountedPrice = request.DiscountedPrice,
                Images = request.Images,
                StockQuantity = request.StockQuantity,
                CategoryId = request.CategoryId,
                BrandId = request.BrandId,
                IsEnabled = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return Ok(new StoreProductResponse
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                DiscountedPrice = product.DiscountedPrice,
                Images = product.Images,
                StockQuantity = product.StockQuantity,
                IsEnabled = product.IsEnabled,
                CreatedAt = product.CreatedAt
            });
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<StoreProductResponse>> UpdateProduct(int id, [FromForm] UpdateProductRequest request)
        {
            var storeId = GetStoreId();

            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id && p.SellerId == storeId);

            if (product == null)
                return NotFound("Product not found or doesn't belong to this store");

            product.Name = request.Name;
            product.Description = request.Description;
            product.Price = request.Price;
            product.DiscountedPrice = request.DiscountedPrice;
            product.Images = request.Images;
            product.StockQuantity = request.StockQuantity;

            await _context.SaveChangesAsync();

            return Ok(new StoreProductResponse
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                DiscountedPrice = product.DiscountedPrice,
                Images = product.Images,
                StockQuantity = product.StockQuantity,
                IsEnabled = product.IsEnabled,
                CreatedAt = product.CreatedAt
            });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteProduct(int id)
        {
            var storeId = GetStoreId();

            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id && p.SellerId == storeId);

            if (product == null)
                return NotFound("Product not found or doesn't belong to this store");

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return Ok(new { status = true, message = "Product deleted successfully" });
        }

        [HttpPatch("{id}/toggle")]
        public async Task<ActionResult<StoreProductResponse>> ToggleProduct(int id)
        {
            var storeId = GetStoreId();

            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id && p.SellerId == storeId);

            if (product == null)
                return NotFound("Product not found or doesn't belong to this store");

            product.IsEnabled = !product.IsEnabled;
            await _context.SaveChangesAsync();

            return Ok(new StoreProductResponse
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                DiscountedPrice = product.DiscountedPrice,
                Images = product.Images,
                StockQuantity = product.StockQuantity,
                IsEnabled = product.IsEnabled,
                CreatedAt = product.CreatedAt
            });
        }

        [HttpPost("upload-images")]
        public async Task<ActionResult<UploadProductImagesResponse>> UploadImages([FromForm] UploadProductImagesRequest request)
        {
            if (request.Images == null || !request.Images.Any())
                return BadRequest("No images provided");

            var storeId = GetStoreId();
            var uploadDirectory = Path.Combine(_environment.WebRootPath, "uploads", "products", storeId);
            Directory.CreateDirectory(uploadDirectory); // Create directory if it doesn't exist

            var imageUrls = new List<string>();

            foreach (var image in request.Images)
            {
                if (image.Length > 0)
                {
                    // Generate unique filename
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
                    var filePath = Path.Combine(uploadDirectory, fileName);

                    // Save file
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await image.CopyToAsync(stream);
                    }

                    // Generate URL
                    var imageUrl = $"/uploads/products/{storeId}/{fileName}";
                    imageUrls.Add(imageUrl);
                }
            }

            return Ok(new UploadProductImagesResponse
            {
                ImagesUrls = string.Join(",", imageUrls)
            });
        }
    }
} 