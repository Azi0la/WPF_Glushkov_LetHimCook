using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LetHimCook
{
    public partial class Users
    {
        public string IsPicEnabled
        {
            get
            {
                string gg = Environment.CurrentDirectory.ToString();
                if (AvatarUrl == null || string.IsNullOrEmpty(AvatarUrl))
                    return $"{gg}/RecipesImages/empty.jpg";
                else return ($"{gg}\\RecipesImages\\{AvatarUrl}");
            }
        }
    }
}
