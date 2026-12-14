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
    /// Логика взаимодействия для PostPage.xaml
    /// </summary>
    public partial class PostPage : Page
    {
        private BlogPosts post;

        private List<Comments> comments;
        private List<Users> users;

        public PostPage(BlogPosts _post)
        {
            InitializeComponent();

            post = _post;

            if (post == null)
            {
                MessageBox.Show("Пост не найден!");
                return;
            }

            users = Core.Context.Users.ToList();

            // Обновление количества просмотров
            post.ViewsCount++;
            Core.Context.SaveChanges();

            DataContext = post;

            // Отображение количества просмотров
            ViewsTB.Text = "Просмотры: " + post.ViewsCount;

            // Проверка привязанного рецепта
            if (post.RecipeID.HasValue)
            {
                RecipeBTN.Visibility = Visibility.Visible;
            }
            else
            {
                RecipeBTN.Visibility = Visibility.Collapsed;
            }

            // Настройки для администратора
            if (Core.user != null && Core.user.RoleID == 2)
            {
                PostComplBTN.Visibility = Visibility.Collapsed;
                AuthComplBTN.Visibility = Visibility.Collapsed;
            }

            LoadComments();
        }

        // Загрузка отзывов
        private void LoadComments()
        {
            comments = Core.Context.Comments
                .Where(c => c.PostID == post.ID && c.IsDeleted == false)
                .ToList();

            ReviewList.ItemsSource = null;
            ReviewList.ItemsSource = comments;

            CountTB.Text = "Кол-во отзывов: " + comments.Count;
        }

        // Переход к рецепту
        private void RecipeBTN_Click(object sender, RoutedEventArgs e)
        {
            if (!post.RecipeID.HasValue)
                return;

            Recipes recipe = Core.Context.Recipes
                .FirstOrDefault(r => r.ID == post.RecipeID.Value);

            if (recipe != null)
            {
                NavigationService.Navigate(new RecipePage(recipe));
            }
            else
            {
                MessageBox.Show("Связанный рецепт не найден!");
            }
        }

        // Написать отзыв
        private void ReviewBTN_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ReviewPage(null, post));
        }

        // Назад
        private void BackBTN_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
                NavigationService.GoBack();
        }

        // Жалоба на пост
        private void PostComplBTN_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ReportPage(null, post));
        }

        // Жалоба на автора
        private void AuthComplBTN_Click(object sender, RoutedEventArgs e)
        {
            Users author = users.FirstOrDefault(u => u.ID == post.AuthorID);

            if (author == null)
            {
                MessageBox.Show("Автор поста не найден!");
                return;
            }

            NavigationService.Navigate(
                new ReportPage(null, null, null, null, author)
            );
        }

        // Жалоба на конкретный комментарий
        private void CommentComplBTN_Click(object sender, RoutedEventArgs e)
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
