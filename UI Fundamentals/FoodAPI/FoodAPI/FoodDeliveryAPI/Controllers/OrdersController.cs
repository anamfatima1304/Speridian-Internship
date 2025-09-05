using FoodAPI;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace FoodDeliveryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OrdersController(AppDbContext context)
        {
            _context = context;
            _context.Database.EnsureCreated();
        }

        [HttpPost]
        public IActionResult PlaceOrder([FromBody] Order order)
        {
            // Check if food name exists in Gallery
            var food = _context.GalleryItems.FirstOrDefault(f => f.Title == order.FoodName);
            if (food == null)
            {
                return BadRequest("Food item not found!");
            }

            _context.Orders.Add(order);
            _context.SaveChanges();

            return Ok(new { Message = "Order placed successfully!", OrderId = order.Id });
        }

        [HttpGet]
        public IActionResult GetOrders()
        {
            var orders = _context.Orders.ToList();
            return Ok(orders);
        }


        // UPDATE FULL
        [HttpPut("{id}")]
        public IActionResult UpdateOrder(int id, [FromBody] Order updatedOrder)
        {
            var order = _context.Orders.FirstOrDefault(o => o.Id == id);
            if (order == null) return NotFound("Order not found!");

            order.Name = updatedOrder.Name;
            order.Email = updatedOrder.Email;
            order.PhoneNumber = updatedOrder.PhoneNumber;
            order.FoodName = updatedOrder.FoodName;
            order.Address = updatedOrder.Address;
            order.OrderDate = updatedOrder.OrderDate;

            _context.SaveChanges();
            return Ok(order);
        }

        // UPDATE PARTIAL
        [HttpPatch("{id}")]
        public IActionResult PatchOrder(int id, [FromBody] Order updatedFields)
        {
            var order = _context.Orders.FirstOrDefault(o => o.Id == id);
            if (order == null) return NotFound("Order not found!");

            // Disable automatic validation for this request
            ModelState.Clear();

            if (!string.IsNullOrEmpty(updatedFields.Name))
                order.Name = updatedFields.Name;

            if (!string.IsNullOrEmpty(updatedFields.Email))
                order.Email = updatedFields.Email;

            if (!string.IsNullOrEmpty(updatedFields.PhoneNumber))
                order.PhoneNumber = updatedFields.PhoneNumber;

            if (!string.IsNullOrEmpty(updatedFields.FoodName))
                order.FoodName = updatedFields.FoodName;

            if (!string.IsNullOrEmpty(updatedFields.Address))
                order.Address = updatedFields.Address;

            if (updatedFields.OrderDate != default(DateTime))
                order.OrderDate = updatedFields.OrderDate;

            _context.SaveChanges();
            return Ok(order);
        }


        // DELETE
        [HttpDelete("{id}")]
        public IActionResult DeleteOrder(int id)
        {
            var order = _context.Orders.FirstOrDefault(o => o.Id == id);
            if (order == null) return NotFound("Order not found!");

            _context.Orders.Remove(order);
            _context.SaveChanges();
            return Ok(new { Message = "Order deleted successfully!" });
        }

        // GET a single order by ID
        [HttpGet("{id}")]
        public IActionResult GetOrder(int id)
        {
            var order = _context.Orders.FirstOrDefault(o => o.Id == id);
            if (order == null)
                return NotFound("Order not found!");

            return Ok(order);
        }

    }
}
