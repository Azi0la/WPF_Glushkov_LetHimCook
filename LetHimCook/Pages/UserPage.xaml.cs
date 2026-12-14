using System;
using System.Collections.Generic;
using System.IO;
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
    /// Логика взаимодействия для UserPage.xaml
    /// </summary>
    public partial class UserPage : Page
    {
        Users user;
        private static List<Recipes> recipes = Core.Context.Recipes.ToList();
        private static List<BlogPosts> posts = Core.Context.BlogPosts.ToList();
        private static List<Collections> collections = Core.Context.Collections.ToList();
        private static List<Recipes> favrecipes = Core.Context.Recipes.ToList();
        private static List<Reports> reports = Core.Context.Reports.ToList();

        public UserPage(Users _user)
        {
            InitializeComponent();
            user = _user;
            DataContext = user;
            LoadRecipes();
        }

        private void LoadRecipes()
        {
            HistoryList.ItemsSource = user.Recipes?.OrderByDescending(r => r.CreatedAt).ToList();
            PostList.ItemsSource = Core.Context.BlogPosts.Where(p => p.AuthorID == user.ID).ToList();
            CollectionList.ItemsSource = Core.Context.Collections.Where(c => c.AuthorID == user.ID).ToList();
        }

        private void DelBTN_Click(object sender, RoutedEventArgs e)
        {
            // Удаление рецепта
            if (HistoryList.IsVisible && HistoryList.SelectedItem is Recipes recipe)
            {
                var result = MessageBox.Show(
                    $"Удалить рецепт «{recipe.Title}»?\nВсе связанные комментарии тоже будут удалены.",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result != MessageBoxResult.Yes)
                    return;

                Judgment.DeleteRec(recipe, user);
                LoadRecipes();

                MessageBox.Show("Рецепт успешно удалён.");
            }

            // Удаление поста
            else if (PostList.IsVisible && PostList.SelectedItem is BlogPosts post)
            {
                var result = MessageBox.Show(
                    $"Удалить пост «{post.Title}»?\nВсе комментарии к нему тоже будут удалены.",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result != MessageBoxResult.Yes)
                    return;

                Judgment.DeletePost(post, user);

                PostList.ItemsSource = Core.Context.BlogPosts
                    .Where(p => p.AuthorID == user.ID).ToList();

                MessageBox.Show("Пост успешно удалён.");
            }

            // Удаление коллекции
            else if (CollectionList.IsVisible && CollectionList.SelectedItem is Collections collection)
            {
                var result = MessageBox.Show(
                    $"Удалить коллекцию «{collection.Title}»?\nВсе комментарии и связи с рецептами будут удалены.",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result != MessageBoxResult.Yes)
                    return;

                Judgment.DeleteCollection(collection, user);

                CollectionList.ItemsSource = Core.Context.Collections
                    .Where(c => c.AuthorID == user.ID).ToList();

                MessageBox.Show("Коллекция успешно удалена.");
            }

            DelBTN.IsEnabled = false;
        }

        private void HistoryList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            DelBTN.IsEnabled = HistoryList.SelectedItem != null;
        }

        private void LeaveBTN_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                    $"Выйти из аккаунта «{user.Name}»?\n",
                    "Подтверждение выхода",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;
            Core.user = null;

            var mainWindow = Window.GetWindow(this) as MainWindow;
            if (mainWindow != null)
            {
                mainWindow.ModButt.Visibility = Visibility.Collapsed;
            }

            NavigationService.Navigate(new MainPage());
        }

        private void OptionsBTN_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OptionsPage(Core.user));
        }

        private void PostList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            DelBTN.IsEnabled = PostList.SelectedItem != null;
        }

        private void CollectionList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            DelBTN.IsEnabled = CollectionList.SelectedItem != null;
        }

        private void FavList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            NavigationService.Navigate(new RecipePage(FavList.SelectedItem as Recipes));
        }
    }
}
