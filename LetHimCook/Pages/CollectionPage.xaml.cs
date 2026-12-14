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
    /// Логика взаимодействия для CollectionPage.xaml
    /// </summary>
    public partial class CollectionPage : Page
    {
        private Collections collection;

        private List<Comments> comments;
        private List<Users> users;

        public CollectionPage(Collections _collection)
        {
            InitializeComponent();

            collection = _collection;

            if (collection == null)
            {
                MessageBox.Show("Коллекция не найдена!");
                return;
            }

            users = Core.Context.Users.ToList();

            // Увеличение количества просмотров
            collection.ViewsCount++;
            Core.Context.SaveChanges();

            DataContext = collection;

            // Информация об авторе
            Users author = users.FirstOrDefault(
                u => u.ID == collection.AuthorID
            );

            AuthorTB.Text = "Автор: " +
                (author?.Name ?? "Неизвестный автор");

            ViewsTB.Text = "Просмотры: " + collection.ViewsCount;

            // Настройки для администратора
            if (Core.user != null && Core.user.RoleID == 2)
            {
                CollectionComplBTN.Visibility = Visibility.Collapsed;
                AuthComplBTN.Visibility = Visibility.Collapsed;
            }

            LoadRecipes();
            LoadComments();
        }

        // Загрузка рецептов коллекции
        private void LoadRecipes()
        {
            List<int> recipeIDs = Core.Context.CollectionRecipe
                .Where(cr => cr.CollectionID == collection.ID)
                .Select(cr => cr.RecipeID)
                .ToList();

            List<Recipes> recipes = Core.Context.Recipes
    .Where(r => recipeIDs.Contains(r.ID) &&
                r.IsDeleted != true)
    .ToList();

            RecipesList.ItemsSource = null;
            RecipesList.ItemsSource = recipes;

            CountTB.Text = "Кол-во рецептов: " + recipes.Count;
        }

        // Загрузка отзывов
        private void LoadComments()
        {
            comments = Core.Context.Comments
                .Where(c => c.CollectionID == collection.ID &&
                            c.IsDeleted == false)
                .ToList();

            ReviewList.ItemsSource = null;
            ReviewList.ItemsSource = comments;
        }

        // Переход к рецепту двойным нажатием
        private void RecipesList_MouseDoubleClick(
            object sender,
            System.Windows.Input.MouseButtonEventArgs e)
        {
            Recipes recipe = RecipesList.SelectedItem as Recipes;

            if (recipe != null)
            {
                NavigationService.Navigate(new RecipePage(recipe));
            }
        }

        // Написать отзыв
        private void ReviewBTN_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(
                new ReviewPage(null, null, collection)
            );
        }

        // Назад
        private void BackBTN_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }

        // Жалоба на коллекцию
        private void CollectionComplBTN_Click(
            object sender,
            RoutedEventArgs e)
        {
            NavigationService.Navigate(
                new ReportPage(null, null, collection)
            );
        }

        // Жалоба на автора коллекции
        private void AuthComplBTN_Click(
            object sender,
            RoutedEventArgs e)
        {
            Users author = users.FirstOrDefault(
                u => u.ID == collection.AuthorID
            );

            if (author == null)
            {
                MessageBox.Show("Автор коллекции не найден!");
                return;
            }

            NavigationService.Navigate(
                new ReportPage(null, null, null, null, author)
            );
        }

        // Жалоба на конкретный комментарий
        private void CommentComplBTN_Click(
            object sender,
            RoutedEventArgs e)
        {
            Button button = sender as Button;

            if (button == null)
                return;

            Comments comment = button.DataContext as Comments;

            if (comment == null)
            {
                MessageBox.Show("Не удалось определить комментарий!");
                return;
            }

            NavigationService.Navigate(
                new ReportPage(null, null, null, comment)
            );
        }
    }
}
