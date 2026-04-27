using Microsoft.AspNetCore.Mvc;
using CampusCrave_SmartCanteen.Data;
using CampusCrave_SmartCanteen.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusCrave_SmartCanteen.Controllers
{
    public class StallController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StallController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int? GetStallId()
        {
            var id = HttpContext.Session.GetInt32("StallId");
            if (id != null) return id;
            
            // If session is lost, fallback to first stall owned by this user (instead of blindly first stall globally)
            var ownerId = HttpContext.Session.GetInt32("OwnerId");
            if (ownerId != null)
            {
                var stall = _context.Stalls.FirstOrDefault(s => s.OwnerId == ownerId.Value);
                if (stall != null)
                {
                    HttpContext.Session.SetInt32("StallId", stall.StallId);
                    HttpContext.Session.SetString("SessionStallName", stall.StallName);
                    return stall.StallId;
                }
            }
            
            return null; // Return null safely instead of globally mis-attributing.
        }

        // ==============================
        // DASHBOARD
        // ==============================

        public IActionResult Dashboard()
        {
            var stallId = GetStallId();
            
            if (stallId == null)
                return RedirectToAction("Login", "Account");

            var orders = _context.Orders
                .Include(o => o.Student)
                .Where(o => o.StallId == stallId)
                .OrderByDescending(o => o.OrderDate)
                .ToList();
                
            var orderIds = orders.Select(o => o.OrderId).ToList();
            
            // Accurately capture total quantities of items in each order to feed real metrics into the table column separately from the string name.
            ViewBag.OrderQtys = _context.OrderItems
                .Where(oi => orderIds.Contains(oi.OrderId))
                .GroupBy(oi => oi.OrderId)
                .ToDictionary(g => g.Key, g => g.Sum(oi => oi.Quantity));

            // Dashboard Cards

            ViewBag.TotalOrders = orders.Count;

            ViewBag.PendingOrders = orders.Count(o => o.Status == "New" || o.Status == "Pending");

            ViewBag.PreparingOrders = orders.Count(o => o.Status == "Preparing");

            var latestDate = orders.Any() ? orders.Max(o => o.OrderDate.Date) : DateTime.Today;

            ViewBag.TodayRevenue = orders
                .Where(o => o.OrderDate.Date == latestDate)
                .Sum(o => (decimal?)o.TotalAmount) ?? 0m;
                
            // Provide all the menu items to the Dashboard as requested
            ViewBag.MenuItems = _context.MenuItems
                .Where(m => m.StallId == stallId)
                .OrderBy(m => m.ItemId)
                .ToList();

            return View(orders);
        }


        // ==============================
        // UPDATE ORDER STATUS
        // ==============================

        public IActionResult UpdateOrderStatus()
        {
            var stallId = GetStallId();
            
            if (stallId == null)
                return RedirectToAction("Login", "Account");
            
            var orders = _context.Orders
                .Include(o => o.Student) // include Student for the view
                .Where(o => o.StallId == stallId && o.Status != "Completed") // only active orders
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            var orderIds = orders.Select(o => o.OrderId).ToList();
            
            ViewBag.OrderQtys = _context.OrderItems
                .Where(oi => orderIds.Contains(oi.OrderId))
                .GroupBy(oi => oi.OrderId)
                .ToDictionary(g => g.Key, g => g.Sum(oi => oi.Quantity));

            return View(orders);
        }

        [HttpPost]
        public IActionResult UpdateOrderStatus(int orderId)
        {
            var order = _context.Orders.FirstOrDefault(o => o.OrderId == orderId);

            if (order == null)
                return RedirectToAction("UpdateOrderStatus");

            // Stall panel terminology: "New" or "Pending" -> "Preparing" -> "Ready" -> "Completed"
            if (order.Status == "New" || order.Status == "Pending")
            {
                order.Status = "Preparing";
            }
            else if (order.Status == "Preparing")
            {
                order.Status = "Ready";
            }
            else if (order.Status == "Ready")
            {
                order.Status = "Completed";
            }

            _context.SaveChanges();

            return RedirectToAction("UpdateOrderStatus");
        }


        // ==============================
        // PROFILE
        // ==============================

        public IActionResult Profile()
        {
            var ownerId = HttpContext.Session.GetInt32("OwnerId");
            Stall stall = null;

            if (ownerId != null)
            {
                stall = _context.Stalls
                    .Include(s => s.StallOwner)
                    .FirstOrDefault(s => s.OwnerId == ownerId.Value);
            }
            else
            {
                stall = _context.Stalls
                    .Include(s => s.StallOwner)
                    .FirstOrDefault();
            }

            if (stall == null)
                return NotFound("No stall found.");

            return View(stall);
        }

        public IActionResult ManageMenu()
        {
            var stallId = GetStallId();
            
            if (stallId == null)
                return RedirectToAction("Login", "Account");

            var items = _context.MenuItems
                .Include(m => m.Stall)
                .Where(m => m.StallId == stallId)
                .OrderBy(m => m.ItemId)
                .ToList();

            ViewBag.TotalItems = items.Count;
            ViewBag.AvailableItems = items.Count(i => i.IsAvailable == true);
            ViewBag.UnavailableItems = items.Count(i => i.IsAvailable == false);

            return View(items);
        }

        [HttpGet]
        public IActionResult GetItem(int id)
        {
            var item = _context.MenuItems.FirstOrDefault(x => x.ItemId == id);
            if (item == null)
                return Json(null);

            return Json(new {
                item.ItemId,
                item.ItemName,
                item.Category,
                item.Price,
                item.IsAvailable,
                item.StallId,
                item.Image
            });
        }

        [HttpPost]
        public IActionResult SaveItem([FromBody] MenuItem item)
        {
            if (item == null)
                return Json(false);

            if (item.ItemId == 0)
            {
                item.StallId = GetStallId() ?? 0;
                _context.MenuItems.Add(item);
            }
            else
            {
                var existing = _context.MenuItems.FirstOrDefault(x => x.ItemId == item.ItemId);

                if (existing != null)
                {
                    existing.ItemName = item.ItemName;
                    existing.Category = item.Category;
                    existing.Price = item.Price;
                    existing.IsAvailable = item.IsAvailable;
                }
            }

            _context.SaveChanges();

            return Json(true);
        }

        [HttpGet]
        [HttpPost]
        public IActionResult DeleteItem(int id)
        {
            var item = _context.MenuItems.Find(id);

            if (item != null)
            {
                _context.MenuItems.Remove(item);
                _context.SaveChanges();
            }

            if (Request.Method == "POST") return Json(true);
            return RedirectToAction("ManageMenu");
        }


        public IActionResult ToggleStatus(int id)
        {
            var item = _context.MenuItems.FirstOrDefault(x => x.ItemId == id);
            if (item == null)
            {
                if (Request.Method == "POST") return Json(false);
                return RedirectToAction("ManageMenu");
            }

            item.IsAvailable = !item.IsAvailable;
            _context.SaveChanges();

            if (Request.Method == "POST") return Json(true);
            return RedirectToAction("ManageMenu");
        }

        public IActionResult ViewOrder()
        {
            var stallId = GetStallId();
            
            if (stallId == null)
                return RedirectToAction("Login", "Account");

            var orders = _context.Orders
                .Include(o => o.Student)
                .Where(o => o.StallId == stallId)
                .OrderByDescending(o => o.OrderDate)
                .ToList();
                
            var orderIds = orders.Select(o => o.OrderId).ToList();
            
            ViewBag.OrderQtys = _context.OrderItems
                .Where(oi => orderIds.Contains(oi.OrderId))
                .GroupBy(oi => oi.OrderId)
                .ToDictionary(g => g.Key, g => g.Sum(oi => oi.Quantity));

            return View(orders);
        }

        public IActionResult SalesSummary()
        {
            var stallId = GetStallId();
            
            if (stallId == null)
                return RedirectToAction("Login", "Account");

            var orders = _context.Orders.Where(o => o.StallId == stallId).ToList();
            var orderIds = orders.Select(o => o.OrderId).ToList();

            var latestDate = orders.Any() ? orders.Max(o => o.OrderDate.Date) : DateTime.Today;

            ViewBag.TotalOrders = orders.Count;
            ViewBag.TodayRevenue = orders.Where(o => o.OrderDate.Date == latestDate).Sum(o => o.TotalAmount);
            ViewBag.ItemsSold = orderIds.Any() ? _context.OrderItems.Where(x => orderIds.Contains(x.OrderId)).Sum(x => x.Quantity) : 0;

            // 🔥 FIXED Hourly Data (NO EF ERROR)
            var rawData = _context.Orders
                .Where(o => o.OrderDate.Date == latestDate && o.StallId == stallId)
                .GroupBy(o => o.OrderDate.Hour)
                .Select(g => new
                {
                    Hour = g.Key,
                    Revenue = g.Sum(x => x.TotalAmount)
                })
                .ToList();

            var hourlyData = rawData
                .Select(x => new HourlySalesVM
                {
                    Hour = latestDate.AddHours(x.Hour).ToString("hh tt"),
                    Revenue = x.Revenue
                })
                .OrderBy(x => DateTime.Parse(x.Hour))
                .ToList();

            ViewBag.HourlyData = hourlyData;

            return View();
        }

        [HttpPost]
        public IActionResult ChangeOrderStatus(int orderId, string status)
        {
            var order = _context.Orders.FirstOrDefault(o => o.OrderId == orderId);

            if (order != null)
            {
                order.Status = status;
                _context.SaveChanges();
            }

            return RedirectToAction("UpdateOrderStatus");
        }
    }
}