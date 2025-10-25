using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wawapi.Data;
using wawapi.Models;
using System.Diagnostics;

namespace wawapi.Controllers
{
    public class BrandController : Controller
    {
        private readonly AppDBcontext _context;
        private readonly IWebHostEnvironment _environment;
        private const int PageSize = 10;

        public BrandController(AppDBcontext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: Brand
        public async Task<IActionResult> Index(string searchString, int? page)
        {
            ViewBag.SearchString = searchString;
            ViewBag.CurrentPage = page ?? 1;

            var brands = _context.Brands.AsQueryable();

            // Apply search filter if searchString is not empty
            if (!string.IsNullOrEmpty(searchString))
            {
                brands = brands.Where(b => b.Name.Contains(searchString));
            }

            // Get total count for pagination
            var totalItems = await brands.CountAsync();
            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)PageSize);

            // Apply pagination
            var items = await brands
                .OrderByDescending(b => b.CreatedAt)
                .Skip(((page ?? 1) - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            return View(items);
        }

        // GET: Brand/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var brand = await _context.Brands
                .FirstOrDefaultAsync(m => m.Id == id);
            if (brand == null)
            {
                return NotFound();
            }

            return View(brand);
        }

        // GET: Brand/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Brand/Create
        [HttpPost]
        // [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromForm] Brand brand, [FromForm] IFormFile logoFile)
        {
            try
            {
             
                    // Handle logo upload
                    if (logoFile != null && logoFile.Length > 0)
                    {
                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(logoFile.FileName);
                        var filePath = Path.Combine(_environment.WebRootPath, "uploads", "brands", fileName);

                        // Ensure directory exists
                        Directory.CreateDirectory(Path.GetDirectoryName(filePath));

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await logoFile.CopyToAsync(stream);
                        }

                        brand.Lgo = $"/uploads/brands/{fileName}";
                    }
                    else
                    {
                        ModelState.AddModelError("Lgo", "Please upload a logo");
                        return View(brand);
                    }

                    brand.CreatedAt = DateTime.UtcNow;
                    _context.Add(brand);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error creating brand: {ex.Message}");
                ModelState.AddModelError("", "An error occurred while creating the brand. Please try again.");
            }

            return View(brand);
        }

        // GET: Brand/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var brand = await _context.Brands.FindAsync(id);
            if (brand == null)
            {
                return NotFound();
            }
            return View(brand);
        }

        // POST: Brand/Edit/5
        [HttpPost]
        // [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Brand brand, IFormFile logoFile)
        {
            if (id != brand.Id)
            {
                return NotFound();
            }

            try
            {
                
                    var existingBrand = await _context.Brands.FindAsync(id);
                    if (existingBrand == null)
                    {
                        return NotFound();
                    }

                    // Handle logo upload if new file is provided
                    if (logoFile != null && logoFile.Length > 0)
                    {
                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(logoFile.FileName);
                        var filePath = Path.Combine(_environment.WebRootPath, "uploads", "brands", fileName);

                        // Ensure directory exists
                        Directory.CreateDirectory(Path.GetDirectoryName(filePath));

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await logoFile.CopyToAsync(stream);
                        }

                        // Delete old logo if exists
                        if (!string.IsNullOrEmpty(existingBrand.Lgo))
                        {
                            var oldFilePath = Path.Combine(_environment.WebRootPath, existingBrand.Lgo.TrimStart('/'));
                            if (System.IO.File.Exists(oldFilePath))
                            {
                                System.IO.File.Delete(oldFilePath);
                            }
                        }

                        existingBrand.Lgo = $"/uploads/brands/{fileName}";
                    }

                    existingBrand.Name = brand.Name;
                    _context.Update(existingBrand);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error updating brand: {ex.Message}");
                ModelState.AddModelError("", "An error occurred while updating the brand. Please try again.");
            }

            return View(brand);
        }

        // GET: Brand/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var brand = await _context.Brands
                .FirstOrDefaultAsync(m => m.Id == id);
            if (brand == null)
            {
                return NotFound();
            }

            return View(brand);
        }

        // POST: Brand/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var brand = await _context.Brands.FindAsync(id);
                if (brand != null)
                {
                    // Delete logo file if exists
                    if (!string.IsNullOrEmpty(brand.Lgo))
                    {
                        var filePath = Path.Combine(_environment.WebRootPath, brand.Lgo.TrimStart('/'));
                        if (System.IO.File.Exists(filePath))
                        {
                            System.IO.File.Delete(filePath);
                        }
                    }

                    _context.Brands.Remove(brand);
                    await _context.SaveChangesAsync();
                }
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error deleting brand: {ex.Message}");
                return View("Error");
            }
        }

        private bool BrandExists(int id)
        {
            return _context.Brands.Any(e => e.Id == id);
        }
    }
} 