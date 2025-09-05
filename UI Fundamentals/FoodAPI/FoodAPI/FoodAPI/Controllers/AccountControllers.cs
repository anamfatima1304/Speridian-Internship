using FoodAPI.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace FoodAPI
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Login(string emailOrUsername, string password)
        {
            var user = _context.Users.FirstOrDefault(u =>
                (u.Email == emailOrUsername || u.FullName == emailOrUsername) && u.Password == password);

            if (user != null)
            {
                HttpContext.Session.SetString("UserName", user.FullName);
                return Json(new { success = true, message = "Login successful!" });
            }
            return Json(new { success = false, message = "Invalid credentials!" });
        }

        [HttpPost]
        public IActionResult Signup(string fullName, string email, string password, string confirmPassword)
        {
            if (password != confirmPassword)
                return Json(new { success = false, message = "Passwords do not match!" });

            if (_context.Users.Any(u => u.Email == email))
                return Json(new { success = false, message = "Email already registered!" });

            var newUser = new User
            {
                FullName = fullName,
                Email = email,
                Password = password
            };
            _context.Users.Add(newUser);
            _context.SaveChanges();

            return Json(new { success = true, message = "Signup successful!" });
        }
    }
}
