using FoodAPI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodDeliveryAPI
{
    [ApiController]
    [Route("[controller]")]
    public class SpecialsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SpecialsController(AppDbContext context)
        {
            _context = context;
            _context.Database.EnsureCreated();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var specials = await _context.Specials.ToListAsync();
            return Ok(specials);
        }
    }

    [ApiController]
    [Route("[controller]")]
    public class PopularItemsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PopularItemsController(AppDbContext context)
        {
            _context = context;
            _context.Database.EnsureCreated();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _context.PopularItems.ToListAsync();
            return Ok(items);
        }
    }

    [ApiController]
    [Route("[controller]")]
    public class GalleryController : ControllerBase
    {
        private readonly AppDbContext _context;

        public GalleryController(AppDbContext context)
        {
            _context = context;
            _context.Database.EnsureCreated();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var galleries = await _context.GalleryItems.ToListAsync();
            return Ok(galleries);
        }
    }

    [ApiController]
    [Route("[controller]")]
    public class ReviewsController : ControllerBase
    {
        private readonly AppDbContext _context;


        public ReviewsController(AppDbContext context)
        {
            _context = context;
            _context.Database.EnsureCreated();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var reviews = await _context.Reviews.ToListAsync();
            return Ok(reviews);
        }
    }
}
