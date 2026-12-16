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
    /// Логика взаимодействия для AdminPage.xaml
    /// </summary>
    public partial class AdminPage : Page
    {
        public class AdminUserItem
        {
            public Users User { get; set; }
            public string Name { get; set; }
            public string Email { get; set; }
            public string RoleName { get; set; }
            public string BanStatus { get; set; }
        }

        public class AdminReportItem
        {
            public Reports Report { get; set; }
            public string Target { get; set; }
            public string Reason { get; set; }
            public string CreatedAt { get; set; }
        }

        public AdminPage()
        {
            InitializeComponent();

            if (Core.user == null || Core.user.RoleID != 3)
            {
                MessageBox.Show("Доступ разрешён только администраторам!");
                NavigationService?.GoBack();
                return;
            }

            LoadReports();
            LoadUsers();
            LoadRoles();
        }

        private void LoadReports()
        {
            var reports = Core.Context.Reports
                .Where(r => r.StatusID == 3)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();

            ReportList.ItemsSource = reports.Select(r =>
                new AdminReportItem
                {
                    Report = r,
                    Target = GetReportTarget(r),
                    Reason = r.Reason,
                    CreatedAt = r.CreatedAt.ToString("dd.MM.yyyy HH:mm")
                }).ToList();
        }

        private string GetReportTarget(Reports report)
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
                return "Комментарий №" + report.CommentID.Value;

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

        private void LoadUsers()
        {
            var users = Core.Context.Users
                .OrderBy(u => u.Name)
                .ToList();

            UserList.ItemsSource = users.Select(u =>
            {
                var role = Core.Context.Roles
                    .FirstOrDefault(r => r.ID == u.RoleID);

                return new AdminUserItem
                {
                    User = u,
                    Name = u.Name,
                    Email = u.Email,
                    RoleName = role?.Name ?? "Неизвестная роль",
                    BanStatus = u.IsBanned == true
                        ? "Заблокирован"
                        : "Активен"
                };
            }).ToList();
        }

        private void LoadRoles()
        {
            RoleCB.ItemsSource = Core.Context.Roles.ToList();
        }

        private void ReportList_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            OpenReportBTN.IsEnabled = ReportList.SelectedItem != null;
        }

        private void UserList_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            AdminUserItem selected = UserList.SelectedItem as AdminUserItem;

            ChangeRoleBTN.IsEnabled = selected != null;

            if (selected != null)
                RoleCB.SelectedValue = selected.User.RoleID;
        }

        private void OpenReportBTN_Click(object sender, RoutedEventArgs e)
        {
            AdminReportItem selected =
                ReportList.SelectedItem as AdminReportItem;

            if (selected == null)
                return;

            NavigationService.Navigate(
                new AdminReportReviewPage(selected.Report));
        }

        private void ChangeRoleBTN_Click(object sender, RoutedEventArgs e)
        {
            AdminUserItem selected =
                UserList.SelectedItem as AdminUserItem;

            if (selected == null || RoleCB.SelectedValue == null)
            {
                MessageBox.Show("Выберите пользователя и новую роль!");
                return;
            }

            Users user = Core.Context.Users
                .FirstOrDefault(u => u.ID == selected.User.ID);

            if (user == null)
            {
                MessageBox.Show("Пользователь не найден!");
                return;
            }

            int newRoleID = (int)RoleCB.SelectedValue;

            if (user.ID == Core.user.ID && newRoleID != 3)
            {
                MessageBox.Show("Нельзя изменить собственную роль администратора!");
                return;
            }

            if (user.RoleID == 3 && newRoleID != 3)
            {
                int adminsCount = Core.Context.Users
                    .Count(u => u.RoleID == 3);

                if (adminsCount <= 1)
                {
                    MessageBox.Show(
                        "Нельзя снять роль у последнего администратора!");
                    return;
                }
            }

            user.RoleID = newRoleID;
            Core.Context.SaveChanges();

            MessageBox.Show("Роль пользователя изменена!");

            LoadUsers();

            if (user.ID == Core.user.ID)
                Core.user.RoleID = newRoleID;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (Core.user == null || Core.user.RoleID != 3)
            {
                MessageBox.Show(
                    "Доступ разрешён только администраторам!");
                return;
            }

            NavigationService.Navigate(new StatisticsPage());
        }
    }
}
