using E_Commerce_Website.Data;
using E_Commerce_Website.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using System.Text;

namespace E_Commerce_Website.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AdminController(AppDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            var adminSessions = HttpContext.Session.GetString("adminSession");
            if (adminSessions != null)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Login");
            }
        }
        public IActionResult Register()
        {
            return View();
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(string adminEmail, string adminPassword)
        {
            var row = _context.Admins.FirstOrDefault(x => x.Email == adminEmail);
            if (row != null && row.Password == adminPassword)
            {
                HttpContext.Session.SetString("adminSession", row.Id.ToString());
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.message = "Incorrect UserName or Password";
                return View();

            }
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("adminSession");
            return RedirectToAction("Login");
        }
        // GET: Profile
        public IActionResult Profile()
        {
            var adminIdStr = HttpContext.Session.GetString("adminSession");

            if (string.IsNullOrEmpty(adminIdStr) || !int.TryParse(adminIdStr, out int adminId))
            {
                return RedirectToAction("Login"); 
            }

            var admin = _context.Admins.FirstOrDefault(x => x.Id == adminId);

            if (admin == null)
                return NotFound();

            return View(admin); 
        }

        // POST: Profile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(Admin admin, IFormFile? ImageFile)
        {
            var adminIdStr = HttpContext.Session.GetString("adminSession");
            if (string.IsNullOrEmpty(adminIdStr) || !int.TryParse(adminIdStr, out int adminId))
            {
                return RedirectToAction("Login", "Account");
            }

            var existingAdmin = await _context.Admins.FindAsync(adminId);
            if (existingAdmin == null)
                return NotFound();

            // Update fields (except Image for now)
            existingAdmin.Name = admin.Name;
            existingAdmin.Email = admin.Email;
            // Do NOT update Password here unless you add separate change password logic

            // === Image Upload to wwwroot/admin_image folder ===
            if (ImageFile != null && ImageFile.Length > 0)
            {
                // Optional: Validate file type
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var extension = Path.GetExtension(ImageFile.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("", "Only JPG, JPEG, PNG, and GIF files are allowed.");
                    return View(existingAdmin);
                }

                // Create folder if it doesn't exist
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "admin_image");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                // Generate unique filename
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(ImageFile.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                // Save the file to wwwroot/admin_image
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(fileStream);
                }

                // Delete old image (optional but recommended)
                if (!string.IsNullOrEmpty(existingAdmin.Image))
                {
                    string oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath, existingAdmin.Image.TrimStart('/'));
                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);
                    }
                }

                // Save the relative path in database (this matches your existing model)
                existingAdmin.Image = $"/admin_image/{uniqueFileName}";
            }

            _context.Update(existingAdmin);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Profile updated successfully!";
            return RedirectToAction("Profile");
        }
        public IActionResult fatchCustomer()
        {
            return View(_context.Customers.ToList());
        }
        public IActionResult CustomerDetails(int id)
        {
            return View(_context.Customers.FirstOrDefault(x => x.Id == id));
        }
        public IActionResult CustomerUpdate(int id)
        {
            var customer = _context.Customers.Find(id);
            if (customer == null)
                return NotFound();

            return View(customer);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CustomerUpdate(int id, Customer customer, IFormFile customer_image)
        {
            var existingCustomer = _context.Customers.FirstOrDefault(x => x.Id == id);

            if (existingCustomer == null)
            {
                return NotFound();
            }

            if (customer_image != null && customer_image.Length > 0)
            {
                // Validate file type
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var extension = Path.GetExtension(customer_image.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("", "Only JPG, JPEG, PNG, and GIF files are allowed.");
                    return View(existingCustomer);   // Return current data with error
                }

                // Validate file size (optional but recommended - 5MB max)
                if (customer_image.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError("", "File size cannot exceed 5 MB.");
                    return View(existingCustomer);
                }

                // Create folder if it doesn't exist
                string uploadFolder = Path.Combine(_webHostEnvironment.WebRootPath, "customer_image");
                if (!Directory.Exists(uploadFolder))
                {
                    Directory.CreateDirectory(uploadFolder);
                }

                // Generate unique filename to prevent overwriting
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + customer_image.FileName;
                string filePath = Path.Combine(uploadFolder, uniqueFileName);

                // Save the new image
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    customer_image.CopyTo(fileStream);
                }

                // Delete old image if exists
                if (!string.IsNullOrEmpty(existingCustomer.Image))
                {
                    string oldImageFullPath = Path.Combine(_webHostEnvironment.WebRootPath,
                        existingCustomer.Image.TrimStart('/'));

                    if (System.IO.File.Exists(oldImageFullPath))
                    {
                        System.IO.File.Delete(oldImageFullPath);
                    }
                }

                // Save relative path in database (Important: This must match how you display the image)
                existingCustomer.Image = $"/customer_image/{uniqueFileName}";
            }
            existingCustomer.Name = customer.Name;
            existingCustomer.Email = customer.Email;
            existingCustomer.Phone = customer.Phone;
            existingCustomer.Country = customer.Country;
            existingCustomer.City = customer.City;
            existingCustomer.Address = customer.Address;
            existingCustomer.Gender = customer.Gender;

            // Only update password if user entered a new one (optional)
            if (!string.IsNullOrWhiteSpace(customer.Password))
            {
                existingCustomer.Password = customer.Password; // Consider hashing in real app
            }

            _context.Update(existingCustomer);
            _context.SaveChanges();

            return RedirectToAction("fatchCustomer");
        }

        public IActionResult CustomerDelete(int id)
        {
            return View(_context.Customers.FirstOrDefault(x => x.Id == id));
        }
        public IActionResult CustDelete(int id)
        {
            var custId = _context.Customers.Find(id);
            _context.Customers.Remove(custId);
            _context.SaveChanges();
            return RedirectToAction("fatchCustomer");
        }

        //Category
        public IActionResult FetchCategory()   // Renamed from Fatch
        {
            var categories = _context.Categories.ToList();
            return View(categories);
        }
        public IActionResult AddCategory()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddCategory(Category cat)
        {
                _context.Categories.Add(cat);
                _context.SaveChanges();
                TempData["Success"] = "Category added successfully!";
                return RedirectToAction("FetchCategory");
        }

        public IActionResult UpdateCategory(int id)
        {
            var category = _context.Categories.Find(id);
            if (category == null)
                return NotFound();

            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateCategory(Category cat)
        {
                var existing = _context.Categories.Find(cat.Id);
                if (existing == null)
                    return NotFound();

                existing.CategoryName = cat.CategoryName;  

                _context.Categories.Update(existing);
                _context.SaveChanges();

                TempData["Success"] = "Category updated successfully!";
                return RedirectToAction("FetchCategory");
            
        }

        public IActionResult DetailsCategory(int id)
        {
            var category = _context.Categories.Find(id);
            if (category == null)
                return NotFound();

            return View(category);
        }

        public IActionResult DeleteCategory(int id)
        {
            var category = _context.Categories.Find(id);
            if (category == null)
                return NotFound();

            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteParCategory(int id)  
        {
            var category = _context.Categories.Find(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                _context.SaveChanges();
                TempData["Success"] = "Category deleted successfully!";
            }
            return RedirectToAction("FetchCategory");
        }

        //Product
        public IActionResult FetchProduct()
        {
            return View(_context.Products.Include(c => c.Category).ToList());
        }
        public IActionResult AddProduct()
        {
            List<Category> categories= _context.Categories.ToList();
            ViewData["category"] = categories;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddProduct(Product product, IFormFile product_image)
        {
            if (product_image != null && product_image.Length > 0)
            {
                // Unique filename to avoid collision/IO issues
                var ext = Path.GetExtension(product_image.FileName);
                var imageName = $"{Guid.NewGuid()}{ext}";

                // Ensure folder exists
                string folderPath = Path.Combine(_webHostEnvironment.WebRootPath, "product_image");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                string imagePath = Path.Combine(folderPath, imageName);

                using (var stream = new FileStream(imagePath, FileMode.Create))
                {
                    product_image.CopyTo(stream);
                }

                product.Image = imageName; // store only filename in DB
            }

            _context.Products.Add(product);
            _context.SaveChanges();

            TempData["Success"] = "Product added successfully!";
            return RedirectToAction("FetchProduct");
        }

        [HttpGet]
        public IActionResult UpdateProduct(int id)
        {
            var existingProduct = _context.Products.Find(id);
            if (existingProduct == null)
                return NotFound();
            List<Category> categories = _context.Categories.ToList();
            ViewData["category"] = categories;

            var product = _context.Products.Find(id);
            ViewBag.SelectedCatId = product.CategoryId;
            return View(existingProduct); ;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateProduct(int id, Product product, IFormFile product_image)
        {
            Product existingProduct = _context.Products.FirstOrDefault(x => x.Id == id);
            List<Category> categories = _context.Categories.ToList();
            ViewData["category"] = categories;
            var filePath = Path.Combine(_webHostEnvironment.WebRootPath + @"\product_image\", existingProduct.Image);
            
                if (product == null || id <= 0)
                return BadRequest("product id is invalid");

                if (product_image != null)
                {

                    byte[] bytes = Encoding.Default.GetBytes(filePath);
                    if (System.IO.File.Exists(filePath))
                    {
                        using (var fileStream = new FileStream(filePath, FileMode.Truncate, FileAccess.Write, FileShare.None))
                        {
                            product_image.CopyTo(fileStream);
                        }
                    }
                    else
                    {
                        filePath = Path.Combine(_webHostEnvironment.WebRootPath + @"\product_image\", product_image.FileName);
                        using (var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
                        {
                            product_image.CopyTo(fileStream);
                    }
                    }

                }
                if(existingProduct != null) {
                existingProduct.Name = product.Name;
                existingProduct.Price = product.Price;
                existingProduct.Description = product.Description;
                existingProduct.CategoryId = product.CategoryId;
                _context.Update(existingProduct);
                _context.SaveChanges();
                return RedirectToAction("FetchProduct");
                }
                return View(product);
        }

        public IActionResult DetailsProduct(int id)
        {
            var product = _context.Products.Include(c=>c.Category).FirstOrDefault(p=>p.Id==id);
            if (product == null)
                return NotFound();

            return View(product);
        }

        public IActionResult DeleteProduct(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null)
                return NotFound();

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteParProduct(int id)
        {
            var product = _context.Products.Find(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
                TempData["Success"] = "Product deleted successfully!";
            }
            return RedirectToAction("FetchProduct");
        }
        //Feedback
        public IActionResult FetchFeedback()
        {
            var feedbacks = _context.Feedbacks.OrderByDescending(f => f.Id).ToList();
            return View(feedbacks);
        }
        public IActionResult DetailsFeedback(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var feedback = _context.Feedbacks
                .FirstOrDefault(m => m.Id == id);

            if (feedback == null)
            {
                return NotFound();
            }

            return View(feedback);
        }

        public IActionResult DeleteFeedback(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var feedback = _context.Feedbacks
                .FirstOrDefault(m => m.Id == id);

            if (feedback == null)
            {
                return NotFound();
            }

            return View(feedback);
        }

        [HttpPost, ActionName("DeleteFeedback")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteFeedbackConfirmed(int id)
        {
            var feedback = _context.Feedbacks.Find(id);
            if (feedback != null)
            {
                _context.Feedbacks.Remove(feedback);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(FetchFeedback));
        }
        //Cart
        public IActionResult FetchCart()
        {
            var carts = _context.Carts.Include(p=>p.Product).Include(c=>c.Customer)
                .OrderByDescending(f => f.Id).ToList();
            return View(carts);
        }
        public IActionResult DetailsCart(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cart = _context.Carts
                .FirstOrDefault(m => m.Id == id);

            if (cart == null)
            {
                return NotFound();
            }

            return View(cart);
        }

        public IActionResult DeleteCart(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cart = _context.Carts.Include(p => p.Product).Include(c => c.Customer)
                .FirstOrDefault(m => m.Id == id);

            if (cart == null)
            {
                return NotFound();
            }

            return View(cart);
        }

        [HttpPost, ActionName("DeleteCart")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteCartConfirmed(int id)
        {
            var cart = _context.Carts.Find(id);
            if (cart != null)
            {
                _context.Carts.Remove(cart);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(FetchCart));
        }

    }
}
