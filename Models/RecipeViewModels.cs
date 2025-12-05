using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Kiler.Models
{
	public class RecipeFormModel
	{
		[Required]
		[StringLength(200)]
		public string Title { get; set; } = string.Empty;

		[Required]
		public string Description { get; set; } = string.Empty;

		[Range(1, int.MaxValue)]
		public int CookTime { get; set; }

		[Range(1, int.MaxValue)]
		public int Servings { get; set; }

		public IFormFile? Image { get; set; }

		[Required]
		[StringLength(100)]
		public string Category { get; set; } = string.Empty;

		public List<string> DietTags { get; set; } = new();

		public List<string> Ingredients { get; set; } = new();

		public List<string> Steps { get; set; } = new();
	}

	public class RecipeDetailViewModel
	{
		public Recipe Recipe { get; set; } = new Recipe();

		public IReadOnlyList<Ingredient> Ingredients { get; set; } = Array.Empty<Ingredient>();

		public IReadOnlyList<RecipeStep> Steps { get; set; } = Array.Empty<RecipeStep>();

		public IReadOnlyList<RecipeComment> Comments { get; set; } = Array.Empty<RecipeComment>();

		public string OwnerName { get; set; } = string.Empty;
	}
}
