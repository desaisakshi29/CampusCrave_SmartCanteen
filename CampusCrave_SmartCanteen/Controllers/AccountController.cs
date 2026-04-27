using Microsoft.AspNetCore.Mvc;
using CampusCrave_SmartCanteen.Data;
using CampusCrave_SmartCanteen.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using System.Linq;
using System;

namespace CampusCrave_SmartCanteen.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= REGISTER STUDENT =================

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Register_Student()
        {
            return View("Register_Student");
        }

        [HttpPost]
        public IActionResult Register(string FirstName, string LastName, string Email,
                                      string Phone, string Department, int Year,
                                      string Password, string ConfirmPassword)
        {
            if (Password != ConfirmPassword)
            {
                ViewBag.Error = "Passwords do not match";
                return View("Register_Student");
            }

            string email = Email.Trim().ToLower();

            var exist = _context.Students.FirstOrDefault(x => x.Email.ToLower() == email);

            if (exist != null)
            {
                ViewBag.Error = "Email already exists";
                return View("Register_Student");
            }

            var student = new Student
            {
                FullName = FirstName + " " + LastName,
                Email = email,
                PhoneNumber = Phone,
                Department = Department,
                Year = Year,
                PasswordHash = HashPassword(Password),
                ProfileImage = "default.png",
                AccountStatus = true,
                CreatedAt = DateTime.Now
            };

            _context.Students.Add(student);
            _context.SaveChanges();

            return RedirectToAction("Login");
        }

        // ================= REGISTER STALL =================

        [HttpGet]
        public IActionResult Register_Stall()
        {
            return View("Register_Stall");
        }

        [HttpPost]
        public IActionResult Register_Stall(
            string FullName,
            string Email,
            string PhoneNumber,
            string StallName,
            string Password,
            string ConfirmPassword)
        {
            if (Password != ConfirmPassword)
            {
                ViewBag.Error = "Passwords do not match";
                return View("Register_Stall");
            }

            string email = Email.Trim().ToLower();

            var exist = _context.StallOwners.FirstOrDefault(x => x.Email.ToLower() == email);

            if (exist != null)
            {
                ViewBag.Error = "Email already exists";
                return View("Register_Stall");
            }

            string hashedPassword = HashPassword(Password);

            // CREATE OWNER
            var owner = new StallOwner
            {
                FullName = FullName,
                Email = email,
                PhoneNumber = PhoneNumber,
                StallName = StallName,
                PasswordHash = hashedPassword,
                ProfileImage = "default.png",
                AccountStatus = true,
                CreatedAt = DateTime.Now
            };

            _context.StallOwners.Add(owner);
            _context.SaveChanges();

            // CREATE STALL (FIXED StallImage issue)
            var stall = new Stall
            {
                StallName = StallName,
                OwnerId = owner.OwnerId,
                Cuisine = "General",
                Contact = PhoneNumber,
                StallImage = "default.png", // ✅ IMPORTANT FIX
                Status = true,
                CreatedAt = DateTime.Now
            };

            _context.Stalls.Add(stall);
            _context.SaveChanges();

            return RedirectToAction("Login");
        }

        // ================= LOGIN =================

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string CollegeId, string Password)
        {
            if (string.IsNullOrEmpty(CollegeId))
            {
                ViewData["CollegeIdError"] = "Email is required.";
                return View();
            }

            if (string.IsNullOrEmpty(Password))
            {
                ViewData["PasswordError"] = "Password is required.";
                return View();
            }

            string loginId = CollegeId.Trim().ToLower();
            string hashedPassword = HashPassword(Password);

            // ===== ADMIN LOGIN =====
            if (loginId == "admin@123" && Password == "admin123")
            {
                HttpContext.Session.SetString("AdminName", "Admin");
                return RedirectToAction("Dashboard", "Admin");
            }

            // ===== STALL OWNER LOGIN =====
            var stallOwner = _context.StallOwners
                .FirstOrDefault(s => s.Email.ToLower() == loginId);

            if (stallOwner != null &&
                (stallOwner.PasswordHash == hashedPassword || stallOwner.PasswordHash == Password))
            {
                HttpContext.Session.Clear(); // Crucial: clear any previously cached stall sessions before assigning
                
                HttpContext.Session.SetInt32("OwnerId", stallOwner.OwnerId);
                HttpContext.Session.SetString("OwnerName", stallOwner.FullName ?? "Owner");

                var stall = _context.Stalls.FirstOrDefault(s => s.OwnerId == stallOwner.OwnerId);

                if (stall != null)
                {
                    HttpContext.Session.SetInt32("StallId", stall.StallId);
                    HttpContext.Session.SetString("SessionStallName", stall.StallName);
                }

                return RedirectToAction("Dashboard", "Stall");
            }

            // ===== STUDENT LOGIN =====
            var student = _context.Students
                .FirstOrDefault(s => s.Email.ToLower() == loginId);

            if (student != null &&
                (student.PasswordHash == hashedPassword || student.PasswordHash == Password))
            {
                HttpContext.Session.Clear(); // Crucial: clear any previously cached user sessions
                
                HttpContext.Session.SetInt32("StudentId", student.StudentId);
                HttpContext.Session.SetString("StudentName", student.FullName ?? "Student");

                return RedirectToAction("Dashboard", "Student");
            }

            ViewData["PasswordError"] = "Invalid login credentials.";
            return View();
        }

        // ================= HASH PASSWORD =================

        private string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        // ================= LOGOUT =================

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}