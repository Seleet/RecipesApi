using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipesApi.Data;
using RecipesApi.Models;

namespace RecipesApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CuisinesController : ControllerBase
    {
        private readonly RecipesDbContext _context;

        public CuisinesController(RecipesDbContext context)
        {
            _context = context;
        }

        // GET: api/cuisines
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cuisine>>> GetAll()
        {
            return await _context.Cuisines.ToListAsync();
        }

        // GET: api/cuisines/1
        [HttpGet("{id}")]
        public async Task<ActionResult<Cuisine>> GetById(int id)
        {
            var cuisine = await _context.Cuisines
                .Include(c => c.Recipes)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cuisine == null)
                return NotFound();

            return cuisine;
        }

        // POST: api/cuisines
        [HttpPost]
        public async Task<ActionResult<Cuisine>> Create(Cuisine cuisine)
        {
            _context.Cuisines.Add(cuisine);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = cuisine.Id }, cuisine);
        }
    }
}
