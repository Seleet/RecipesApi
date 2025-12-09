using System.Text.Json.Serialization;

namespace RecipesApi.Models
{
    public class Ingredient
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        [JsonIgnore]   // 🔥 vi bryr oss inte om alla recept här
        public List<RecipeIngredient> RecipeIngredients { get; set; } = new();
    }
}
