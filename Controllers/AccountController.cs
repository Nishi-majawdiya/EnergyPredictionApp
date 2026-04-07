using EnergyPredictionApp.Models;
using EnergyPredictionApp.Data;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace EnergyPredictionApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ GET: Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // ✅ POST: Register
        [HttpPost]
        public IActionResult Register(User user)
        {
            if (user == null)
                return View();

            // 🔥 CHECK: Email already exists?
            var existingUser = _context.Users
                .FirstOrDefault(x => x.Email == user.Email && !x.IsDeleted);

            if (existingUser != null)
            {
                ViewBag.Error = "⚠️ Email already registered!";
                return View();
            }

            user.CreatedBy = user.Email;
            user.CreatedDate = DateTime.Now;
            user.UpdatedBy = null;
            user.UpdatedDate = null;
            user.IsDeleted = false;

            _context.Users.Add(user);
            _context.SaveChanges();

            return RedirectToAction("Login");
        }
        // ✅ GET: Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // ✅ POST: Login
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = _context.Users
                .FirstOrDefault(x => x.Email == email && x.Password == password && !x.IsDeleted);

            if (user != null)
            {
                // 🔥 SESSION SET (MOST IMPORTANT)
                HttpContext.Session.SetString("UserEmail", user.Email);

                return RedirectToAction("Dashboard", "Home");
            }

            ViewBag.Error = "Invalid Credentials ❌";
            return View();
        }

        // ✅ LOGOUT
        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // 🔥 session clear
            return RedirectToAction("Login");
        }
    }
}