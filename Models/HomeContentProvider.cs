using System;
using System.Collections.Generic;
using System.Linq;

namespace Kiler.Models
{
    public static class HomeContentProvider
    {
        public static HomePageViewModel Create()
        {
            var model = new HomePageViewModel
            {
                HeroTitle = "Kiler'inde Ne Varsa Sofranda O Var.",
                HeroSubtitle = "Elindeki malzemeleri yaz, yapay zeka sana özel tarifler oluştursun.",
                HeroButtonLabel = "Akıllı Tarif Bul",
                FeaturedRecipes = new List<RecipeCard>(),
                PopularCategories = new List<CategoryCard>(),
                AssistantFeatures = new List<AssistantFeature>
                {
                    new AssistantFeature
                    {
                        Icon = "AI",
                        Title = "Kiler'den Tarif Üret",
                        Description = "Elindeki malzemelerle ne yapabileceğini anında öğren.",
                        ActionLabel = "Hemen Dene"
                    },
                    new AssistantFeature
                    {
                        Icon = "?",
                        Title = "Tarif İyileştirme",
                        Description = "Mevcut tarifleri ihtiyaçlarına göre özel olarak düzenle.",
                        ActionLabel = "Kişiselleştir"
                    },
                    new AssistantFeature
                    {
                        Icon = "?",
                        Title = "Pişirme Teknikleri",
                        Description = "Farklı pişirme teknikleri hakkında bilgi al, ustalaşmaya başla.",
                        ActionLabel = "Öğren"
                    }
                },
                SpecialDiets = new List<DietPlan>(),
                SpecialDietRecipes = new List<RecipeCard>()
            };

            AssignOwnerName(model.FeaturedRecipes);
            AssignOwnerName(model.SpecialDietRecipes);

            return model;
        }

        private static void AssignOwnerName(IEnumerable<RecipeCard> cards)
        {
            const string fallback = "Kiler Topluluğu";
            foreach (var card in cards)
            {
                if (string.IsNullOrWhiteSpace(card.OwnerName))
                {
                    card.OwnerName = fallback;
                }
            }
        }

        public static RecipeCard? FindRecipe(string? slug)
        {
            if (string.IsNullOrWhiteSpace(slug))
            {
                return null;
            }

            var data = Create();
            return data.FeaturedRecipes.Concat(data.SpecialDietRecipes)
                .FirstOrDefault(r => string.Equals(r.Slug, slug, StringComparison.OrdinalIgnoreCase));
        }
    }
}
