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
        private Users user;

        public class ReportItem
        {
            public string Target { get; set; }
            public string Reason { get; set; }
            public string Status { get; set; }
            public string CreatedAt { get; set; }
        }

        public UserPage(Users _user)
        {
            InitializeComponent();

            user = _user;

            if (user == null)
            {
                MessageBox.Show("Пользователь не найден!");
                return;
            }

            DataContext = user;

            LoadRecipes();
            LoadFavorites();
            LoadReports();
        }

        private void LoadRecipes()
        {
            HistoryList.ItemsSource = Core.Context.Recipes
                .Where(r => r.AuthorID == user.ID &&
                            r.IsDeleted != true)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();

            PostList.ItemsSource = Core.Context.BlogPosts
                .Where(p => p.AuthorID == user.ID &&
                            p.IsDeleted != true)
                .ToList();

            CollectionList.ItemsSource = Core.Context.Collections
                .Where(c => c.AuthorID == user.ID &&
                            c.IsDeleted != true)
                .ToList();
        }

        private void LoadFavorites()
        {
            List<int> recipeIDs = Core.Context.Favorites
                .Where(f => f.UserID == user.ID)
                .Select(f => f.RecipeID)
                .ToList();

            List<Recipes> favoriteRecipes = Core.Context.Recipes
                .Where(r => recipeIDs.Contains(r.ID) &&
                            r.IsDeleted != true)
                .ToList();

            FavList.ItemsSource = null;
            FavList.ItemsSource = favoriteRecipes;
        }

        private void LoadReports()
        {
            List<Reports> userReports = Core.Context.Reports
                .Where(r => r.UserID == user.ID)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();

            List<ReportItem> items = new List<ReportItem>();

            foreach (Reports report in userReports)
            {
                items.Add(new ReportItem
                {
                    Target = GetReportTarget(report),
                    Reason = "Причина: " + report.Reason,
                    Status = "Статус: " + GetStatusName(report.StatusID),
                    CreatedAt = "Дата: " +
                        report.CreatedAt.ToString("dd.MM.yyyy HH:mm")
                });
            }

            ReportList.ItemsSource = null;
            ReportList.ItemsSource = items;
        }

        private string GetReportTarget(Reports report)
        {
            if (report.RecipeID.HasValue)
            {
                Recipes recipe = Core.Context.Recipes
                    .FirstOrDefault(r => r.ID == report.RecipeID.Value);

                return "Жалоба на рецепт: " +
                    (recipe?.Title ?? "Рецепт не найден");
            }

            if (report.PostID.HasValue)
            {
                BlogPosts post = Core.Context.BlogPosts
                    .FirstOrDefault(p => p.ID == report.PostID.Value);

                return "Жалоба на пост: " +
                    (post?.Title ?? "Пост не найден");
            }

            if (report.CollectionID.HasValue)
            {
                Collections collection = Core.Context.Collections
                    .FirstOrDefault(c => c.ID == report.CollectionID.Value);

                return "Жалоба на коллекцию: " +
                    (collection?.Title ?? "Коллекция не найдена");
            }

            if (report.CommentID.HasValue)
            {
                Comments comment = Core.Context.Comments
                    .FirstOrDefault(c => c.ID == report.CommentID.Value);

                return "Жалоба на комментарий: " +
                    (comment?.Text ?? "Комментарий не найден");
            }

            if (report.ConvictedID.HasValue)
            {
                Users reportedUser = Core.Context.Users
                    .FirstOrDefault(u => u.ID == report.ConvictedID.Value);

                return "Жалоба на пользователя: " +
                    (reportedUser?.Name ?? "Пользователь не найден");
            }

            return "Неизвестный объект жалобы";
        }

        private string GetStatusName(int statusID)
        {
            switch (statusID)
            {
                case 1:
                    return "Отправлено";

                case 2:
                    return "На рассмотрении";

                case 3:
                    return "Передано администратору";

                case 4:
                    return "Одобрено";

                case 5:
                    return "Отклонено";

                default:
                    return "Неизвестный статус";
            }
        }

        private void DelBTN_Click(object sender, RoutedEventArgs e)
        {
            if (HistoryList.IsVisible &&
                HistoryList.SelectedItem is Recipes recipe)
            {
                var result = MessageBox.Show(
                    $"Скрыть рецепт «{recipe.Title}»?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result != MessageBoxResult.Yes)
                    return;

                recipe.IsDeleted = true;
            }
            else if (PostList.IsVisible &&
                     PostList.SelectedItem is BlogPosts post)
            {
                var result = MessageBox.Show(
                    $"Скрыть пост «{post.Title}»?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result != MessageBoxResult.Yes)
                    return;

                post.IsDeleted = true;
            }
            else if (CollectionList.IsVisible &&
                     CollectionList.SelectedItem is Collections collection)
            {
                var result = MessageBox.Show(
                    $"Скрыть коллекцию «{collection.Title}»?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result != MessageBoxResult.Yes)
                    return;

                collection.IsDeleted = true;
            }
            else
            {
                MessageBox.Show("Выберите объект для удаления!");
                return;
            }

            Core.Context.SaveChanges();

            LoadRecipes();

            DelBTN.IsEnabled = false;

            MessageBox.Show("Контент успешно скрыт!");
        }

        private void HistoryList_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            DelBTN.IsEnabled = HistoryList.SelectedItem != null;
        }

        private void PostList_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            DelBTN.IsEnabled = PostList.SelectedItem != null;
        }

        private void CollectionList_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            DelBTN.IsEnabled = CollectionList.SelectedItem != null;
        }

        // Выход из аккаунта
        private void LeaveBTN_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                $"Выйти из аккаунта «{user.Name}»?",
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
                mainWindow.HomeButt.Visibility = Visibility.Visible;
                mainWindow.EditButt.Visibility = Visibility.Visible;
            }
            

            NavigationService.Navigate(new MainPage());
        }

        private void OptionsBTN_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OptionsPage(Core.user));
        }

        private void FavList_MouseDoubleClick(
            object sender,
            MouseButtonEventArgs e)
        {
            Recipes recipe = FavList.SelectedItem as Recipes;

            if (recipe != null)
            {
                NavigationService.Navigate(new RecipePage(recipe));
            }
        }
    }
}
