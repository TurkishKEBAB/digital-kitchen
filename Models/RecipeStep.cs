using System.ComponentModel.DataAnnotations;

namespace Kiler.Models
{
	public class RecipeStep
	{
		public int Id { get; set; }

		public int RecipeId { get; set; }

		[Required]
		public string Description { get; set; } = string.Empty;

		public Recipe? Recipe { get; set; }
	}
}
