using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Kiler.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Kiler.Controllers
{
    public class AppController : Controller
    {
        private readonly KilerContext _context;
        private readonly IWebHostEnvironment _environment;

        public AppController(KilerContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

		private bool IsAuthorized => HttpContext.Session.GetString("IsLoggedIn") == "true";

        private IActionResult RequireAuth(Func<IActionResult> next)
        {
            if (!IsAuthorized)
            {
                return RedirectToAction("Index", "Home");
            }

            EnsureUserId();
            return next();
        }

        private Task<IActionResult> RequireAuthAsync(Func<Task<IActionResult>> next)
        {
            if (!IsAuthorized)
            {
                return Task.FromResult<IActionResult>(RedirectToAction("Index", "Home"));
            }

            EnsureUserId();
            return next();
        }

        private int EnsureUserId()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId.HasValue)
            {
                return userId.Value;
            }

            var generatedId = Math.Abs(HashCode.Combine(HttpContext.Session.Id));
            HttpContext.Session.SetInt32("UserId", generatedId);
            return generatedId;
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

        private static RecipeCard MapToDietCard(Recipe recipe)
        {
            var firstTag = string.IsNullOrWhiteSpace(recipe.DietTags)
                ? string.Empty
                : recipe.DietTags.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim()).FirstOrDefault() ?? string.Empty;

            return new RecipeCard
            {
                Title = recipe.Title,
                Description = recipe.Description,
                Duration = $"{recipe.CookTime} dk",
                Servings = $"{recipe.Servings} kişi",
                ImagePath = recipe.ImagePath,
                Badge = firstTag,
                Slug = recipe.Id.ToString()
            };
        }

        private async Task<HomePageViewModel> BuildHomeModelAsync(IQueryable<Recipe> queryable, int? take = null)
        {
            var baseModel = HomeContentProvider.Create();
            IQueryable<Recipe> recipes = queryable
                .AsNoTracking()
                .OrderByDescending(r => r.CreatedAt);

            if (take.HasValue)
            {
                recipes = recipes.Take(take.Value);
            }

            var recipeList = await recipes.ToListAsync();

            baseModel.FeaturedRecipes = recipeList
                .Select(MapToCard)
                .ToList();

            var dietRecipes = await _context.Recipes
                .AsNoTracking()
                .Where(r => !string.IsNullOrWhiteSpace(r.DietTags))
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            if (dietRecipes.Any())
            {
                baseModel.SpecialDietRecipes = dietRecipes
                    .Take(3)
                    .Select(MapToDietCard)
                    .ToList();

                var dietPlans = dietRecipes
                    .SelectMany(r => r.DietTags!.Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(t => t.Trim()))
                    .GroupBy(tag => tag)
                    .Select(g => new DietPlan
                    {
                        Title = g.Key,
                        Description = $"{g.Count()} tarif",
                        Badge = g.Key
                    })
                    .OrderByDescending(d => d.Description)
                    .ToList();

                baseModel.SpecialDiets = dietPlans;
            }

            var categoryCounts = await queryable
                .AsNoTracking()
                .GroupBy(r => r.Category)
                .Select(g => new CategoryCard
                {
					Title = g.Key,
					RecipeCount = g.Count()
				})
				.OrderByDescending(c => c.RecipeCount)
				.ToListAsync();

			if (categoryCounts.Any())
			{
				baseModel.PopularCategories = categoryCounts;
			}

			return baseModel;
		}

        public async Task<IActionResult> Dashboard()
        {
            return await RequireAuthAsync(async () =>
            {
                var model = await BuildHomeModelAsync(_context.Recipes, 3);
                return View(model);
            });
        }

        public async Task<IActionResult> Recipes(string? category)
        {
            return await RequireAuthAsync(async () =>
            {
                IQueryable<Recipe> query = _context.Recipes;
				if (!string.IsNullOrWhiteSpace(category))
				{
					query = query.Where(r => r.Category == category);
				}

				var model = await BuildHomeModelAsync(query);
				ViewBag.SelectedCategory = category ?? string.Empty;
				return View(model);
            });
        }

		public async Task<IActionResult> DietPlans(string? diet)
		{
			return await RequireAuthAsync(async () =>
			{
				var baseModel = HomeContentProvider.Create();

				var dietRecipesAll = await _context.Recipes
					.AsNoTracking()
					.Where(r => !string.IsNullOrWhiteSpace(r.DietTags))
					.ToListAsync();

				var allTagList = dietRecipesAll
					.SelectMany(r => r.DietTags!.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim()))
					.Distinct()
					.OrderBy(t => t)
					.ToList();

				IEnumerable<Recipe> dietRecipes = dietRecipesAll;

				if (!string.IsNullOrWhiteSpace(diet))
				{
					dietRecipes = dietRecipes.Where(r =>
						(r.DietTags ?? string.Empty)
							.Split(',', StringSplitOptions.RemoveEmptyEntries)
							.Select(t => t.Trim())
							.Any(t => string.Equals(t, diet, StringComparison.OrdinalIgnoreCase)));
					ViewBag.SelectedDiet = diet;
				}
				else
				{
					ViewBag.SelectedDiet = string.Empty;
				}

				dietRecipes = dietRecipes.OrderByDescending(r => r.CreatedAt);

				baseModel.SpecialDietRecipes = dietRecipes
					.Select(MapToDietCard)
					.ToList();

				baseModel.SpecialDiets = allTagList
					.Select(tag => new DietPlan
					{
						Title = tag,
						Description = tag,
						Badge = tag
					})
					.ToList();

				return View(baseModel);
			});
		}

        public IActionResult Categories()
        {
            return RequireAuth(() => View(HomeContentProvider.Create()));
        }

        public IActionResult Assistant()
        {
            return RequireAuth(() => View(HomeContentProvider.Create()));
        }

		public async Task<IActionResult> RecipeDetail(int id)
		{
			return await RequireAuthAsync(async () =>
			{
				var recipe = await _context.Recipes
					.Include(r => r.Ingredients)
					.Include(r => r.Steps)
					.Include(r => r.Comments)
					.AsNoTracking()
					.FirstOrDefaultAsync(r => r.Id == id);

				if (recipe == null)
				{
                    return RedirectToAction(nameof(Recipes));
                }

                ViewBag.IsOwner = recipe.UserId == EnsureUserId();

                var model = new RecipeDetailViewModel
                {
                    Recipe = recipe,
                    Ingredients = recipe.Ingredients.OrderBy(i => i.Id).ToList(),
                    Steps = recipe.Steps.OrderBy(s => s.Id).ToList(),
                    Comments = recipe.Comments.OrderByDescending(c => c.CreatedAt).ToList()
                };

                return View(model);
            });
        }

		public async Task<IActionResult> Profile()
		{
			return await RequireAuthAsync(async () =>
			{
				var userId = EnsureUserId();
				var model = await BuildHomeModelAsync(_context.Recipes.Where(r => r.UserId == userId));
				return View(model);
			});
		}

		[HttpGet]
		public IActionResult RecipeCreate()
		{
			return RequireAuth(() => View("AddRecipe", new RecipeFormModel()));
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
        public async Task<IActionResult> RecipeCreate(RecipeFormModel form)
        {
            return await RequireAuthAsync(async () =>
            {
                if (form.Ingredients.Count == 0)
				{
					form.Ingredients.Add(string.Empty);
				}

				if (form.Steps.Count == 0)
				{
					form.Steps.Add(string.Empty);
				}

				var cleanedIngredients = form.Ingredients.Where(i => !string.IsNullOrWhiteSpace(i)).Select(i => i.Trim()).ToList();
				var cleanedSteps = form.Steps.Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()).ToList();

				if (!cleanedIngredients.Any())
				{
					ModelState.AddModelError(nameof(form.Ingredients), "En az bir malzeme ekleyin.");
				}

				if (!cleanedSteps.Any())
				{
					ModelState.AddModelError(nameof(form.Steps), "En az bir adım ekleyin.");
				}

				if (!ModelState.IsValid)
                {
                    return View("AddRecipe", form);
                }

                var recipe = new Recipe
                {
                    Title = form.Title,
                    Description = form.Description,
                    CookTime = form.CookTime,
                    Servings = form.Servings,
                    Category = form.Category,
                    DietTags = form.DietTags != null ? string.Join(",", form.DietTags) : null,
                    UserId = EnsureUserId(),
                    CreatedAt = DateTime.UtcNow
                };

				if (form.Image != null && form.Image.Length > 0)
				{
					var uploadsRoot = Path.Combine(_environment.WebRootPath, "uploads", "recipes");
					Directory.CreateDirectory(uploadsRoot);
					var fileName = $"{Guid.NewGuid()}{Path.GetExtension(form.Image.FileName)}";
					var filePath = Path.Combine(uploadsRoot, fileName);
					await using var stream = System.IO.File.Create(filePath);
					await form.Image.CopyToAsync(stream);
					recipe.ImagePath = $"/uploads/recipes/{fileName}";
				}

				recipe.Ingredients = cleanedIngredients.Select(name => new Ingredient { Name = name }).ToList();
				recipe.Steps = cleanedSteps.Select(desc => new RecipeStep { Description = desc }).ToList();

				_context.Recipes.Add(recipe);
				await _context.SaveChangesAsync();

				return RedirectToAction(nameof(Profile));
			});
		}

		public IActionResult AddRecipe()
		{
			return RequireAuth(() => View("AddRecipe", new RecipeFormModel()));
		}

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            return await RequireAuthAsync(async () =>
            {
                var userId = EnsureUserId();
                var recipe = await _context.Recipes
                    .Include(r => r.Ingredients)
                    .Include(r => r.Steps)
                    .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

                if (recipe == null) return RedirectToAction(nameof(Profile));

                var model = new RecipeFormModel
                {
                    Title = recipe.Title,
                    Description = recipe.Description,
                    CookTime = recipe.CookTime,
                    Servings = recipe.Servings,
                    Category = recipe.Category,
                    DietTags = string.IsNullOrWhiteSpace(recipe.DietTags) ? new List<string>() : recipe.DietTags.Split(',').ToList(),
                    Ingredients = recipe.Ingredients.OrderBy(i => i.Id).Select(i => i.Name).ToList(),
                    Steps = recipe.Steps.OrderBy(s => s.Id).Select(s => s.Description).ToList()
                };

                ViewBag.RecipeId = recipe.Id;
                ViewBag.ImagePath = recipe.ImagePath;

                return View("Edit", model);
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RecipeFormModel form)
        {
            return await RequireAuthAsync(async () =>
            {
                var userId = EnsureUserId();
                var recipe = await _context.Recipes
                    .Include(r => r.Ingredients)
                    .Include(r => r.Steps)
                    .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

                if (recipe == null) return RedirectToAction(nameof(Profile));

                var cleanedIngredients = form.Ingredients.Where(i => !string.IsNullOrWhiteSpace(i)).ToList();
                var cleanedSteps = form.Steps.Where(s => !string.IsNullOrWhiteSpace(s)).ToList();

                if (!cleanedIngredients.Any())
                    ModelState.AddModelError("Ingredients", "En az bir malzeme ekleyin.");

                if (!cleanedSteps.Any())
                    ModelState.AddModelError("Steps", "En az bir adım ekleyin.");

                if (!ModelState.IsValid)
                {
                    ViewBag.RecipeId = id;
                    ViewBag.ImagePath = recipe.ImagePath;
                    return View("Edit", form);
                }

                recipe.Title = form.Title;
                recipe.Description = form.Description;
                recipe.CookTime = form.CookTime;
                recipe.Servings = form.Servings;
                recipe.Category = form.Category;
                recipe.DietTags = form.DietTags != null ? string.Join(",", form.DietTags) : null;

                _context.Ingredients.RemoveRange(recipe.Ingredients);
                _context.RecipeSteps.RemoveRange(recipe.Steps);

                recipe.Ingredients = cleanedIngredients
                    .Select(name => new Ingredient { Name = name, RecipeId = recipe.Id })
                    .ToList();

                recipe.Steps = cleanedSteps
                    .Select(desc => new RecipeStep { Description = desc, RecipeId = recipe.Id })
                    .ToList();

                if (form.Image != null)
                {
                    var uploadsRoot = Path.Combine(_environment.WebRootPath, "uploads", "recipes");
                    Directory.CreateDirectory(uploadsRoot);
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(form.Image.FileName)}";
                    var filePath = Path.Combine(uploadsRoot, fileName);
                    await using var stream = System.IO.File.Create(filePath);
                    await form.Image.CopyToAsync(stream);
                    recipe.ImagePath = $"/uploads/recipes/{fileName}";
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Profile));
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int id, string content, string? author = null)
        {
            return await RequireAuthAsync(async () =>
            {
                var recipe = await _context.Recipes.FirstOrDefaultAsync(r => r.Id == id);
                if (recipe == null)
                {
                    return RedirectToAction(nameof(Recipes));
                }

                if (string.IsNullOrWhiteSpace(content))
                {
                    return RedirectToAction(nameof(RecipeDetail), new { id });
                }

                var commenter = string.IsNullOrWhiteSpace(author)
                    ? $"Kiler Kullanıcısı #{EnsureUserId()}"
                    : author.Trim();

                _context.RecipeComments.Add(new RecipeComment
                {
                    RecipeId = recipe.Id,
                    Author = commenter,
                    Content = content.Trim()
                });

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(RecipeDetail), new { id });
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            return await RequireAuthAsync(async () =>
            {
                var userId = EnsureUserId();
                var recipe = await _context.Recipes.FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

                if (recipe != null)
                {
                    _context.Recipes.Remove(recipe);
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Profile));
            });
        }
    }
}
