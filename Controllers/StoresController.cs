using Microsoft.AspNetCore.Mvc;
using wawapi.ViewModels;
using wawapi.Serveries.UserService;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Threading.Tasks;

namespace wawapi.Controllers
{
    public class StoresController : Controller
    {
        private readonly IUserService _userService;

        public StoresController(IUserService userService)
        {
            _userService = userService;
        }

        // GET: Stores
        public async Task<IActionResult> Index()
        {
            var stores = await _userService.GetUsersByRole("store");
            return View((stores, stores.Count));
        }

        // GET: Stores/Details/5
        public async Task<IActionResult> Details(string id)
        {
            var store = await _userService.GetUserById(id);
            if (store == null)
            {
                return NotFound();
            }
            return View(store);
        }

        // GET: Stores/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Stores/Create
        [HttpPost]
        // [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserForRegister model, IFormFile ProfileImage, IFormFile SellerLogo)
        {
            if (ModelState.IsValid)
            {
                // Handle profile image upload
                if (ProfileImage != null && ProfileImage.Length > 0)
                {
                    var profileImagePath = await SaveFile(ProfileImage, "profile_images");
                    model.ProfileImage = profileImagePath;
                }

                // Handle seller logo upload
                if (SellerLogo != null && SellerLogo.Length > 0)
                {
                    var sellerLogoPath = await SaveFile(SellerLogo, "seller_logos");
                    model.SellerLogo = sellerLogoPath;
                }

                model.Role = "store";
                var result = await _userService.Register(model);
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        private async Task<string> SaveFile(IFormFile file, string folderName)
        {
            // Create the uploads directory if it doesn't exist
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", folderName);
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            // Generate unique filename
            var uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            // Save the file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Return the relative path that will be stored in the database
            return $"/uploads/{folderName}/{uniqueFileName}";
        }

        // GET: Stores/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            var store = await _userService.GetUserById(id);
            UserForUpdate model = new UserForUpdate{
                FullName = store.FullName,
                Email = store.Email,
                ProfileImage = store.ProfileImage,
                SellerLogo = store.SellerLogo,
                City = store.City,
                UserId = store.Id
            };
            if (store == null)
            {
                return NotFound();
            }
            return View(model);
        }

        // POST: Stores/Edit/5
        [HttpPost]
        // [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, UserForUpdate model, IFormFile ProfileImage, IFormFile SellerLogo)
        {
          
                // Handle profile image upload
                if (ProfileImage != null && ProfileImage.Length > 0)
                {
                    var profileImagePath = await SaveFile(ProfileImage, "profile_images");
                    model.ProfileImage = profileImagePath;
                }

                // Handle seller logo upload
                if (SellerLogo != null && SellerLogo.Length > 0)
                {
                    var sellerLogoPath = await SaveFile(SellerLogo, "seller_logos");
                    model.SellerLogo = sellerLogoPath;
                }

                var result = await _userService.UpdateUser(model);
                if (result != null)
                {
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, "حدث خطأ أثناء تحديث المتجر");
            
            return View(model);
        }

        // GET: Stores/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            var store = await _userService.GetUserById(id);
            if (store == null)
            {
                return NotFound();
            }
            return View(store);
        }

        // POST: Stores/Delete/5
        [HttpPost, ActionName("Delete")]
        // [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var result = await _userService.DeleteUser(id);
            if (result)
            {
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Delete), new { id = id });
        }
    }
} 
