using Microsoft.AspNetCore.Mvc;
using CampusCrave_SmartCanteen.Data;
using CampusCrave_SmartCanteen.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace CampusCrave_SmartCanteen.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ------------------- DASHBOARD -----------------------

        public IActionResult Dashboard()
        {
            ViewBag.TotalStudents = _context.Students.Count();
            ViewBag.TotalStalls = _context.Stalls.Count();
            ViewBag.TotalOrders = _context.Orders.Count();
            ViewBag.TotalRevenue = _context.Orders.Sum(o => (decimal?)o.TotalAmount) ?? 0m;

            return View();
        }


        // =================== STUDENTS ===================

        public IActionResult Students()
        {
            var students = _context.Students.ToList();

            // Feed dynamic viewbags for global usage consistency
            ViewBag.TotalOrders = _context.Orders.Count();
            ViewBag.TotalRevenue = _context.Orders.Sum(o => (decimal?)o.TotalAmount) ?? 0m;

            return View(students);
        }

        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            student.CreatedAt = DateTime.Now;

            _context.Students.Add(student);
            _context.SaveChanges();

            return RedirectToAction("Students");
        }

        [HttpPost]
        public IActionResult EditStudent(Student student)
        {
            var s = _context.Students.Find(student.StudentId);

            if (s != null)
            {
                s.FullName = student.FullName;
                s.Email = student.Email;
                s.PhoneNumber = student.PhoneNumber;
                s.Department = student.Department;
                s.Year = student.Year;
                s.AccountStatus = student.AccountStatus;

                _context.SaveChanges();
            }

            return RedirectToAction("Students");
        }

        public IActionResult DeleteStudent(int id)
        {
            var student = _context.Students.Find(id);

            if (student != null)
            {
                _context.Students.Remove(student);
                _context.SaveChanges();
            }

            return RedirectToAction("Students");
        }


        // =================== STALL OWNERS ===================

        public IActionResult StallOwners()
        {
            var owners = _context.StallOwners.ToList();
            return View(owners);
        }

        [HttpPost]
        public IActionResult AddOwner(StallOwner owner)
        {
            owner.CreatedAt = DateTime.Now;

            _context.StallOwners.Add(owner);
            _context.SaveChanges();

            return RedirectToAction("StallOwners");
        }

        [HttpPost]
        public IActionResult EditOwner(StallOwner owner)
        {
            var o = _context.StallOwners.Find(owner.OwnerId);

            if (o != null)
            {
                o.FullName = owner.FullName;
                o.Email = owner.Email;
                o.PhoneNumber = owner.PhoneNumber;
                o.AccountStatus = owner.AccountStatus;

                _context.SaveChanges();
            }

            return RedirectToAction("StallOwners");
        }

        public IActionResult DeleteOwner(int id)
        {
            var owner = _context.StallOwners.Find(id);

            if (owner != null)
            {
                _context.StallOwners.Remove(owner);
                _context.SaveChanges();
            }

            return RedirectToAction("StallOwners");
        }


        // =================== STALLS ===================

        public IActionResult Stalls()
        {
            var stalls = _context.Stalls.ToList();
            return View(stalls);
        }

        [HttpPost]
        public IActionResult AddStall(Stall stall)
        {
            stall.CreatedAt = DateTime.Now;

            _context.Stalls.Add(stall);
            _context.SaveChanges();

            return RedirectToAction("Stalls");
        }

        [HttpPost]
        public IActionResult EditStall(Stall stall)
        {
            var s = _context.Stalls.Find(stall.StallId);

            if (s != null)
            {
                s.StallName = stall.StallName;
                s.Cuisine = stall.Cuisine;
                s.Contact = stall.Contact;
                s.OwnerId = stall.OwnerId;
                s.Status = stall.Status;

                _context.SaveChanges();
            }

            return RedirectToAction("Stalls");
        }

        public IActionResult DeleteStall(int id)
        {
            var stall = _context.Stalls.Find(id);

            if (stall != null)
            {
                _context.Stalls.Remove(stall);
                _context.SaveChanges();
            }

            return RedirectToAction("Stalls");
        }


        // =================== MENU ITEMS ===================

        public IActionResult MenuItems()
        {
            var items = _context.MenuItems
                .Include(m => m.Stall)
                .ToList();

            return View(items);
        }

        [HttpPost]
        public IActionResult AddMenuItem(MenuItem item)
        {
            _context.MenuItems.Add(item);
            _context.SaveChanges();

            return RedirectToAction("MenuItems");
        }

        [HttpPost]
        public IActionResult EditMenuItem(MenuItem item)
        {
            var m = _context.MenuItems.Find(item.ItemId);

            if (m != null)
            {
                m.ItemName = item.ItemName;
                m.Category = item.Category;
                m.Price = item.Price;
                m.StallId = item.StallId;
                m.Image = item.Image;
                m.IsAvailable = item.IsAvailable;

                _context.SaveChanges();
            }

            return RedirectToAction("MenuItems");
        }

        public IActionResult DeleteMenuItem(int id)
        {
            var item = _context.MenuItems.Find(id);

            if (item != null)
            {
                _context.MenuItems.Remove(item);
                _context.SaveChanges();
            }

            return RedirectToAction("MenuItems");
        }


        // =================== REPORTS ===================

        public IActionResult Reports()
        {
            var today = DateTime.Today;
            var startOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

            var dailyOrders = _context.Orders
                .Where(o => o.OrderDate.Date == today)
                .ToList();

            var monthlyOrders = _context.Orders
                .Where(o => o.OrderDate >= startOfMonth)
                .ToList();

            var report = new
            {
                DailyOrders = dailyOrders.Count,
                DailyRevenue = dailyOrders.Sum(o => o.TotalAmount),

                MonthlyOrders = monthlyOrders.Count,
                MonthlyRevenue = monthlyOrders.Sum(o => o.TotalAmount),

                OrderList = _context.Orders
                    .Include(o => o.Student)
                    .Include(o => o.Stall)
                    .OrderByDescending(o => o.OrderDate)
                    .Take(20)
                    .ToList()
            };

            return View(report);
        }

    }
}