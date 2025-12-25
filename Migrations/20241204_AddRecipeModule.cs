using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kiler.Migrations
{
	/// <inheritdoc />
	public partial class AddRecipeModule : Migration
	{
		/// <inheritdoc />
		protected override void Up(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.CreateTable(
				name: "Recipes",
				columns: table => new
				{
					Id = table.Column<int>(type: "INTEGER", nullable: false)
						.Annotation("Sqlite:Autoincrement", true),
					Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
					Description = table.Column<string>(type: "TEXT", nullable: false),
					ImagePath = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
					CookTime = table.Column<int>(type: "INTEGER", nullable: false),
					Servings = table.Column<int>(type: "INTEGER", nullable: false),
					CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
					UserId = table.Column<int>(type: "INTEGER", nullable: false)
				},
				constraints: table =>
				{
					table.PrimaryKey("PK_Recipes", x => x.Id);
				});

			migrationBuilder.CreateTable(
				name: "Ingredients",
				columns: table => new
				{
					Id = table.Column<int>(type: "INTEGER", nullable: false)
						.Annotation("Sqlite:Autoincrement", true),
					RecipeId = table.Column<int>(type: "INTEGER", nullable: false),
					Name = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false)
				},
				constraints: table =>
				{
					table.PrimaryKey("PK_Ingredients", x => x.Id);
					table.ForeignKey(
						name: "FK_Ingredients_Recipes_RecipeId",
						column: x => x.RecipeId,
						principalTable: "Recipes",
						principalColumn: "Id",
						onDelete: ReferentialAction.Cascade);
				});

			migrationBuilder.CreateTable(
				name: "RecipeSteps",
				columns: table => new
				{
					Id = table.Column<int>(type: "INTEGER", nullable: false)
						.Annotation("Sqlite:Autoincrement", true),
					RecipeId = table.Column<int>(type: "INTEGER", nullable: false),
					Description = table.Column<string>(type: "TEXT", nullable: false)
				},
				constraints: table =>
				{
					table.PrimaryKey("PK_RecipeSteps", x => x.Id);
					table.ForeignKey(
						name: "FK_RecipeSteps_Recipes_RecipeId",
						column: x => x.RecipeId,
						principalTable: "Recipes",
						principalColumn: "Id",
						onDelete: ReferentialAction.Cascade);
				});

			migrationBuilder.CreateIndex(
				name: "IX_Ingredients_RecipeId",
				table: "Ingredients",
				column: "RecipeId");

			migrationBuilder.CreateIndex(
				name: "IX_RecipeSteps_RecipeId",
				table: "RecipeSteps",
				column: "RecipeId");
		}

		/// <inheritdoc />
		protected override void Down(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.DropTable(
				name: "Ingredients");

			migrationBuilder.DropTable(
				name: "RecipeSteps");

			migrationBuilder.DropTable(
				name: "Recipes");
		}
	}
}
