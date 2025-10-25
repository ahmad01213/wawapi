using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wawapi.Data;


namespace wawapi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HomeController : ControllerBase
{
    private readonly AppDBcontext _context;

    public HomeController(AppDBcontext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult> GetHomeData()
    {
        try
        {
            var banners = await _context.Banners
                .Select(b => new { b.Id, b.Image, b.Link, b.CreatedAt })
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

            var brands = await _context.Brands
                .Select(b => new { b.Id, b.Name, b.Lgo, b.CreatedAt })
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

            var parentCategories = await _context.Categories
                .Where(c => c.ParentCategoryId == null)
                .Select(c => new { c.Id, c.Name, c.Image, c.CreatedAt })
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            var subCategories = await _context.Categories
                .Select(c => new { c.Id, c.Name, c.Image, c.ParentCategoryId, c.CreatedAt })
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            var categories = parentCategories.Select(pc => new 
            {
                Id = pc.Id,
                Name = pc.Name,
                Image = pc.Image,
                CreatedAt = pc.CreatedAt,
                SubCategories = subCategories.Where(sc => sc.ParentCategoryId == pc.Id).ToList()
            }).ToList();

            var mostOrderedProducts = await _context.Products
                .Select(p => new { p.Id, p.Name, p.Images, p.Description, p.Price, p.DiscountedPrice,p.StockQuantity, p.Rating, p.OrderCount, p.Views })
                .OrderByDescending(p => p.OrderCount)
                .Take(10)
                .ToListAsync();

            var topDiscountedProducts = await _context.Products
                .Where(p => p.DiscountedPrice != null && p.DiscountedPrice < p.Price)
                .Select(p => new { p.Id, p.Name, p.Images, p.Description, p.Price, p.DiscountedPrice, p.StockQuantity, p.Rating, p.OrderCount, p.Views })
                .OrderByDescending(p => p.Price - p.DiscountedPrice)
                .Take(10)
                .ToListAsync();

            var topRatedProducts = await _context.Products
                .Select(p => new { p.Id, p.Name, p.Images, p.Description, p.Price, p.StockQuantity, p.DiscountedPrice, p.Rating, p.OrderCount, p.Views })
                .OrderByDescending(p => p.Rating)
                .Take(10)
                .ToListAsync();

            var mostViewedProducts = await _context.Products
                .Select(p => new { p.Id, p.Name, p.Images, p.Description, p.Price,p.StockQuantity,  p.DiscountedPrice, p.Rating, p.OrderCount, p.Views })
                .OrderByDescending(p => p.Views)
                .Take(10)
                .ToListAsync();

            var homeData = new
            {
                banners = banners,
                brands = brands,
                categories = subCategories,
                mostOrderedProducts = mostOrderedProducts,
                topDiscountedProducts = topDiscountedProducts,
                topRatedProducts = topRatedProducts,
                mostViewedProducts = mostViewedProducts
            };

            return Ok(homeData);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while fetching home page data", error = ex.Message });
        }
    }
}
