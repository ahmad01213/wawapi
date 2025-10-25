using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wawapi.Data;
using wawapi.Models;
using WawApi.ViewModels;

namespace wawapi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDBcontext _context;

        public CategoriesController(AppDBcontext context)
        {
            _context = context;
        }

        private string GetFirstImage(string images)
        {
            if (string.IsNullOrEmpty(images))
                return null;
            var imageArray = images.Split(',');
            return imageArray.Length > 0 ? imageArray[0] : null;
        }

        [HttpGet]
        public async Task<ActionResult<List<CategoryResponse>>> GetCategories()
        {
            // Get all categories
            var categories = await _context.Categories.ToListAsync();
            
            // Get product counts for each category
            var productCounts = await _context.Products
                .GroupBy(p => p.CategoryId)
                .Select(g => new { CategoryId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.CategoryId, x => x.Count);

            // Build category hierarchy
            var categoryResponses = categories
                .Where(c => c.ParentCategoryId == null)
                .Select(c => new CategoryResponse
                {
                    Id = c.Id,
                    Name = c.Name,
                    Image = c.Image,
                    ParentCategoryId = c.ParentCategoryId,
                    SubCategories = GetSubCategories(categories, c.Id, productCounts),
                    ProductCount = productCounts.ContainsKey(c.Id) ? productCounts[c.Id] : 0
                })
                .ToList();

            return Ok(categoryResponses);
        }

        private List<CategoryResponse> GetSubCategories(List<Category> allCategories, int parentId, Dictionary<int, int> productCounts)
        {
            return allCategories
                .Where(c => c.ParentCategoryId == parentId)
                .Select(c => new CategoryResponse
                {
                    Id = c.Id,
                    Name = c.Name,
                    Image = c.Image,
                    ParentCategoryId = c.ParentCategoryId,
                    SubCategories = GetSubCategories(allCategories, c.Id, productCounts),
                    ProductCount = productCounts.ContainsKey(c.Id) ? productCounts[c.Id] : 0
                })
                .ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryResponse>> GetCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                return NotFound("Category not found");

            var productCount = await _context.Products.CountAsync(p => p.CategoryId == id);

            // Get subcategories if any
            var subcategories = await _context.Categories
                .Where(c => c.ParentCategoryId == id)
                .Select(c => new CategoryResponse
                {
                    Id = c.Id,
                    Name = c.Name,
                    Image = c.Image,
                    ParentCategoryId = c.ParentCategoryId,
                    ProductCount = _context.Products.Count(p => p.CategoryId == c.Id)
                })
                .ToListAsync();

            return Ok(new CategoryResponse
            {
                Id = category.Id,
                Name = category.Name,
                Image = category.Image,
                ParentCategoryId = category.ParentCategoryId,
                SubCategories = subcategories,
                ProductCount = productCount
            });
        }

        [HttpGet("search")]
        public async Task<ActionResult<List<CategoryResponse>>> SearchCategories([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return BadRequest("Search query is required");

            var categories = await _context.Categories
                .Where(c => c.Name.Contains(query))
                .Select(c => new CategoryResponse
                {
                    Id = c.Id,
                    Name = c.Name,
                    Image = c.Image,
                    ParentCategoryId = c.ParentCategoryId,
                    ProductCount = _context.Products.Count(p => p.CategoryId == c.Id)
                })
                .ToListAsync();

            return Ok(categories);
        }

        [HttpGet("featured")]
        public async Task<ActionResult<List<CategoryResponse>>> GetFeaturedCategories()
        {
            // Get top 5 categories with most products
            var categories = await _context.Categories
                .OrderByDescending(c => _context.Products.Count(p => p.CategoryId == c.Id))
                .Take(5)
                .Select(c => new CategoryResponse
                {
                    Id = c.Id,
                    Name = c.Name,
                    Image = c.Image,
                    ParentCategoryId = c.ParentCategoryId,
                    ProductCount = _context.Products.Count(p => p.CategoryId == c.Id)
                })
                .ToListAsync();

            return Ok(categories);
        }
    }
}