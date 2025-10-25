using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wawapi.Data;
using wawapi.Models;
using System.Diagnostics;
using wawapi.Serveries.UserService;
using wawapi.ViewModels;

namespace wawapi.Controllers
{
    public class CustomerController : Controller
    {
        private readonly AppDBcontext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly IUserService _userService;
        private const int PageSize = 10;

        public CustomerController(AppDBcontext context, IWebHostEnvironment environment, IUserService userService)
        {
            _context = context;
            _environment = environment;
            _userService = userService;
        }

        // GET: Customer
        public async Task<IActionResult> Index(int page = 1, string search = "")
        {
            var searchParams = new UserSearchParams
            {
                PageNumber = page,
                PageSize = PageSize,
                Search = search
            };

            var (users, totalCount) = await _userService.GetUsers(searchParams);
            return View((users, totalCount));
        }

        // GET: Customer/Details/5
        public async Task<IActionResult> Details(string? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _userService.GetUser(id);
            if (customer == null || customer.Role != "customer")
            {
                return NotFound();
            }

            return View(customer);
        }

        // GET: Customer/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Customer/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromForm] UserForRegister userForRegister, IFormFile profileImage)
        {
            // if (!ModelState.IsValid)
            // {
            //     return View(userForRegister);
            // }

            try
            {
                // Set role to customer
                userForRegister.Role = "customer";

                // Handle profile image upload
                if (profileImage != null)
                {
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "profiles");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    var uniqueFileName = Guid.NewGuid().ToString() + "_" + profileImage.FileName;
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await profileImage.CopyToAsync(fileStream);
                    }

                    userForRegister.ProfileImage = "/uploads/profiles/" + uniqueFileName;
                }

                // Register the user
                var result = await _userService.Register(userForRegister);
                
                return RedirectToAction(nameof(Index));

            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "حدث خطأ أثناء إضافة العميل: " + ex.Message);
            }

            return View(userForRegister);
        }

        // GET: Customer/Edit/5
        public async Task<IActionResult> Edit(string? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.Users.FindAsync(id);
            if (customer == null || customer.Role != "customer")
            {
                return NotFound();
            }
            return View(customer);
        }

        // POST: Customer/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(string id, User customer, IFormFile profileImage)
        {
            if (id != customer.Id)
            {
                return NotFound();
            }

            try
            {
                var existingCustomer = await _context.Users.FindAsync(id);
                if (existingCustomer == null || existingCustomer.Role != "customer")
                {
                    return NotFound();
                }

                // Handle image upload if new file is provided
                if (profileImage != null && profileImage.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(profileImage.FileName);
                    var filePath = Path.Combine(_environment.WebRootPath, "uploads", "customers", fileName);

                    // Ensure directory exists
                    Directory.CreateDirectory(Path.GetDirectoryName(filePath));

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await profileImage.CopyToAsync(stream);
                    }

                    // Delete old image if exists
                    if (!string.IsNullOrEmpty(existingCustomer.ProfileImage))
                    {
                        var oldFilePath = Path.Combine(_environment.WebRootPath, existingCustomer.ProfileImage.TrimStart('/'));
                        if (System.IO.File.Exists(oldFilePath))
                        {
                            System.IO.File.Delete(oldFilePath);
                        }
                    }

                    existingCustomer.ProfileImage = $"/uploads/customers/{fileName}";
                }

                existingCustomer.FullName = customer.FullName;
                existingCustomer.Email = customer.Email;
                existingCustomer.PhoneNumber = customer.PhoneNumber;
                existingCustomer.City = customer.City;
                existingCustomer.Status = customer.Status;

                _context.Update(existingCustomer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error updating customer: {ex.Message}");
                ModelState.AddModelError("", "An error occurred while updating the customer. Please try again.");
            }

            return View(customer);
        }

        // GET: Customer/Delete/5
        public async Task<IActionResult> Delete(string? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _userService.GetUser(id);
            if (customer == null || customer.Role != "customer")
            {
                return NotFound();
            }

            return View(customer);
        }

        // POST: Customer/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var result = await _userService.DeleteUser(id);
            if (result)
            {
                TempData["SuccessMessage"] = "تم حذف العميل بنجاح";
                return RedirectToAction(nameof(Index));
            }
            
            return NotFound();
        }

        private bool CustomerExists(string id)
        {
            return _context.Users.Any(e => e.Id == id && e.Role == "customer");
        }
    }
} 