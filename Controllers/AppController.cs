using System;
using System.Collections.Generic;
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
		private static readonly string[] _allowedImageExtensions = new[] { ".jpg", ".jpeg", ".png" };
		private static readonly string[] _allowedCategories = new[] { "Ana Yemek", "Tatlı", "Çorba", "Salata", "Kahvaltı", "Atıştırmalık" };
		private async Task<List<string>> LoadCategoriesAsync()
		{
			var dbCategories = await _context.Categories
				.AsNoTracking()
				.OrderBy(c => c.Name)
				.Select(c => c.Name)
				.ToListAsync();

			return dbCategories.Any()
				? dbCategories
				: _allowedCategories.OrderBy(c => c).ToList();
		}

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
			if (!userId.HasValue)
			{
				throw new InvalidOperationException("Kullanıcı oturum bilgisi bulunamadı.");
			}

			return userId.Value;
		}

		private string GetSessionFullName()
		{
			var fullName = HttpContext.Session.GetString("FullName");
			if (!string.IsNullOrWhiteSpace(fullName))
			{
				return fullName;
			}

			var fallback = HttpContext.Session.GetString("UserName");
			return string.IsNullOrWhiteSpace(fallback) ? $"Kiler Kullanıcısı #{EnsureUserId()}" : fallback;
		}

		private static bool IsValidImage(IFormFile file)
		{
			if (file == null || string.IsNullOrWhiteSpace(file.FileName))
			{
				return false;
			}

			var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
			var contentType = file.ContentType?.ToLowerInvariant() ?? string.Empty;

			if (!_allowedImageExtensions.Contains(ext) || !contentType.StartsWith("image/"))
			{
				return false;
			}

			return file.Length <= 5 * 1024 * 1024;
		}

		private static List<string> ExtractDietTags(string? rawTags)
		{
			if (string.IsNullOrWhiteSpace(rawTags))
			{
				return new List<string>();
			}

			return rawTags
				.Split(',', StringSplitOptions.RemoveEmptyEntries)
				.Select(t => t.Trim())
				.Where(t => !string.IsNullOrWhiteSpace(t))
				.ToList();
		}

		private static RecipeCard MapToCard(Recipe recipe, string ownerName)
		{
			var tags = ExtractDietTags(recipe.DietTags);
            return new RecipeCard
            {
                Title = recipe.Title,
                Description = recipe.Description,
                Duration = $"{recipe.CookTime} dk",
                Servings = $"{recipe.Servings} kişi",
                ImagePath = recipe.ImagePath,
                Slug = recipe.Id.ToString(),
                OwnerName = ownerName,
				DietTags = tags
            };
		}

		private static RecipeCard MapToDietCard(Recipe recipe, string ownerName)
		{
			var tags = ExtractDietTags(recipe.DietTags);
			var firstTag = tags.FirstOrDefault() ?? string.Empty;

            return new RecipeCard
            {
                Title = recipe.Title,
                Description = recipe.Description,
                Duration = $"{recipe.CookTime} dk",
                Servings = $"{recipe.Servings} kişi",
                ImagePath = recipe.ImagePath,
                Badge = firstTag,
                Slug = recipe.Id.ToString(),
                OwnerName = ownerName,
				DietTags = tags
            };
		}

        private static string ResolveOwnerName(IReadOnlyDictionary<int, string> lookup, int userId)
        {
            if (lookup.TryGetValue(userId, out var name) && !string.IsNullOrWhiteSpace(name))
            {
                return name;
            }

            return $"Kiler Kullanıcısı #{userId}";
        }

        private async Task<Dictionary<int, string>> BuildOwnerLookupAsync(IEnumerable<int> userIds)
        {
            var ids = userIds.Where(id => id > 0).Distinct().ToList();
            if (!ids.Any())
            {
                return new Dictionary<int, string>();
            }

            var users = await _context.Users
                .AsNoTracking()
                .Where(u => ids.Contains(u.Id))
                .ToListAsync();

            return users.ToDictionary(
                u => u.Id,
                u =>
                {
                    var fullName = $"{u.FirstName} {u.LastName}".Trim();
                    return string.IsNullOrWhiteSpace(fullName) ? u.FirstName : fullName;
                });
        }

        private async Task<HomePageViewModel> BuildHomeModelAsync(IQueryable<Recipe> queryable, int? take = null, bool useGlobalCategories = false)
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

			var dietRecipes = await _context.Recipes
				.AsNoTracking()
				.Where(r => !string.IsNullOrWhiteSpace(r.DietTags))
				.OrderByDescending(r => r.CreatedAt)
				.ToListAsync();

			var ownerLookup = await BuildOwnerLookupAsync(
				recipeList.Select(r => r.UserId).Concat(dietRecipes.Select(r => r.UserId)));

			baseModel.FeaturedRecipes = recipeList
				.Select(r => MapToCard(r, ResolveOwnerName(ownerLookup, r.UserId)))
				.ToList();

            if (dietRecipes.Any())
            {
                baseModel.SpecialDietRecipes = dietRecipes
                    .Select(r => MapToDietCard(r, ResolveOwnerName(ownerLookup, r.UserId)))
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

            var categorySource = useGlobalCategories ? _context.Recipes : queryable;
            baseModel.PopularCategories = await BuildCategoryCardsAsync(categorySource);

            return baseModel;
        }

        private async Task<List<CategoryCard>> BuildCategoryCardsAsync(IQueryable<Recipe> queryable)
        {
            var defaultCategories = new[] { "Ana Yemek", "Tatlı", "Çorba", "Salata", "Kahvaltı", "Atıştırmalık" };
            var categoryCounts = await queryable
                .AsNoTracking()
                .GroupBy(r => r.Category)
                .Select(g => new { Category = g.Key, Count = g.Count() })
                .ToListAsync();

            var mergedCategories = defaultCategories
                .Select(c => new CategoryCard { Title = c, RecipeCount = 0 })
                .ToList();

            foreach (var c in categoryCounts)
            {
                if (string.IsNullOrWhiteSpace(c.Category)) continue;

                var existing = mergedCategories
                    .FirstOrDefault(x => string.Equals(x.Title, c.Category, StringComparison.OrdinalIgnoreCase));

                if (existing != null)
                {
                    existing.RecipeCount = c.Count;
                }
                else
                {
                    mergedCategories.Add(new CategoryCard { Title = c.Category, RecipeCount = c.Count });
                }
            }

            return mergedCategories
                .OrderByDescending(c => c.RecipeCount)
                .ThenBy(c => c.Title)
                .ToList();
        }

        public async Task<IActionResult> Dashboard()
        {
            return await RequireAuthAsync(async () =>
            {
                var model = await BuildHomeModelAsync(_context.Recipes);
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

				var useGlobalCategories = !string.IsNullOrWhiteSpace(category);
				var model = await BuildHomeModelAsync(query, null, useGlobalCategories);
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

				var ownerLookup = await BuildOwnerLookupAsync(dietRecipesAll.Select(r => r.UserId));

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

				var orderedRecipes = dietRecipes
					.OrderByDescending(r => r.CreatedAt)
					.ToList();

				baseModel.SpecialDietRecipes = orderedRecipes
					.Select(r => MapToDietCard(r, ResolveOwnerName(ownerLookup, r.UserId)))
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

		public async Task<IActionResult> Categories()
		{
			return await RequireAuthAsync(async () =>
			{
				var model = await BuildHomeModelAsync(_context.Recipes, null, true);
				return View(model);
			});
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

				var ownerName = await _context.Users
					.AsNoTracking()
					.Where(u => u.Id == recipe.UserId)
					.Select(u => $"{u.FirstName} {u.LastName}".Trim())
					.FirstOrDefaultAsync();

				var model = new RecipeDetailViewModel
				{
					Recipe = recipe,
					Ingredients = recipe.Ingredients.OrderBy(i => i.Id).ToList(),
					Steps = recipe.Steps.OrderBy(s => s.Id).ToList(),
					Comments = recipe.Comments.OrderByDescending(c => c.CreatedAt).ToList(),
					OwnerName = string.IsNullOrWhiteSpace(ownerName)
						? $"Kiler Kullanıcısı #{recipe.UserId}"
						: ownerName
				};

				return View(model);
            });
        }

		public async Task<IActionResult> Profile()
		{
			return await RequireAuthAsync(async () =>
			{
				var userId = EnsureUserId();
				ViewBag.UserFullName = GetSessionFullName();
				ViewBag.Categories = await LoadCategoriesAsync();
				var model = await BuildHomeModelAsync(_context.Recipes.Where(r => r.UserId == userId));
				return View(model);
			});
		}

		[HttpGet]
		public async Task<IActionResult> RecipeCreate()
		{
			return await RequireAuthAsync(async () =>
			{
				ViewBag.Categories = await LoadCategoriesAsync();
				return View("AddRecipe", new RecipeFormModel());
			});
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
        public async Task<IActionResult> RecipeCreate(RecipeFormModel form)
        {
            return await RequireAuthAsync(async () =>
            {
				ViewBag.Categories = await LoadCategoriesAsync();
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
				form.Title = form.Title?.Trim() ?? string.Empty;
				form.Description = form.Description?.Trim() ?? string.Empty;
				form.Category = form.Category?.Trim() ?? string.Empty;
				var allowedCategories = new HashSet<string>(ViewBag.Categories as List<string> ?? new List<string>(), StringComparer.OrdinalIgnoreCase);
				foreach (var c in _allowedCategories) allowedCategories.Add(c);

				if (!cleanedIngredients.Any())
				{
					ModelState.AddModelError(nameof(form.Ingredients), "En az bir malzeme ekleyin.");
				}

				if (!cleanedSteps.Any())
				{
					ModelState.AddModelError(nameof(form.Steps), "En az bir adım ekleyin.");
				}

				if (form.Image != null && !IsValidImage(form.Image))
				{
					ModelState.AddModelError(nameof(form.Image), "Lütfen .jpg, .jpeg, .png formatında, en az 300x300 ve 5MB'dan küçük bir görsel yükleyin.");
				}

				if (!allowedCategories.Contains(form.Category))
				{
					ModelState.AddModelError(nameof(form.Category), "Lütfen geçerli bir kategori seçin.");
				}

				if (cleanedIngredients.Any(i => i.Length < 2 || i.Length > 200))
				{
					ModelState.AddModelError(nameof(form.Ingredients), "Her malzeme 2-200 karakter arasında olmalıdır.");
				}

				if (cleanedSteps.Any(s => s.Length < 5 || s.Length > 500))
				{
					ModelState.AddModelError(nameof(form.Steps), "Her adım 5-500 karakter arasında olmalıdır.");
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

		public async Task<IActionResult> AddRecipe()
		{
			return await RequireAuthAsync(async () =>
			{
				ViewBag.Categories = await LoadCategoriesAsync();
				return View("AddRecipe", new RecipeFormModel());
			});
		}

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            return await RequireAuthAsync(async () =>
            {
                var userId = EnsureUserId();
                ViewBag.Categories = await LoadCategoriesAsync();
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
                ViewBag.Categories = await LoadCategoriesAsync();
                var recipe = await _context.Recipes
                    .Include(r => r.Ingredients)
                    .Include(r => r.Steps)
                    .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

                if (recipe == null) return RedirectToAction(nameof(Profile));

                var cleanedIngredients = form.Ingredients.Where(i => !string.IsNullOrWhiteSpace(i)).Select(i => i.Trim()).ToList();
                var cleanedSteps = form.Steps.Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()).ToList();
                form.Title = form.Title?.Trim() ?? string.Empty;
                form.Description = form.Description?.Trim() ?? string.Empty;
                form.Category = form.Category?.Trim() ?? string.Empty;
                var allowedCategories = new HashSet<string>(ViewBag.Categories as List<string> ?? new List<string>(), StringComparer.OrdinalIgnoreCase);
                foreach (var c in _allowedCategories) allowedCategories.Add(c);

                if (form.Image != null && !IsValidImage(form.Image))
                {
                    ModelState.AddModelError(nameof(form.Image), "Lütfen .jpg, .jpeg, .png formatında, en az 300x300 ve 5MB'dan küçük bir görsel yükleyin.");
                }

                if (!cleanedIngredients.Any())
                    ModelState.AddModelError("Ingredients", "En az bir malzeme ekleyin.");

                if (!cleanedSteps.Any())
                    ModelState.AddModelError("Steps", "En az bir adım ekleyin.");

                if (cleanedIngredients.Any(i => i.Length < 2 || i.Length > 200))
                    ModelState.AddModelError("Ingredients", "Her malzeme 2-200 karakter arasında olmalıdır.");

                if (cleanedSteps.Any(s => s.Length < 5 || s.Length > 500))
                    ModelState.AddModelError("Steps", "Her adım 5-500 karakter arasında olmalıdır.");

                if (!allowedCategories.Contains(form.Category))
                    ModelState.AddModelError(nameof(form.Category), "Lütfen geçerli bir kategori seçin.");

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
					? GetSessionFullName()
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
