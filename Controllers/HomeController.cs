using System.Linq;
using System.Threading.Tasks;
using Kiler.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Kiler.Controllers
{
	public class HomeController : Controller
	{
		private readonly ILogger<HomeController> _logger;
		private readonly KilerContext _context;

		public HomeController(ILogger<HomeController> logger, KilerContext context)
		{
			_logger = logger;
			_context = context;
		}

		private static RecipeCard MapToCard(Recipe recipe)
		{
			return new RecipeCard
			{
				Title = recipe.Title,
				Description = recipe.Description,
				Duration = $"{recipe.CookTime} dk",
				Servings = $"{recipe.Servings} kişi",
				ImagePath = recipe.ImagePath,
				Slug = recipe.Id.ToString()
			};
		}

		public async Task<IActionResult> Index()
		{
			if (HttpContext.Session.GetString("IsLoggedIn") == "true")
			{
				return RedirectToAction("Dashboard", "App");
			}

			var model = HomeContentProvider.Create();
			var latestRecipes = await _context.Recipes
				.AsNoTracking()
				.OrderByDescending(r => r.CreatedAt)
				.Take(3)
				.ToListAsync();

			if (latestRecipes.Any())
			{
				model.FeaturedRecipes = latestRecipes
					.Select(MapToCard)
					.ToList();
			}

			return View(model);
		}

		public IActionResult Privacy()
		{
			return View();
		}

		[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
		public IActionResult Error()
		{
			return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
		}
	}
}
