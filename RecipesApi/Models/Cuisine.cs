using System.Text.Json.Serialization;

namespace RecipesApi.Models
{
    public class Cuisine
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        [JsonIgnore]   // 🔥 denna gör att "recipes": [null] försvinner
        public List<Recipe> Recipes { get; set; } = new();
    }
}
