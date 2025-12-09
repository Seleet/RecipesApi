using System.Text.Json.Serialization;

namespace RecipesApi.Models
{
    public class RecipeIngredient
    {
        public int RecipeId { get; set; }

        [JsonIgnore]   // 🔥 annars går det upp till Recipe igen
        public Recipe? Recipe { get; set; }

        public int IngredientId { get; set; }
        public Ingredient? Ingredient { get; set; }

        public decimal Quantity { get; set; }
        public string Unit { get; set; } = string.Empty;
    }
}
