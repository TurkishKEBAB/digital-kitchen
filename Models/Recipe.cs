using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Kiler.Models
{
	public class Recipe
	{
		public int Id { get; set; }

		[Required]
		[StringLength(200)]
		public string Title { get; set; } = string.Empty;

		[Required]
		public string Description { get; set; } = string.Empty;

		[StringLength(500)]
		public string ImagePath { get; set; } = string.Empty;

		[Range(1, int.MaxValue)]
		public int CookTime { get; set; }

		[Range(1, int.MaxValue)]
		public int Servings { get; set; }

		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

		[Required]
		[StringLength(100)]
		public string Category { get; set; } = string.Empty;

		[StringLength(200)]
		public string? DietTags { get; set; }

		public int UserId { get; set; }

		public List<Ingredient> Ingredients { get; set; } = new();

		public List<RecipeStep> Steps { get; set; } = new();

		public List<RecipeComment> Comments { get; set; } = new();

		[StringLength(50)]
		public string AdminStatus { get; set; } = "Pending";

		[StringLength(500)]
		public string? AdminRejectionReason { get; set; }
	}
}
