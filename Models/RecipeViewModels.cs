using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Kiler.Models
{
	public class RecipeFormModel
	{
		[Required(ErrorMessage = "Tarif başlığı zorunludur.")]
		[StringLength(100, MinimumLength = 3, ErrorMessage = "Başlık 3-100 karakter arasında olmalıdır.")]
		public string Title { get; set; } = string.Empty;

		[Required(ErrorMessage = "Açıklama zorunludur.")]
		[StringLength(1000, MinimumLength = 10, ErrorMessage = "Açıklama 10-1000 karakter arasında olmalıdır.")]
		public string Description { get; set; } = string.Empty;

		[Required(ErrorMessage = "Pişirme süresi zorunludur.")]
		[Range(1, 1440, ErrorMessage = "Pişirme süresi 1 ile 1440 dakika arasında olmalıdır.")]
		public int CookTime { get; set; }

		[Required(ErrorMessage = "Kişi sayısı zorunludur.")]
		[Range(1, 50, ErrorMessage = "Kişi sayısı 1 ile 50 arasında olmalıdır.")]
		public int Servings { get; set; }

		public IFormFile? Image { get; set; }

		[Required(ErrorMessage = "Kategori seçimi zorunludur.")]
		[StringLength(100, ErrorMessage = "Kategori değeri geçersiz.")]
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
