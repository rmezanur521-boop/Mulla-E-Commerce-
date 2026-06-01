using E_Commerce_Website.Data;
using E_Commerce_Website.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Website.Controllers
{
    public class CustomerController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public CustomerController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public IActionResult Index()
        {
            List<Product> products = _context.Products.ToList();

            ViewData["Products"] = products;

            List<Category> categories = _context.Categories.ToList();
            ViewData["category"] = categories;
            ViewBag.checkSesion = HttpContext.Session.GetString("customerSession");
            return View();
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string customerEmail, string customerPassword)
        {
            var customer = _context.Customers
                .FirstOrDefault(c => c.Email == customerEmail);

            if (customer != null && customer.Password.Trim() == customerPassword.Trim())
            {
                HttpContext.Session.SetString("customerSession", customer.Id.ToString());

                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Email or password is incorrect");
            return View();
        }
        public IActionResult Register()
        {
            return View();       
        }
        [HttpPost]
        public IActionResult Register(Customer customer)
        {
            _context.Customers.Add(customer);
            _context.SaveChanges();
            return RedirectToAction("Login");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("customerSession");
            return RedirectToAction("Index");
        }

        public IActionResult Profile()
        {
            var sessionId = HttpContext.Session.GetString("customerSession");

            if (string.IsNullOrEmpty(sessionId) || !int.TryParse(sessionId, out int custId))
            {
                return RedirectToAction("Login");
            }

            var customer = _context.Customers.FirstOrDefault(c => c.Id == custId);

            if (customer == null)
            {
                return NotFound();
            }
            ViewData["category"] = _context.Categories.ToList();

            return View(customer); 
        }

        [HttpPost]
            [ValidateAntiForgeryToken]
           
            public IActionResult Profile(Customer customer, IFormFile? ImageFile)
            {
                var customerSe = HttpContext.Session.GetString("customerSession");
                if (string.IsNullOrEmpty(customerSe) || !int.TryParse(customerSe, out int custId))
                {
                    return RedirectToAction("Login");
                }
                var existingCustomer = _context.Customers.Find(custId);
                if (existingCustomer == null)
                    return NotFound();
            // === Image Upload to wwwroot/admin_image folder ===
            if (ImageFile != null && ImageFile.Length > 0)
                {
                    // Optional: Validate file type
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    var extension = Path.GetExtension(ImageFile.FileName).ToLowerInvariant();

                    if (!allowedExtensions.Contains(extension))
                    {
                        ModelState.AddModelError("", "Only JPG, JPEG, PNG, and GIF files are allowed.");
                        return View(existingCustomer);
                    }

                    // Create folder if it doesn't exist
                    string uploadsFolder = Path.Combine(_environment.WebRootPath, "customer_image");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(ImageFile.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    // Save the file to wwwroot/admin_image
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        ImageFile.CopyTo(fileStream);
                    }

                    // Delete old image (optional but recommended)
                    if (!string.IsNullOrEmpty(existingCustomer.Image))
                    {
                        string oldImagePath = Path.Combine(_environment.WebRootPath, existingCustomer.Image.TrimStart('/'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    // Save the relative path in database (this matches your existing model)
                    existingCustomer.Image = $"/customer_image/{uniqueFileName}";
                }
            existingCustomer.Name = customer.Name;
            existingCustomer.Email = customer.Email;
            existingCustomer.Phone = customer.Phone;
            existingCustomer.Country = customer.Country;
            existingCustomer.City = customer.City;
            existingCustomer.Address = customer.Address;
            existingCustomer.Gender = customer.Gender;

            if (!string.IsNullOrWhiteSpace(customer.Password))
            {
                existingCustomer.Password = customer.Password; 
            }

            _context.Customers.Update(existingCustomer);
                _context.SaveChanges();

                TempData["Success"] = "Profile updated successfully!";
                return RedirectToAction("Profile");
            }
        public IActionResult SubmitFeedback()
        {
            ViewData["category"] = _context.Categories.ToList();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SubmitFeedback(string Username, string Message)
        {
            if (!string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Message))
            {
                var feedback = new Feedback
                {
                    Username = Username,
                    Message = Message
                };

                _context.Feedbacks.Add(feedback);
                _context.SaveChanges();

                TempData["Success"] = "Thank you! Your feedback has been submitted successfully.";
                return RedirectToAction("FeedbackPage");
            }

            return View();
        }
        public IActionResult FetchProduct()
        {

            List<Product> products = _context.Products.ToList();

            ViewData["Products"] = products;

            List<Category> categories = _context.Categories.ToList();
            ViewData["category"] = categories;
            return View();

        }
        public IActionResult ProductDetails(int id)
        {

            List<Category> categories = _context.Categories.ToList();
            ViewData["category"] = categories;

            var product = _context.Products.Include(c => c.Category).FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();

            return View(product);
        }
        
        public IActionResult AddToCart(int productId)
        {
            List<Category> categories = _context.Categories.ToList();
            ViewData["category"] = categories;
            var customerSe = HttpContext.Session.GetString("customerSession");
            if (string.IsNullOrEmpty(customerSe))
            {
                return RedirectToAction("Login");
            }

            var product = _context.Products.FirstOrDefault(p => p.Id == productId);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        // POST - Cart-এ add করার জন্য
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddToCart(int productId, int quantity)
        {
            var customerSe = HttpContext.Session.GetString("customerSession");
            if (string.IsNullOrEmpty(customerSe))
            {
                return RedirectToAction("Login");
            }

            int customerId = int.Parse(customerSe);
            var existing = _context.Carts
                .FirstOrDefault(c => c.CustomerId == customerId
                                  && c.ProductId == productId
                                  && c.Status == "Pending");

            if (existing != null)
            {
                existing.Quantity += quantity;
                _context.Carts.Update(existing);
            }
            else
            {
                var cart = new Cart
                {
                    ProductId = productId,
                    CustomerId = customerId,
                    Quantity = quantity,
                    Status = "Pending"
                };
                _context.Carts.Add(cart);
            }

            _context.SaveChanges();
            TempData["message"] = "Product Successfully added in Cart";
            return RedirectToAction("FetchCart");
        }
        public IActionResult FetchCart()
        {
            var carts = _context.Carts.Include(c=>c.Customer).Include(p=>p.Product).ToList();

            List<Category> categories = _context.Categories.ToList();
            ViewData["category"] = categories;
            return View(carts);

        }
        public IActionResult DetailsCart(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            List<Category> categories = _context.Categories.ToList();
            ViewData["category"] = categories;

            var cart = _context.Carts.Include(p => p.Product).Include(c => c.Customer)
                .FirstOrDefault(m => m.Id == id);

            if (cart == null)
            {
                return NotFound();
            }

            return View(cart);
        }
        public IActionResult DeleteCart(int id)
        {
            List<Category> categories = _context.Categories.ToList();
            ViewData["category"] = categories;
            return View(_context.Carts.Include(p => p.Product).Include(c => c.Customer).FirstOrDefault(x => x.Id == id));
        }
        [HttpPost, ActionName("DeleteCart")]
        [ValidateAntiForgeryToken]
        public IActionResult CompDeleteCart(int id)
        {
            var cartId = _context.Carts.Find(id);
            _context.Carts.Remove(cartId);
            _context.SaveChanges();
            return RedirectToAction("FetchCart");
        }
    }
}
