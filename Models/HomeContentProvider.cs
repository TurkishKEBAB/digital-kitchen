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
                FeaturedRecipes = new List<RecipeCard>
                {
                    new RecipeCard
                    {
                        Title = "Lezzetli Tavuk Sote",
                        Description = "Pratik ve doyurucu bir ana yemek. 30 dakikada sofrada!",
                        Duration = "30 dk",
                        Servings = "4 kişi",
                        ImagePath = "/images/recipes/tavuksote.png",
                        Slug = "lezzetli-tavuk-sote"
                    },
                    new RecipeCard
                    {
                        Title = "Anne Usulü Mercimek Çorbası",
                        Description = "İçinizi ısıtacak, besleyici ve klasik bir lezzet.",
                        Duration = "45 dk",
                        Servings = "6 kişi",
                        ImagePath = "/images/recipes/merco.jpg",
                        Slug = "anne-usulu-mercimek-corbasi"
                    },
                    new RecipeCard
                    {
                        Title = "Fırında Kabak Mücver",
                        Description = "Hafif ve sağlıklı bir alternatif veya yan lezzet.",
                        Duration = "40 dk",
                        Servings = "4 kişi",
                        ImagePath = "/images/recipes/mücver.png",
                        Slug = "firinda-kabak-mucver"
                    },
                    new RecipeCard
                    {
                        Title = "Domatesli Fesleğenli Makarna",
                        Description = "15 dakikada hazırlanan hafif ve lezzetli bir İtalyan klasiği.",
                        Duration = "15 dk",
                        Servings = "2 kişi",
                        ImagePath = "/images/recipes/makarna.png",
                        Slug = "domatesli-feslegenli-makarna"
                    }
                },
                PopularCategories = new List<CategoryCard>
                {
                    new CategoryCard { Title = "Ana Yemek", RecipeCount = 25 },
                    new CategoryCard { Title = "Tatlı", RecipeCount = 18 },
                    new CategoryCard { Title = "Çorba", RecipeCount = 12 },
                    new CategoryCard { Title = "Salata", RecipeCount = 15 }
                },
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
                        Icon = "↺",
                        Title = "Tarif İyileştirme",
                        Description = "Mevcut tarifleri ihtiyaçlarına göre özel olarak düzenle.",
                        ActionLabel = "Kişiselleştir"
                    },
                    new AssistantFeature
                    {
                        Icon = "☆",
                        Title = "Pişirme Teknikleri",
                        Description = "Farklı pişirme teknikleri hakkında bilgi al, ustalaşmaya başla.",
                        ActionLabel = "Öğren"
                    }
                },
                SpecialDiets = new List<DietPlan>
                {
                    new DietPlan { Title = "Vegan Dostu", Description = "Bitkisel proteinleri ön plana çıkararak dengeli günlük menüler öner.", Badge = "Lif Odaklı" },
                    new DietPlan { Title = "Glütensiz Yaşam", Description = "Glütensiz malzeme seçenekleriyle pratik tarifler oluştur.", Badge = "Hafif" },
                    new DietPlan { Title = "Ketojenik", Description = "Sağlıklı yağ oranı yüksek öğünler ile enerjini koru.", Badge = "Düşük Karbonhidrat" },
                    new DietPlan { Title = "Akdeniz", Description = "Zeytinyağlı, sebze ağırlıklı klasik Akdeniz lezzetleri.", Badge = "Kalp Dostu" }
                },
                SpecialDietRecipes = new List<RecipeCard>
                {
                    new RecipeCard
                    {
                        Title = "Glütensiz Pancake",
                        Description = "Çölyak hastaları için harika bir kahvaltı seçeneği.",
                        Duration = "20 dk",
                        Servings = "4 kişilik",
                        ImagePath = "/images/recipes/glutensiz-pancake.png",
                        Badge = "Glütensiz",
                        Slug = "glutensiz-pancake"
                    },
                    new RecipeCard
                    {
                        Title = "Şekersiz Vegan Smoothie",
                        Description = "Enerji dolu ve sağlıklı bir içecek.",
                        Duration = "5 dk",
                        Servings = "4 kişilik",
                        ImagePath = "/images/recipes/vegan-smoothie.png",
                        Badge = "Vegan",
                        Slug = "sekersiz-vegan-smoothie"
                    }
                }
            };

            AssignOwnerName(model.FeaturedRecipes);
            AssignOwnerName(model.SpecialDietRecipes);

            return model;
        }


        private static void AssignOwnerName(IEnumerable<RecipeCard> cards)
        {
            const string fallback = "Kiler Toplulu?u";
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
