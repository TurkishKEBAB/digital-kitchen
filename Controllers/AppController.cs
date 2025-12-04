using System;
using Kiler.Attributes;
using Kiler.Helpers;
using Kiler.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Kiler.Controllers
{
	[Authorize]
	public class AppController : Controller
	{
		public IActionResult Dashboard()
		{
			var model = HomeContentProvider.Create();
			ViewBag.UserName = AuthorizationHelper.GetUserName(HttpContext);
			ViewBag.UserRole = AuthorizationHelper.GetUserRole(HttpContext);
			return View(model);
		}

		public IActionResult Recipes()
		{
			return View(HomeContentProvider.Create());
		}

		public IActionResult DietPlans()
		{
			return View(HomeContentProvider.Create());
		}

		public IActionResult Categories()
		{
			return View(HomeContentProvider.Create());
		}

		public IActionResult Assistant()
		{
			return View(HomeContentProvider.Create());
		}

		public IActionResult RecipeDetail(string id)
		{
			var recipe = HomeContentProvider.FindRecipe(id);
			if (recipe == null)
			{
				return RedirectToAction(nameof(Recipes));
			}

			return View(recipe);
		}

		public IActionResult Profile()
		{
			ViewBag.UserName = AuthorizationHelper.GetUserName(HttpContext);
			ViewBag.UserEmail = AuthorizationHelper.GetUserEmail(HttpContext);
			return View();
		}

		public IActionResult AddRecipe()
		{
			return View();
		}
	}
}
