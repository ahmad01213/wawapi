using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using wawapi.Data;
using wawapi.Models;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDBcontext _context;

    public ProductsController(AppDBcontext context)
    {
        _context = context;
    }
    
    [HttpGet("{productId}/all-related")]
    public async Task<ActionResult<Dictionary<string, List<Product>>>> GetAllRelatedProducts(int productId)
    {
        // Fetch the current product to base the related products on
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == productId);
        if (product == null)
        {
            return NotFound("Product not found.");
        }

        // Example logic to find related products (this should be customized)
        var topRated =await _context.Products.Where(p => p.Rating >= 4.0).ToListAsync();
        var mostViewed = await _context.Products.OrderByDescending(p => p.Views).Take(5).ToListAsync();
        var mostOrdered = await _context.Products.OrderByDescending(p => p.OrderCount).Take(5).ToListAsync();

        return Ok(new Dictionary<string, List<Product>>
        {
            { "topRated", topRated },
            { "mostViewed", mostViewed },
            { "mostOrdered", mostOrdered }
        });
    }
    

    // GET: api/Products/search?query=laptop&category=5&brand=3&minPrice=500&maxPrice=2000&sortBy=price&sortDirection=asc&page=1&pageSize=20
    [HttpGet("search")]
    public async Task<ActionResult<PagedResult<Product>>> SearchProducts(
        string? query = "",
        int? categoryId = null,
        int? brandId = null,
        double? minPrice = null,
        double? maxPrice = null,
        string? sortBy = "CreatedAt",
        string? sortDirection = "desc",
        int page = 1,
        int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100; // Limit max page size

        // Start with all products
        IQueryable<Product> productsQuery = _context.Products.AsQueryable();

        // Apply filters
        if (!string.IsNullOrWhiteSpace(query))
        {
            query = query.Trim().ToLower();
            productsQuery = productsQuery.Where(p => 
                p.Name.ToLower().Contains(query) || 
                p.Description.ToLower().Contains(query));
        }

        if (categoryId.HasValue)
        {
            productsQuery = productsQuery.Where(p => p.CategoryId == categoryId);
        }

        if (brandId.HasValue)
        {
            productsQuery = productsQuery.Where(p => p.BrandId == brandId);
        }

        if (minPrice.HasValue)
        {
            productsQuery = productsQuery.Where(p => p.DiscountedPrice > 0 
                ? p.DiscountedPrice >= minPrice.Value
                : p.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            productsQuery = productsQuery.Where(p => p.DiscountedPrice > 0 
                ? p.DiscountedPrice <= maxPrice.Value
                : p.Price <= maxPrice.Value);
        }

        // Apply sorting
        productsQuery = ApplySorting(productsQuery, sortBy, sortDirection);

        // Calculate total before pagination
        var totalItems = await productsQuery.CountAsync();

        // Apply pagination
        var products = await productsQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        // Increment view count for returned products
        foreach (var product in products)
        {
            product.Views += 1;
        }
        await _context.SaveChangesAsync();

        var result = new PagedResult<Product>
        {
            Items = products,
            Page = page,
            PageSize = pageSize,
            TotalItems = totalItems,
            TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize)
        };

        return Ok(result);
    }

    [HttpGet("trending")]
    public async Task<ActionResult<List<Product>>> GetTrendingProducts(int count = 10)
    {
        if (count < 1) count = 10;
        if (count > 50) count = 50;

        var products = await _context.Products
            .OrderByDescending(p => p.Views)
            .ThenByDescending(p => p.OrderCount)
            .Take(count)
            .ToListAsync();

        return Ok(products);
    }

    [HttpGet("bestsellers")]
    public async Task<ActionResult<List<Product>>> GetBestSellers(int count = 10)
    {
        if (count < 1) count = 10;
        if (count > 50) count = 50;

        var products = await _context.Products
            .OrderByDescending(p => p.OrderCount)
            .Take(count)
            .ToListAsync();

        return Ok(products);
    }

    [HttpGet("newest")]
    public async Task<ActionResult<List<Product>>> GetNewestProducts(int count = 10)
    {
        if (count < 1) count = 10;
        if (count > 50) count = 50;

        var products = await _context.Products
            .OrderByDescending(p => p.CreatedAt)
            .Take(count)
            .ToListAsync();

        return Ok(products);
    }

    private IQueryable<Product> ApplySorting(IQueryable<Product> query, string sortBy, string sortDirection)
    {
        // Default sort direction
        bool isAscending = string.Equals(sortDirection, "asc", StringComparison.OrdinalIgnoreCase);

        // Apply sorting based on property name
        switch (sortBy.ToLower())
        {
            case "price":
                return isAscending 
                    ? query.OrderBy(p => p.DiscountedPrice > 0 ? p.DiscountedPrice : p.Price)
                    : query.OrderByDescending(p => p.DiscountedPrice > 0 ? p.DiscountedPrice : p.Price);
            case "name":
                return isAscending 
                    ? query.OrderBy(p => p.Name)
                    : query.OrderByDescending(p => p.Name);
            case "rating":
                return isAscending 
                    ? query.OrderBy(p => p.Rating)
                    : query.OrderByDescending(p => p.Rating);
            case "popularity":
                return isAscending 
                    ? query.OrderBy(p => p.Views)
                    : query.OrderByDescending(p => p.Views);
            case "bestselling":
                return isAscending 
                    ? query.OrderBy(p => p.OrderCount)
                    : query.OrderByDescending(p => p.OrderCount);
            case "createdat":
            default:
                return isAscending 
                    ? query.OrderBy(p => p.CreatedAt)
                    : query.OrderByDescending(p => p.CreatedAt);
        }
    }
}

// Paged result model for returning paginated data
public class PagedResult<T>
{
    public List<T> Items { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalItems { get; set; }
    public int TotalPages { get; set; }
}