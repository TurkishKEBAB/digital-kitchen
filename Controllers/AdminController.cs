using Kiler.Attributes;
using Kiler.Helpers;
using Kiler.Models;
using Microsoft.AspNetCore.Mvc;

namespace Kiler.Controllers
{
	[EditorOnly]
	public class AdminController : Controller
	{
		private AdminDashboardViewModel BuildModel(string menu)
		{
			return new AdminDashboardViewModel
			{
				ActiveMenu = menu,
				Recipes = new List<AdminRecipe>
				{
					new AdminRecipe { Title = "Spicy Chicken Curry", Author = "Chef Anna", Category = "Ana Yemek", Status = "Pending", SubmittedAt = "2023-10-26 14:30", LastUpdated = "2023-10-26 14:30", ImagePath = "/images/recipes/tavuksote.png", Reason = "Eksik bilgi" },
					new AdminRecipe { Title = "Vegan Lentil Soup", Author = "Healthy Eats", Category = "Çorba", Status = "Approved", SubmittedAt = "2023-10-25 10:15", LastUpdated = "2023-11-01 08:10", ImagePath = "/images/recipes/merco.jpg", Reason = "Görsel kalitesi" },
					new AdminRecipe { Title = "Chocolate Lava Cake", Author = "Sweet Tooth", Category = "Tatlı", Status = "Rejected", SubmittedAt = "2023-10-24 18:00", LastUpdated = "2023-10-24 18:00", ImagePath = "/images/recipes/mücver.png", Reason = "İçerik kopya" },
					new AdminRecipe { Title = "Domatesli Makarna", Author = "Pasta Lover", Category = "Makarnalar", Status = "Approved", SubmittedAt = "2023-10-22 16:45", LastUpdated = "2023-11-02 09:00", ImagePath = "/images/recipes/makarna.png", Reason = "Uygunsuz içerik" }
				},
				Users = new List<AdminUser>
				{
					new AdminUser { Id = "#001", Name = "John Doe", Email = "john@example.com", Role = "Admin", Status = "Active", LastLogin = "2023-10-26 10:30" },
					new AdminUser { Id = "#002", Name = "Jane Smith", Email = "jane@example.com", Role = "Editor", Status = "Active", LastLogin = "2023-10-25 04:15" },
					new AdminUser { Id = "#003", Name = "Peter Jones", Email = "peter@example.com", Role = "Viewer", Status = "Inactive", LastLogin = "2023-09-10 11:00" },
					new AdminUser { Id = "#004", Name = "Alice Brown", Email = "alice@example.com", Role = "Customer", Status = "Active", LastLogin = "2023-10-26 09:00" }
				},
				Categories = new List<AdminCategory>
				{
					new AdminCategory { Name = "Ana Yemek", Description = "Tüm ana yemekler", Status = "Aktif", CreatedAt = "15.03.2023" },
					new AdminCategory { Name = "Tatlı", Description = "Tatlı ve şekerli", Status = "Aktif", CreatedAt = "10.03.2023" },
					new AdminCategory { Name = "Yeşillik", Description = "Salata ve yeşil tabaklar", Status = "Pasif", CreatedAt = "01.03.2023" },
					new AdminCategory { Name = "Çorba", Description = "Sıcak-soğuk çorba", Status = "Aktif", CreatedAt = "20.02.2023" }
				}
			};
		}

		public IActionResult Dashboard()
		{
			ViewBag.UserRole = AuthorizationHelper.GetUserRole(HttpContext);
			ViewBag.UserName = AuthorizationHelper.GetUserName(HttpContext);
			ViewData["AdminActive"] = "Dashboard";
			return View("Dashboard", BuildModel("Dashboard"));
		}

		public IActionResult Pending()
		{
			ViewData["AdminActive"] = "Pending";
			return View("RecipesPending", BuildModel("Pending"));
		}

		public IActionResult Approved()
		{
			ViewData["AdminActive"] = "Approved";
			return View("RecipesApproved", BuildModel("Approved"));
		}

		public IActionResult Rejected()
		{
			ViewData["AdminActive"] = "Rejected";
			return View("RecipesRejected", BuildModel("Rejected"));
		}

		public IActionResult All()
		{
			ViewData["AdminActive"] = "All";
			return View("RecipesAll", BuildModel("All"));
		}

		public IActionResult Users()
		{
			ViewData["AdminActive"] = "Users";
			return View("Users", BuildModel("Users"));
		}

		public IActionResult Categories()
		{
			ViewData["AdminActive"] = "Categories";
			return View("Categories", BuildModel("Categories"));
		}

		public IActionResult Settings()
		{
			ViewData["AdminActive"] = "Settings";
			return View("Settings", BuildModel("Settings"));
		}
	}
}
