using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace LetHimCook.Pages
{
    /// <summary>
    /// Логика взаимодействия для CreateCollectionPage.xaml
    /// </summary>
    public partial class CreateCollectionPage : Page
    {
        private List<Recipes> recipes;

        public CreateCollectionPage()
        {
            InitializeComponent();

            recipes = Core.Context.Recipes.ToList();
            RecipeList.ItemsSource = recipes;
        }

        private void SaveCollectionBTN_Click(object sender, RoutedEventArgs e)
        {
            if (Core.user == null)
            {
                MessageBox.Show("Необходимо войти в аккаунт!");
                return;
            }

            if (string.IsNullOrWhiteSpace(TitleTB.Text) ||
                string.IsNullOrWhiteSpace(ContextTB.Text))
            {
                MessageBox.Show("Заполните все обязательные поля!");
                return;
            }

            if (RecipeList.SelectedItems.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы один рецепт!");
                return;
            }

            Collections collection = new Collections
            {
                AuthorID = Core.user.ID,
                Title = TitleTB.Text,
                Context = ContextTB.Text,
                Rating = 0,
                IsPublished = true,
                ViewsCount = 0,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                IsDeleted = false
            };

            Core.Context.Collections.Add(collection);
            Core.Context.SaveChanges();

            foreach (Recipes recipe in RecipeList.SelectedItems)
            {
                CollectionRecipe cr = new CollectionRecipe
                {
                    CollectionID = collection.ID,
                    RecipeID = recipe.ID
                };

                Core.Context.CollectionRecipe.Add(cr);
            }

            Core.Context.SaveChanges();

            MessageBox.Show("Коллекция успешно создана!");

            NavigationService.Navigate(new MainPage());
        }
    }
}
