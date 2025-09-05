using FoodDeliveryAPI;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace FoodAPI
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
            _context.Database.EnsureCreated(); // ensures DB exists
        }

        [HttpPost("Signup")]
        public IActionResult Signup([FromForm] User user)
        {
            if (_context.Users.Any(u => u.Email == user.Email))
                return BadRequest(new { message = "Email already exists" });

            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok(new { message = "Signup successful!", userId = user.Id });
        }

        [HttpPost("Login")]
        public IActionResult Login([FromForm] string email, [FromForm] string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
            if (user == null)
                return BadRequest(new { message = "Invalid credentials" });

            return Ok(new { message = "Login successful!", userId = user.Id, fullName = user.FullName });
        }

        [HttpGet("AllUsers")]
        public IActionResult AllUsers()
        {
            var users = _context.Users.ToList();
            return Ok(users);
        }

       
    }
}
