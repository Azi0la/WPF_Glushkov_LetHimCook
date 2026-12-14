using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LetHimCook
{
    public partial class Recipes
    {
        public string IsPicEnabled
        {
            get
            {
                string gg = Environment.CurrentDirectory.ToString();
                if (MainImage == null || string.IsNullOrEmpty(MainImage))
                    return $"{gg}/RecipesImages/empty.jpg";
                else return ($"{gg}\\RecipesImages\\{MainImage}");
            }
        }

        public double AverageRating
        {
            get
            {
                var ratings = Core.Context.Comments
                    .Where(c => c.RecipeID == ID && c.IsDeleted == false)
                    .Select(c => (double?)c.Rating)
                    .ToList();

                if (ratings.Count == 0)
                    return 0;

                return Math.Round(
                    ratings.Where(r => r.HasValue)
                           .Average(r => r.Value),
                    1
                );
            }
        }
    }
}
