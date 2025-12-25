using System;
using System.ComponentModel.DataAnnotations;

namespace Kiler.Models
{
	public class RecipeComment
	{
		public int Id { get; set; }

		public int RecipeId { get; set; }

		[Required]
		[StringLength(100)]
		public string Author { get; set; } = string.Empty;

		[Required]
		[StringLength(1000)]
		public string Content { get; set; } = string.Empty;

		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

		public Recipe? Recipe { get; set; }
	}
}
