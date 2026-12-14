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
    /// Логика взаимодействия для CreatePostPage.xaml
    /// </summary>
    public partial class CreatePostPage : Page
    {
        private List<Recipes> recipes;

        public CreatePostPage()
        {
            InitializeComponent();

            recipes = Core.Context.Recipes.ToList();
            RecipeComboBox.ItemsSource = recipes;
        }

        private void SavePostBTN_Click(object sender, RoutedEventArgs e)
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

            BlogPosts post = new BlogPosts
            {
                AuthorID = Core.user.ID,
                Title = TitleTB.Text,
                Context = ContextTB.Text,
                RecipeID = (RecipeComboBox.SelectedItem as Recipes)?.ID,
                Rating = 0,
                IsPublished = true,
                ViewsCount = 0,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                IsDeleted = false
            };

            Core.Context.BlogPosts.Add(post);
            Core.Context.SaveChanges();

            MessageBox.Show("Пост успешно опубликован!");

            NavigationService.Navigate(new MainPage());
        }
    }
}
