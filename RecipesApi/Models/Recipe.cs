namespace RecipesApi.Models
{
    public class Recipe
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // "Pannkakor"

        // Koppling till Cuisine (kök)
        public int CuisineId { get; set; }
        public Cuisine? Cuisine { get; set; }

        // Koppling till ingredienser via mellan-tabell
        public List<RecipeIngredient> RecipeIngredients { get; set; } = new();
    }
}
