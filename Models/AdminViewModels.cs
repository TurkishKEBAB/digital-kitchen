using System.Collections.Generic;

namespace Kiler.Models
{
	public class AdminRecipe
	{
		public int Id { get; set; }
		public string Title { get; set; } = string.Empty;
		public string Author { get; set; } = string.Empty;
		public string Category { get; set; } = string.Empty;
		public string Status { get; set; } = string.Empty;
		public string SubmittedAt { get; set; } = string.Empty;
		public string LastUpdated { get; set; } = string.Empty;
		public string ImagePath { get; set; } = string.Empty;
		public string Reason { get; set; } = string.Empty;
	}

	public class AdminUser
	{
		public string Id { get; set; } = string.Empty;
		public string Name { get; set; } = string.Empty;
		public string Email { get; set; } = string.Empty;
		public string Role { get; set; } = string.Empty;
		public string Status { get; set; } = string.Empty;
		public string LastLogin { get; set; } = string.Empty;
	}

	public class AdminCategory
	{
		public string Name { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
		public string Status { get; set; } = string.Empty;
		public string CreatedAt { get; set; } = string.Empty;
	}

	public class AdminDashboardViewModel
	{
		public string ActiveMenu { get; set; } = string.Empty;
		public IEnumerable<AdminRecipe> Recipes { get; set; } = new List<AdminRecipe>();
		public IEnumerable<AdminUser> Users { get; set; } = new List<AdminUser>();
		public IEnumerable<AdminCategory> Categories { get; set; } = new List<AdminCategory>();
	}
}
