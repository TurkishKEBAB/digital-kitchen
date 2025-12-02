using System;
using Kiler.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Kiler.Controllers
{
	public class AppController : Controller
	{
		private bool IsAuthorized => HttpContext.Session.GetString("IsLoggedIn") == "true";

		private IActionResult RequireAuth(Func<IActionResult> next)
		{
			if (!IsAuthorized)
			{
				return RedirectToAction("Index", "Home");
			}

			return next();
		}

		public IActionResult Dashboard()
		{
			return RequireAuth(() =>
			{
				var model = HomeContentProvider.Create();
				return View(model);
			});
		}

		public IActionResult Recipes()
		{
			return RequireAuth(() => View(HomeContentProvider.Create()));
		}

		public IActionResult DietPlans()
		{
			return RequireAuth(() => View(HomeContentProvider.Create()));
		}

		public IActionResult Categories()
		{
			return RequireAuth(() => View(HomeContentProvider.Create()));
		}

		public IActionResult Assistant()
		{
			return RequireAuth(() => View(HomeContentProvider.Create()));
		}

		public IActionResult RecipeDetail(string id)
		{
			return RequireAuth(() =>
			{
				var recipe = HomeContentProvider.FindRecipe(id);
				if (recipe == null)
				{
					return RedirectToAction(nameof(Recipes));
				}

				return View(recipe);
			});
		}

		public IActionResult Profile()
		{
			return RequireAuth(() => View(HomeContentProvider.Create()));
		}

		public IActionResult AddRecipe()
		{
			return RequireAuth(() => View());
		}
	}
}
