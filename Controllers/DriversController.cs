using Microsoft.AspNetCore.Mvc;
using wawapi.Serveries.UserService;
using wawapi.ViewModels;

namespace wawapi.Controllers
{
    public class DriversController : Controller
    {
        private readonly IUserService _userService;
        private readonly IWebHostEnvironment _environment;

        public DriversController(IUserService userService, IWebHostEnvironment environment)
        {
            _userService = userService;
            _environment = environment;
        }

        // GET: Drivers
        public async Task<IActionResult> Index()
        {
            var drivers = await _userService.GetUsersByRole("driver");
            return View(drivers);
        }

        // GET: Drivers/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Drivers/Create
        [HttpPost]
        // [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserForRegister model, IFormFile ProfileImage)
        {
          
                // Handle profile image upload
                if (ProfileImage != null && ProfileImage.Length > 0)
                {
                    model.ProfileImage = await SaveFile(ProfileImage);
                }

                var result = await _userService.Register(model);
                return RedirectToAction(nameof(Index));

            
            return View(model);
        }

        // GET: Drivers/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            var driver = await _userService.GetUserById(id);
            if (driver == null)
            {
                return NotFound();
            }

            UserForUpdate model = new UserForUpdate
            {
                FullName = driver.FullName,
                Email = driver.Email,
                ProfileImage = driver.ProfileImage,
                City = driver.City,
                UserId = driver.Id,

            };

            return View(model);
        }

        // POST: Drivers/Edit/5
        [HttpPost]
        // [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, UserForUpdate model, IFormFile ProfileImage)
        {
            if (ModelState.IsValid)
            {
                // Handle profile image upload
                if (ProfileImage != null && ProfileImage.Length > 0)
                {
                    model.ProfileImage = await SaveFile(ProfileImage);
                }

                var result = await _userService.UpdateUser(model);
                return RedirectToAction(nameof(Index));

            }
            return View(model);
        }

        // GET: Drivers/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            var driver = await _userService.GetUserById(id);
            if (driver == null)
            {
                return NotFound();
            }
            return View(driver);
        }

        // POST: Drivers/Delete/5
        [HttpPost, ActionName("Delete")]
        // [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var result = await _userService.DeleteUser(id);
            return RedirectToAction(nameof(Index));

        }

        // GET: Drivers/Details/5
        public async Task<IActionResult> Details(string id)
        {
            var driver = await _userService.GetUserById(id);
            if (driver == null)
            {
                return NotFound();
            }
            return View(driver);
        }

        private async Task<string> SaveFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return null;

            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            return "/uploads/" + uniqueFileName;
        }
    }
} 