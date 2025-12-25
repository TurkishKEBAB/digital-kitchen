using System.Collections.Generic;
using System.Linq;

namespace Kiler.Models
{
	public class RecipeCard
	{
		public string Title { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
		public string Duration { get; set; } = string.Empty;
		public string Servings { get; set; } = string.Empty; //kaç kişilik
		public string ImagePath { get; set; } = string.Empty;
		public string Badge { get; set; } = string.Empty; //etiket
		public string Slug { get; set; } = string.Empty; //unique kimliği
		public string OwnerName { get; set; } = string.Empty;
		public List<string> DietTags { get; set; } = new();
	}

	public class CategoryCard
	{
		public string Title { get; set; } = string.Empty;
		public int RecipeCount { get; set; }
	}

	public class AssistantFeature
	{
		public string Icon { get; set; } = string.Empty;
		public string Title { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
		public string ActionLabel { get; set; } = string.Empty; //e.g., "Learn More"
	}

	public class DietPlan
	{
		public string Title { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
		public string Badge { get; set; } = string.Empty;
	}

	public class HomePageViewModel
	{
		public string HeroTitle { get; set; } = string.Empty;
		public string HeroSubtitle { get; set; } = string.Empty;
		public string HeroButtonLabel { get; set; } = string.Empty;
		public IEnumerable<RecipeCard> FeaturedRecipes { get; set; } = Enumerable.Empty<RecipeCard>();
		public IEnumerable<CategoryCard> PopularCategories { get; set; } = Enumerable.Empty<CategoryCard>();
		public IEnumerable<AssistantFeature> AssistantFeatures { get; set; } = Enumerable.Empty<AssistantFeature>();
		public IEnumerable<DietPlan> SpecialDiets { get; set; } = Enumerable.Empty<DietPlan>();
		public IEnumerable<RecipeCard> SpecialDietRecipes { get; set; } = Enumerable.Empty<RecipeCard>();
	}
}
