using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wawapi.Data;
using wawapi.Models;
using System.Diagnostics;
using System.Text.Json;

namespace wawapi.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDBcontext _context;
        private readonly IWebHostEnvironment _environment;
        private const int PageSize = 10;

        public ProductController(AppDBcontext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: Product
        public async Task<IActionResult> Index(string searchString, string sortOrder, bool? isEnabled, int page = 1)
        {
            var products = _context.Products.AsQueryable();

            // Apply search
            if (!string.IsNullOrEmpty(searchString))
            {
                products = products.Where(p => 
                    p.Name.Contains(searchString) || 
                    p.Description.Contains(searchString));
            }

            // Apply filters
            if (isEnabled.HasValue)
            {
                products = products.Where(p => p.IsEnabled == isEnabled.Value);
            }

            // Apply sorting
            ViewBag.CurrentSort = sortOrder;
            ViewBag.NameSort = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewBag.PriceSort = sortOrder == "price" ? "price_desc" : "price";
            ViewBag.DateSort = sortOrder == "date" ? "date_desc" : "date";

            products = sortOrder switch
            {
                "name_desc" => products.OrderByDescending(p => p.Name),
                "price" => products.OrderBy(p => p.Price),
                "price_desc" => products.OrderByDescending(p => p.Price),
                "date" => products.OrderBy(p => p.CreatedAt),
                "date_desc" => products.OrderByDescending(p => p.CreatedAt),
                _ => products.OrderBy(p => p.Name),
            };

            // Get total count for pagination
            var totalProducts = await products.CountAsync();
            var totalPages = (int)Math.Ceiling(totalProducts / (double)PageSize);

            // Apply pagination
            var paginatedProducts = await products
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            // Set ViewBag properties
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalItems = totalProducts;
            ViewBag.PageSize = PageSize;
            ViewBag.SearchString = searchString;
            ViewBag.IsEnabled = isEnabled;

            return View(paginatedProducts);
        }

        // GET: Product/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(m => m.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: Product/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromForm] Product product, [FromForm] List<IFormFile> imageFiles)
        {
            // Log the incoming data
            Debug.WriteLine($"Product data: {JsonSerializer.Serialize(product)}");
            Debug.WriteLine($"Image files count: {imageFiles?.Count ?? 0}");

            // Validate required fields
            if (string.IsNullOrWhiteSpace(product.Name))
            {
                ModelState.AddModelError("Name", "Product name is required");
            }
            if (string.IsNullOrWhiteSpace(product.Description))
            {
                ModelState.AddModelError("Description", "Product description is required");
            }
            if (product.Price <= 0)
            {
                ModelState.AddModelError("Price", "Price must be greater than 0");
            }
            if (product.StockQuantity < 0)
            {
                ModelState.AddModelError("StockQuantity", "Stock quantity cannot be negative");
            }

            if (!ModelState.IsValid)
            {
                // Log validation errors
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Debug.WriteLine($"Validation error: {error.ErrorMessage}");
                }
                return View(product);
            }

            // Set default values for required fields
            product.SellerId = "1"; // TODO: Get from authenticated user
            product.CategoryId = 1; // TODO: Get from form
            product.CreatedAt = DateTime.UtcNow;
            product.Rating = 0;
            product.OrderCount = 0;
            product.Views = 0;

            // Handle image uploads
            if (imageFiles != null && imageFiles.Count > 0)
            {
                var imageUrls = new List<string>();
                foreach (var file in imageFiles)
                {
                    if (file.Length > 0)
                    {
                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                        var filePath = Path.Combine(_environment.WebRootPath, "uploads", "products", fileName);

                        // Ensure directory exists
                        Directory.CreateDirectory(Path.GetDirectoryName(filePath));

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        imageUrls.Add($"/uploads/products/{fileName}");
                        Debug.WriteLine($"Successfully saved image: {fileName}");
                    }
                }
                product.Images = string.Join(",", imageUrls);
            }
            else
            {
                ModelState.AddModelError("Images", "Please upload at least one image");
                return View(product);
            }

            try
            {
                _context.Add(product);
                await _context.SaveChangesAsync();
                Debug.WriteLine("Product saved successfully");
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Database error: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Debug.WriteLine($"Inner exception: {ex.InnerException.Message}");
                }
                ModelState.AddModelError("", "Error saving to database. Please try again.");
                return View(product);
            }
        }

        // GET: Product/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        // POST: Product/Edit/5
        [HttpPost]
        // [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product, List<IFormFile> imageFiles)
        {
            try
            {
                if (id != product.Id)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    var existingProduct = await _context.Products.FindAsync(id);
                    if (existingProduct == null)
                    {
                        return NotFound();
                    }

                    // Update properties
                    existingProduct.Name = product.Name;
                    existingProduct.Description = product.Description;
                    existingProduct.Price = product.Price;
                    existingProduct.StockQuantity = product.StockQuantity;
                    existingProduct.DiscountedPrice = product.DiscountedPrice;
                    existingProduct.IsEnabled = product.IsEnabled;

                    // Handle new image uploads
                    if (imageFiles != null && imageFiles.Count > 0)
                    {
                        var imageUrls = new List<string>();
                        
                        // Keep existing images
                        if (!string.IsNullOrEmpty(existingProduct.Images))
                        {
                            imageUrls.AddRange(existingProduct.Images.Split(','));
                        }

                        // Add new images
                        foreach (var file in imageFiles)
                        {
                            if (file.Length > 0)
                            {
                                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                                var filePath = Path.Combine(_environment.WebRootPath, "uploads", "products", fileName);

                                // Ensure directory exists
                                Directory.CreateDirectory(Path.GetDirectoryName(filePath));

                                using (var stream = new FileStream(filePath, FileMode.Create))
                                {
                                    await file.CopyToAsync(stream);
                                }

                                imageUrls.Add($"/uploads/products/{fileName}");
                            }
                        }

                        existingProduct.Images = string.Join(",", imageUrls);
                    }

                    _context.Update(existingProduct);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception ex)
            {
                // Log the exception
                Debug.WriteLine($"Error updating product: {ex.Message}");
                ModelState.AddModelError("", "An error occurred while updating the product. Please try again.");
            }

            // If we got this far, something failed, redisplay form
            return View(product);
        }

        // GET: Product/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Product/Delete/5
        [HttpPost, ActionName("Delete")]
        // [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var product = await _context.Products.FindAsync(id);
                if (product != null)
                {
                    // Delete associated images
                    if (!string.IsNullOrEmpty(product.Images))
                    {
                        foreach (var imageUrl in product.Images.Split(','))
                        {
                            var filePath = Path.Combine(_environment.WebRootPath, imageUrl.TrimStart('/'));
                            if (System.IO.File.Exists(filePath))
                            {
                                System.IO.File.Delete(filePath);
                            }
                        }
                    }

                    _context.Products.Remove(product);
                    await _context.SaveChangesAsync();
                }
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // Log the exception
                Debug.WriteLine($"Error deleting product: {ex.Message}");
                return View("Error");
            }
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }
    }
} 