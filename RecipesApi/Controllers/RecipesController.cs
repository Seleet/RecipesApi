using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipesApi.Data;
using RecipesApi.Models;

namespace RecipesApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecipesController : ControllerBase
    {
        private readonly RecipesDbContext _context;

        public RecipesController(RecipesDbContext context)
        {
            _context = context;
        }

        // GET: api/recipes
        // Hämtar alla recept + deras kök + ingredienser
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Recipe>>> GetAll()
        {
            var recipes = await _context.Recipes
                .Include(r => r.Cuisine)
                .Include(r => r.RecipeIngredients)
                    .ThenInclude(ri => ri.Ingredient)
                .ToListAsync();

            return recipes;
        }

        // GET: api/recipes/1
        [HttpGet("{id}")]
        public async Task<ActionResult<Recipe>> GetById(int id)
        {
            var recipe = await _context.Recipes
                .Include(r => r.Cuisine)
                .Include(r => r.RecipeIngredients)
                    .ThenInclude(ri => ri.Ingredient)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (recipe == null)
                return NotFound();

            return recipe;
        }

        // En enkel DTO för att skapa recept + ingredienser i ett anrop
        public class CreateRecipeDto
        {
            public string Name { get; set; } = string.Empty;
            public int CuisineId { get; set; }

            public List<IngredientItemDto> Ingredients { get; set; } = new();
        }

        public class IngredientItemDto
        {
            public int IngredientId { get; set; }
            public decimal Quantity { get; set; }
            public string Unit { get; set; } = string.Empty;
        }

        // POST: api/recipes
        [HttpPost]
        public async Task<ActionResult<Recipe>> Create(CreateRecipeDto dto)
        {
            var recipe = new Recipe
            {
                Name = dto.Name,
                CuisineId = dto.CuisineId
            };

            // Lägg till kopplingar till ingredienser
            foreach (var item in dto.Ingredients)
            {
                recipe.RecipeIngredients.Add(new RecipeIngredient
                {
                    IngredientId = item.IngredientId,
                    Quantity = item.Quantity,
                    Unit = item.Unit
                });
            }

            _context.Recipes.Add(recipe);
            await _context.SaveChangesAsync();

            // Ladda om med Include så vi får med navigation properties i svaret
            var createdRecipe = await _context.Recipes
                .Include(r => r.Cuisine)
                .Include(r => r.RecipeIngredients)
                    .ThenInclude(ri => ri.Ingredient)
                .FirstAsync(r => r.Id == recipe.Id);

            return CreatedAtAction(nameof(GetById), new { id = recipe.Id }, createdRecipe);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var recipe = await _context.Recipes.FindAsync(id);

            if (recipe == null)
                return NotFound();

            _context.Recipes.Remove(recipe);
            await _context.SaveChangesAsync();

            return NoContent();
        }

    }
}
