using System.ComponentModel.DataAnnotations;

namespace Kiler.Models
{
	public class Ingredient
	{
		public int Id { get; set; }

		public int RecipeId { get; set; }

		[Required]
		[StringLength(300)]
		public string Name { get; set; } = string.Empty;

		public Recipe? Recipe { get; set; }
	}
}
