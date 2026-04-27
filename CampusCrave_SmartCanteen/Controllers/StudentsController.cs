using Microsoft.AspNetCore.Mvc;
using CampusCrave_SmartCanteen.Data;
using CampusCrave_SmartCanteen.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Text.Json;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Hosting;

namespace CampusCrave_SmartCanteen.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

    public StudentController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ---------------- DASHBOARD ----------------  

        public IActionResult Dashboard()
        {
            var studentId = HttpContext.Session.GetInt32("StudentId");

            if (studentId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var orders = _context.Orders
                .Include(o => o.Stall)
                .Where(o => o.StudentId == studentId)
                .OrderByDescending(o => o.OrderDate)
                .AsNoTracking()
                .ToList();

            ViewBag.TotalOrders = orders.Count;
            ViewBag.PendingOrders = orders.Count(o => o.Status == "Pending" || o.Status == "Preparing");
            ViewBag.ReadyOrders = orders.Count(o => o.Status == "Ready");
            ViewBag.RecentOrders = orders.Take(5).ToList();

            return View(orders);
        }

        // ---------------- VIEW STALLS ----------------  

        public IActionResult Stalls()
        {
            var stalls = _context.Stalls
                .Include(s => s.StallOwner)
                .Where(s => s.Status == true)
                .ToList();

            foreach (var stall in stalls)
            {
                // Fetch up to 4 available menu items to display as specialties for this specific stall
                stall.Specialities = _context.MenuItems
                    .Where(m => m.StallId == stall.StallId && m.IsAvailable)
                    .Select(m => m.ItemName)
                    .Take(4)
                    .ToList();
            }

            return View(stalls);
        }

        // ---------------- BROWSE MENU ----------------  

        public IActionResult Menu(int? id)
        {
            var items = _context.MenuItems
                .Include(m => m.Stall)
                .Where(m => m.IsAvailable == true);

            if (id.HasValue)
            {
                items = items.Where(m => m.StallId == id.Value);
            }

            var menuItems = items.ToList();

            ViewBag.StallId = id;

            return View(menuItems);
        }

        // ---------------- VIEW CART ----------------  

        public IActionResult MyOrders()
        {
            var cart = HttpContext.Session.GetString("Cart");

            List<CartItem> items = string.IsNullOrEmpty(cart)
                ? new List<CartItem>()
                : JsonSerializer.Deserialize<List<CartItem>>(cart);

            return View(items);
        }

        // ---------------- ADD TO CART ----------------  

        [HttpPost]
        public IActionResult AddToCart([FromBody] CartItem item)
        {
            var menuItem = _context.MenuItems
                .Include(m => m.Stall)
                .FirstOrDefault(m => m.ItemId == item.ItemId);

            if (menuItem == null)
                return Json(new { success = false });

            var cartItem = new CartItem
            {
                ItemId = menuItem.ItemId,
                ItemName = menuItem.ItemName,
                StallId = menuItem.StallId,
                StallName = menuItem.Stall.StallName,
                Price = menuItem.Price,
                Quantity = item.Quantity,
                Image = menuItem.Image
            };

            var cart = HttpContext.Session.GetString("Cart");

            List<CartItem> items = string.IsNullOrEmpty(cart)
                ? new List<CartItem>()
                : JsonSerializer.Deserialize<List<CartItem>>(cart);

            var existing = items.FirstOrDefault(x => x.ItemId == cartItem.ItemId);

            if (existing != null)
                existing.Quantity += cartItem.Quantity;
            else
                items.Add(cartItem);

            HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(items));

            return Json(new { success = true });
        }

        // ---------------- PLACE ORDER ----------------  

        [HttpPost]
        public IActionResult PlaceOrder(string paymentMethod)
        {
            var cart = HttpContext.Session.GetString("Cart");

            if (string.IsNullOrEmpty(cart))
                return RedirectToAction("MyOrders");

            var items = JsonSerializer.Deserialize<List<CartItem>>(cart);

            if (items == null || items.Count == 0)
                return RedirectToAction("MyOrders");

            var sessStudentId = HttpContext.Session.GetInt32("StudentId");

            if (sessStudentId == null)
                return RedirectToAction("Login", "Account");

            int studentId = sessStudentId.Value;

            // Group cart items by StallId so if a student buys from both Fast Food AND South Indian,
            // they are correctly billed and dispatched to the respective independent stall owners!
            var stallGroups = items.GroupBy(i => i.StallId).ToList();

            foreach (var group in stallGroups)
            {
                int stallId = group.Key;
                var stallItems = group.ToList();

                var stallObj = _context.Stalls.FirstOrDefault(s => s.StallId == stallId);
                if (stallObj == null)
                {
                    continue; // Skip invalid, process the valid stall parts of the cart safely.
                }

                decimal taxAppendedTotal = stallItems.Sum(i => i.Price * i.Quantity) * 1.05m;

                var order = new Order
                {
                    OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMMddHHmmss}-{Random.Shared.Next(1000, 9999)}",
                    StudentId = studentId,
                    StallId = stallId,
                    Items = string.Join(", ", stallItems.Select(i => i.ItemName)),
                    TotalAmount = taxAppendedTotal, 
                    OrderDate = DateTime.Now,
                    Status = "Pending"
                };

                _context.Orders.Add(order);

                // Dynamically update the Stall's global metrics, bringing Fast Food orders/revenues to life!
                stallObj.TotalOrders += 1;
                stallObj.TotalRevenue += taxAppendedTotal;
                
                _context.SaveChanges();

                foreach (var item in stallItems)
                {
                    var orderItem = new OrderItem
                    {
                        OrderId = order.OrderId,
                        ItemId = item.ItemId,
                        Quantity = item.Quantity,
                        Price = item.Price
                    };
                    _context.OrderItems.Add(orderItem);
                }
            }

            _context.SaveChanges();

            HttpContext.Session.Remove("Cart");

            return RedirectToAction("Dashboard");
        }

        // ---------------- PROFILE ----------------  

        public IActionResult Profile()
        {
            var studentId = HttpContext.Session.GetInt32("StudentId");

            if (studentId == null)
                return RedirectToAction("Login", "Account");

            var student = _context.Students.FirstOrDefault(s => s.StudentId == studentId);

            if (student == null)
                return RedirectToAction("Login", "Account");

            var totalOrders = _context.Orders.Count(o => o.StudentId == studentId);
            var totalSpent = _context.Orders
                .Where(o => o.StudentId == studentId)
                .Sum(o => (decimal?)o.TotalAmount) ?? 0m;

            var vm = new StudentProfileViewModel
            {
                Student = student,
                TotalOrders = totalOrders,
                TotalSpent = totalSpent
            };

            return View(vm);
        }

        [HttpPost]
        public IActionResult Profile(string FullName, string Email, string PhoneNumber, string Department, string Year)
        {
            var studentId = HttpContext.Session.GetInt32("StudentId");

            if (studentId == null)
                return RedirectToAction("Login", "Account");

            var student = _context.Students.FirstOrDefault(s => s.StudentId == studentId);
            if (student == null)
                return RedirectToAction("Login", "Account");

            student.FullName = FullName;
            student.Email = Email;
            student.PhoneNumber = PhoneNumber;
            student.Department = Department;

            if (int.TryParse(Year, out var yr))
                student.Year = yr;

            _context.SaveChanges();

            return RedirectToAction("Profile");
        }

        [HttpPost]
        public IActionResult ChangePassword(int StudentId, string CurrentPassword, string NewPassword, string ConfirmPassword)
        {
            var student = _context.Students.FirstOrDefault(s => s.StudentId == StudentId);
            if (student == null)
                return RedirectToAction("Login", "Account");

            if (student.PasswordHash != HashPassword(CurrentPassword))
            {
                TempData["PasswordError"] = "Current password is incorrect.";
                return RedirectToAction("Profile");
            }

            if (NewPassword != ConfirmPassword)
            {
                TempData["PasswordError"] = "New password and confirm password do not match.";
                return RedirectToAction("Profile");
            }

            student.PasswordHash = HashPassword(NewPassword);
            _context.SaveChanges();

            TempData["PasswordSuccess"] = "Password updated successfully.";
            return RedirectToAction("Profile");
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        [HttpPost]
        public async Task<IActionResult> UploadPhoto(IFormFile file)
        {
            var studentId = HttpContext.Session.GetInt32("StudentId");

            if (studentId == null || file == null || file.Length == 0)
                return RedirectToAction("Profile");

            var student = _context.Students.FirstOrDefault(s => s.StudentId == studentId);

            if (student == null)
                return RedirectToAction("Login", "Account");

            var uploads = Path.Combine(_env.WebRootPath, "images", "profiles");

            if (!Directory.Exists(uploads))
                Directory.CreateDirectory(uploads);

            var fileName = $"stu_{student.StudentId}_{DateTime.UtcNow.Ticks}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploads, fileName);

            using (var stream = System.IO.File.Create(filePath))
            {
                await file.CopyToAsync(stream);
            }

            student.ProfileImage = "/images/profiles/" + fileName;
            _context.SaveChanges();

            return RedirectToAction("Profile");
        }
    }  


}
