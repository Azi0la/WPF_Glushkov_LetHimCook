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
    }
}
