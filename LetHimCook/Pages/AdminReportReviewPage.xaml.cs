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
    /// Логика взаимодействия для AdminReportReviewPage.xaml
    /// </summary>
    public partial class AdminReportReviewPage : Page
    {
        private Reports report;

        public AdminReportReviewPage(Reports _report)
        {
            InitializeComponent();

            if (Core.user == null || Core.user.RoleID != 3)
            {
                MessageBox.Show("Доступ разрешён только администраторам!");
                NavigationService?.GoBack();
                return;
            }

            if (_report == null)
            {
                MessageBox.Show("Жалоба не найдена!");
                NavigationService?.GoBack();
                return;
            }

            report = Core.Context.Reports
                .FirstOrDefault(r => r.ID == _report.ID);

            if (report == null)
            {
                MessageBox.Show("Жалоба не найдена!");
                NavigationService?.GoBack();
                return;
            }

            LoadReport();
        }

        private void LoadReport()
        {
            TargetTB.Text = GetReportTarget();

            var reporter = Core.Context.Users
                .FirstOrDefault(u => u.ID == report.UserID);

            ReporterTB.Text = reporter?.Name ?? "Неизвестный пользователь";

            ReasonTB.Text = report.Reason;
            DateTB.Text = "Дата отправки: " +
                          report.CreatedAt.ToString("dd.MM.yyyy HH:mm");
        }

        private string GetReportTarget()
        {
            if (report.RecipeID.HasValue)
            {
                var recipe = Core.Context.Recipes
                    .FirstOrDefault(r => r.ID == report.RecipeID.Value);

                return recipe == null
                    ? "Рецепт не найден"
                    : "Рецепт: " + recipe.Title;
            }

            if (report.PostID.HasValue)
            {
                var post = Core.Context.BlogPosts
                    .FirstOrDefault(p => p.ID == report.PostID.Value);

                return post == null
                    ? "Пост не найден"
                    : "Пост: " + post.Title;
            }

            if (report.CollectionID.HasValue)
            {
                var collection = Core.Context.Collections
                    .FirstOrDefault(c => c.ID == report.CollectionID.Value);

                return collection == null
                    ? "Коллекция не найдена"
                    : "Коллекция: " + collection.Title;
            }

            if (report.CommentID.HasValue)
            {
                var comment = Core.Context.Comments
                    .FirstOrDefault(c => c.ID == report.CommentID.Value);

                return comment == null
                    ? "Комментарий не найден"
                    : "Комментарий: " + comment.Text;
            }

            if (report.ConvictedID.HasValue)
            {
                var user = Core.Context.Users
                    .FirstOrDefault(u => u.ID == report.ConvictedID.Value);

                return user == null
                    ? "Пользователь не найден"
                    : "Пользователь: " + user.Name;
            }

            return "Неизвестный объект";
        }

        private void ApproveBTN_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckReport())
                return;

            string message = "Одобрить жалобу?";

            if (MessageBox.Show(message, "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question)
                != MessageBoxResult.Yes)
                return;

            bool targetFound = false;

            if (report.RecipeID.HasValue)
            {
                var recipe = Core.Context.Recipes
                    .FirstOrDefault(r => r.ID == report.RecipeID.Value);

                if (recipe != null)
                {
                    recipe.IsDeleted = true;
                    targetFound = true;
                }
            }
            else if (report.PostID.HasValue)
            {
                var post = Core.Context.BlogPosts
                    .FirstOrDefault(p => p.ID == report.PostID.Value);

                if (post != null)
                {
                    post.IsDeleted = true;
                    targetFound = true;
                }
            }
            else if (report.CollectionID.HasValue)
            {
                var collection = Core.Context.Collections
                    .FirstOrDefault(c => c.ID == report.CollectionID.Value);

                if (collection != null)
                {
                    collection.IsDeleted = true;
                    targetFound = true;
                }
            }
            else if (report.CommentID.HasValue)
            {
                var comment = Core.Context.Comments
                    .FirstOrDefault(c => c.ID == report.CommentID.Value);

                if (comment != null)
                {
                    comment.IsDeleted = true;
                    targetFound = true;
                }
            }
            else if (report.ConvictedID.HasValue)
            {
                var user = Core.Context.Users
                    .FirstOrDefault(u => u.ID == report.ConvictedID.Value);

                if (user != null)
                {
                    user.IsBanned = true;
                    targetFound = true;
                }
            }

            if (!targetFound)
            {
                MessageBox.Show("Объект жалобы не найден. Решение не сохранено.");
                return;
            }

            report.StatusID = 4;

            Core.Context.SaveChanges();

            MessageBox.Show("Жалоба одобрена. Решение сохранено!");

            NavigationService.Navigate(new AdminPage());
        }

        private void RejectBTN_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckReport())
                return;

            if (MessageBox.Show("Отклонить жалобу?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question)
                != MessageBoxResult.Yes)
                return;

            report.StatusID = 5;

            Core.Context.SaveChanges();

            MessageBox.Show("Жалоба отклонена!");

            NavigationService.Navigate(new AdminPage());
        }

        private bool CheckReport()
        {
            if (Core.user == null || Core.user.RoleID != 3)
            {
                MessageBox.Show("Недостаточно прав!");
                return false;
            }

            if (report == null)
            {
                MessageBox.Show("Жалоба не найдена!");
                return false;
            }

            if (report.StatusID != 3)
            {
                MessageBox.Show("Эта жалоба уже была рассмотрена или не передана администратору!");
                return false;
            }

            return true;
        }

        private void BackBTN_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
                NavigationService.GoBack();
        }
    }
}
