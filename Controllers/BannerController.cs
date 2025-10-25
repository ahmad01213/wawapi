using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wawapi.Data;
using wawapi.Models;
using System.Diagnostics;

namespace wawapi.Controllers
{
    public class BannerController : Controller
    {
        private readonly AppDBcontext _context;
        private readonly IWebHostEnvironment _environment;
        private const int PageSize = 10;

        public BannerController(AppDBcontext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: Banner
        public async Task<IActionResult> Index(string searchString, int? page)
        {
            ViewBag.SearchString = searchString;
            ViewBag.CurrentPage = page ?? 1;

            var banners = _context.Banners.AsQueryable();

            // Apply search filter if searchString is not empty
            if (!string.IsNullOrEmpty(searchString))
            {
                banners = banners.Where(b => b.Link.Contains(searchString));
            }

            // Get total count for pagination
            var totalItems = await banners.CountAsync();
            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)PageSize);

            // Apply pagination
            var items = await banners
                .OrderByDescending(b => b.CreatedAt)
                .Skip(((page ?? 1) - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            return View(items);
        }

        // GET: Banner/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var banner = await _context.Banners
                .FirstOrDefaultAsync(m => m.Id == id);
            if (banner == null)
            {
                return NotFound();
            }

            return View(banner);
        }

        // GET: Banner/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Banner/Create
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] Banner banner, [FromForm] IFormFile imageFile)
        {
            try
            {
              
                    // Handle image upload
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                        var filePath = Path.Combine(_environment.WebRootPath, "uploads", "banners", fileName);

                        // Ensure directory exists
                        Directory.CreateDirectory(Path.GetDirectoryName(filePath));

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await imageFile.CopyToAsync(stream);
                        }

                        banner.Image = $"/uploads/banners/{fileName}";
                    }
                    else
                    {
                        ModelState.AddModelError("Image", "Please upload an image");
                        return View(banner);
                    }

                    banner.CreatedAt = DateTime.UtcNow;
                    _context.Add(banner);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            
            catch (Exception ex)
            {
                Debug.WriteLine($"Error creating banner: {ex.Message}");
                ModelState.AddModelError("", "An error occurred while creating the banner. Please try again.");
            }

            return View(banner);
        }

        // GET: Banner/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var banner = await _context.Banners.FindAsync(id);
            if (banner == null)
            {
                return NotFound();
            }
            return View(banner);
        }

        // POST: Banner/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Banner banner, IFormFile imageFile)
        {
            if (id != banner.Id)
            {
                return NotFound();
            }

            try
            {
             
                    var existingBanner = await _context.Banners.FindAsync(id);
                    if (existingBanner == null)
                    {
                        return NotFound();
                    }

                    // Handle image upload if new file is provided
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                        var filePath = Path.Combine(_environment.WebRootPath, "uploads", "banners", fileName);

                        // Ensure directory exists
                        Directory.CreateDirectory(Path.GetDirectoryName(filePath));

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await imageFile.CopyToAsync(stream);
                        }

                        // Delete old image if exists
                        if (!string.IsNullOrEmpty(existingBanner.Image))
                        {
                            var oldFilePath = Path.Combine(_environment.WebRootPath, existingBanner.Image.TrimStart('/'));
                            if (System.IO.File.Exists(oldFilePath))
                            {
                                System.IO.File.Delete(oldFilePath);
                            }
                        }

                        existingBanner.Image = $"/uploads/banners/{fileName}";
                    }

                    existingBanner.Link = banner.Link;
                    _context.Update(existingBanner);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error updating banner: {ex.Message}");
                ModelState.AddModelError("", "An error occurred while updating the banner. Please try again.");
            }

            return View(banner);
        }

        // GET: Banner/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var banner = await _context.Banners
                .FirstOrDefaultAsync(m => m.Id == id);
            if (banner == null)
            {
                return NotFound();
            }

            return View(banner);
        }

        // POST: Banner/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var banner = await _context.Banners.FindAsync(id);
                if (banner != null)
                {
                    // Delete image file if exists
                    if (!string.IsNullOrEmpty(banner.Image))
                    {
                        var filePath = Path.Combine(_environment.WebRootPath, banner.Image.TrimStart('/'));
                        if (System.IO.File.Exists(filePath))
                        {
                            System.IO.File.Delete(filePath);
                        }
                    }

                    _context.Banners.Remove(banner);
                    await _context.SaveChangesAsync();
                }
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error deleting banner: {ex.Message}");
                return View("Error");
            }
        }

        private bool BannerExists(int id)
        {
            return _context.Banners.Any(e => e.Id == id);
        }
    }
} 