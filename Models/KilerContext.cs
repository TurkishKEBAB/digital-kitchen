using Microsoft.EntityFrameworkCore;

namespace Kiler.Models
{
	public class KilerContext : DbContext
	{
		public KilerContext(DbContextOptions<KilerContext> options) : base(options)
		{
		}

		public DbSet<Recipe> Recipes => Set<Recipe>();
		public DbSet<Ingredient> Ingredients => Set<Ingredient>();
		public DbSet<RecipeStep> RecipeSteps => Set<RecipeStep>();
		public DbSet<RecipeComment> RecipeComments => Set<RecipeComment>();
		public DbSet<Category> Categories => Set<Category>();
		public DbSet<UserAccount> Users => Set<UserAccount>();

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			modelBuilder.Entity<Recipe>()
				.HasMany(r => r.Ingredients)
				.WithOne(i => i.Recipe!)
				.HasForeignKey(i => i.RecipeId)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<Recipe>()
				.HasMany(r => r.Steps)
				.WithOne(s => s.Recipe!)
				.HasForeignKey(s => s.RecipeId)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<Recipe>()
				.HasMany(r => r.Comments)
				.WithOne(c => c.Recipe!)
				.HasForeignKey(c => c.RecipeId)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<UserAccount>()
				.HasIndex(u => u.Email)
				.IsUnique();
		}
	}
}
