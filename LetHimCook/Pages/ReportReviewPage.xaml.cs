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
    /// Логика взаимодействия для ReportReviewPage.xaml
    /// </summary>
    public partial class ReportReviewPage : Page
    {
        private Reports report;

        public ReportReviewPage(Reports _report)
        {
            InitializeComponent();

            report = _report;

            if (report == null)
            {
                MessageBox.Show("Жалоба не найдена!");
                return;
            }

            Loaded += ReportReviewPage_Loaded;
        }

        private void ReportReviewPage_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            if (Core.user == null ||
                (Core.user.RoleID != 2 && Core.user.RoleID != 3))
            {
                MessageBox.Show("У вас нет доступа!");

                if (NavigationService != null &&
                    NavigationService.CanGoBack)
                {
                    NavigationService.GoBack();
                }

                return;
            }

            // При первом открытии переводим жалобу
            // из статуса "Отправлено" в "На рассмотрении".
            if (report.StatusID == 1)
            {
                report.StatusID = 2;
                Core.Context.SaveChanges();
            }

            LoadReport();
        }

        private void LoadReport()
        {
            Users reporter = Core.Context.Users
                .FirstOrDefault(u => u.ID == report.UserID);

            ReportIDTB.Text = "Жалоба №" + report.ID;

            ReporterTB.Text = "Отправитель: " +
                (reporter?.Name ?? "Неизвестен");

            DateTB.Text = "Дата отправки: " +
                report.CreatedAt.ToString("dd.MM.yyyy HH:mm");

            StatusTB.Text = "Статус: " +
                GetStatusName(report.StatusID);

            ReasonTB.Text = report.Reason;

            ShowTarget();

            // Переданную администратору жалобу
            // может рассматривать только администратор.
            if (report.StatusID == 3 && Core.user.RoleID != 3)
            {
                MessageBox.Show(
                    "Эта жалоба передана администратору."
                );

                RejectBTN.IsEnabled = false;
                ApproveBTN.IsEnabled = false;
                TransferBTN.IsEnabled = false;
            }

            // Администратору не нужно повторно передавать жалобу.
            if (Core.user.RoleID == 3)
            {
                TransferBTN.IsEnabled = false;
            }

            // Завершённые жалобы нельзя обработать повторно.
            if (report.StatusID == 4 || report.StatusID == 5)
            {
                RejectBTN.IsEnabled = false;
                ApproveBTN.IsEnabled = false;
                TransferBTN.IsEnabled = false;
            }
        }

        private void ShowTarget()
        {
            TargetTypeTB.Text = "";
            TargetTitleTB.Text = "";
            TargetAuthorTB.Text = "";
            TargetContentTB.Text = "";

            if (report.RecipeID.HasValue)
            {
                Recipes recipe = Core.Context.Recipes
                    .FirstOrDefault(r => r.ID == report.RecipeID.Value);

                if (recipe == null)
                {
                    TargetTypeTB.Text = "Рецепт не найден";
                    return;
                }

                Users author = Core.Context.Users
                    .FirstOrDefault(u => u.ID == recipe.AuthorID);

                TargetTypeTB.Text = "Тип: Рецепт";
                TargetTitleTB.Text = "Название: " + recipe.Title;
                TargetAuthorTB.Text = "Автор: " +
                    (author?.Name ?? "Неизвестен");

                TargetContentTB.Text =
                    "Описание: " + recipe.Description +
                    "\n\nИнструкция: " + recipe.Instruction;
            }
            else if (report.PostID.HasValue)
            {
                BlogPosts post = Core.Context.BlogPosts
                    .FirstOrDefault(p => p.ID == report.PostID.Value);

                if (post == null)
                {
                    TargetTypeTB.Text = "Пост не найден";
                    return;
                }

                Users author = Core.Context.Users
                    .FirstOrDefault(u => u.ID == post.AuthorID);

                TargetTypeTB.Text = "Тип: Пост";
                TargetTitleTB.Text = "Название: " + post.Title;
                TargetAuthorTB.Text = "Автор: " +
                    (author?.Name ?? "Неизвестен");

                TargetContentTB.Text = "Содержание: " + post.Context;
            }
            else if (report.CollectionID.HasValue)
            {
                Collections collection = Core.Context.Collections
                    .FirstOrDefault(c => c.ID == report.CollectionID.Value);

                if (collection == null)
                {
                    TargetTypeTB.Text = "Коллекция не найдена";
                    return;
                }

                Users author = Core.Context.Users
                    .FirstOrDefault(u => u.ID == collection.AuthorID);

                TargetTypeTB.Text = "Тип: Коллекция";
                TargetTitleTB.Text = "Название: " + collection.Title;
                TargetAuthorTB.Text = "Автор: " +
                    (author?.Name ?? "Неизвестен");

                TargetContentTB.Text = "Описание: " + collection.Context;
            }
            else if (report.CommentID.HasValue)
            {
                Comments comment = Core.Context.Comments
                    .FirstOrDefault(c => c.ID == report.CommentID.Value);

                if (comment == null)
                {
                    TargetTypeTB.Text = "Комментарий не найден";
                    return;
                }

                Users author = Core.Context.Users
                    .FirstOrDefault(u => u.ID == comment.UserID);

                TargetTypeTB.Text = "Тип: Комментарий";
                TargetTitleTB.Text = "Комментарий пользователя: " +
                    (author?.Name ?? "Неизвестен");

                TargetContentTB.Text =
                    "Текст комментария: " + comment.Text;
            }
            else if (report.ConvictedID.HasValue)
            {
                Users user = Core.Context.Users
                    .FirstOrDefault(u => u.ID == report.ConvictedID.Value);

                if (user == null)
                {
                    TargetTypeTB.Text = "Пользователь не найден";
                    return;
                }

                TargetTypeTB.Text = "Тип: Пользователь";
                TargetTitleTB.Text = "Имя: " + user.Name;
                TargetAuthorTB.Text = "Email: " + user.Email;
                TargetContentTB.Text = "Описание профиля: " + user.Bio;
            }
            else
            {
                TargetTypeTB.Text = "Объект жалобы не определён";
            }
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
                    return "Передано в администрацию";

                case 4:
                    return "Одобрено";

                case 5:
                    return "Отклонено";

                default:
                    return "Неизвестный статус";
            }
        }

        // Отклонить жалобу
        private void RejectBTN_Click(object sender, RoutedEventArgs e)
        {
            if (report.StatusID == 4 || report.StatusID == 5)
                return;

            MessageBoxResult result = MessageBox.Show(
                "Вы действительно хотите отклонить жалобу?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            if (result != MessageBoxResult.Yes)
                return;

            report.StatusID = 5;

            Core.Context.SaveChanges();

            MessageBox.Show("Жалоба отклонена!");

            GoBack();
        }

        // Одобрить жалобу и применить санкцию
        private void ApproveBTN_Click(object sender, RoutedEventArgs e)
        {
            if (report.StatusID == 4 || report.StatusID == 5)
                return;

            if (report.StatusID == 3 && Core.user.RoleID != 3)
            {
                MessageBox.Show(
                    "Рассматривать эту жалобу может только администратор!"
                );
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Вы действительно хотите одобрить жалобу и применить санкцию?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning
            );

            if (result != MessageBoxResult.Yes)
                return;

            bool targetFound = false;

            if (report.RecipeID.HasValue)
            {
                Recipes recipe = Core.Context.Recipes
                    .FirstOrDefault(r => r.ID == report.RecipeID.Value);

                if (recipe != null)
                {
                    recipe.IsDeleted = true;
                    targetFound = true;
                }
            }
            else if (report.PostID.HasValue)
            {
                BlogPosts post = Core.Context.BlogPosts
                    .FirstOrDefault(p => p.ID == report.PostID.Value);

                if (post != null)
                {
                    post.IsDeleted = true;
                    targetFound = true;
                }
            }
            else if (report.CollectionID.HasValue)
            {
                Collections collection = Core.Context.Collections
                    .FirstOrDefault(c => c.ID == report.CollectionID.Value);

                if (collection != null)
                {
                    collection.IsDeleted = true;
                    targetFound = true;
                }
            }
            else if (report.CommentID.HasValue)
            {
                Comments comment = Core.Context.Comments
                    .FirstOrDefault(c => c.ID == report.CommentID.Value);

                if (comment != null)
                {
                    comment.IsDeleted = true;
                    targetFound = true;
                }
            }
            else if (report.ConvictedID.HasValue)
            {
                Users user = Core.Context.Users
                    .FirstOrDefault(u => u.ID == report.ConvictedID.Value);

                if (user != null)
                {
                    user.IsBanned = true;
                    targetFound = true;
                }
            }

            if (!targetFound)
            {
                MessageBox.Show(
                    "Не удалось найти объект жалобы. Статус не изменён!"
                );
                return;
            }

            report.StatusID = 4;

            Core.Context.SaveChanges();

            MessageBox.Show(
                "Жалоба одобрена. Санкция применена!"
            );

            GoBack();
        }

        // Передать администратору
        private void TransferBTN_Click(object sender, RoutedEventArgs e)
        {
            if (Core.user.RoleID != 2)
            {
                MessageBox.Show(
                    "Передавать жалобы может только модератор!"
                );
                return;
            }

            if (report.StatusID == 3 ||
                report.StatusID == 4 ||
                report.StatusID == 5)
            {
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Передать эту жалобу администратору?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            if (result != MessageBoxResult.Yes)
                return;

            report.StatusID = 3;

            Core.Context.SaveChanges();

            MessageBox.Show("Жалоба передана администратору!");

            GoBack();
        }

        private void BackBTN_Click(object sender, RoutedEventArgs e)
        {
            GoBack();
        }

        private void GoBack()
        {
            if (NavigationService != null &&
                NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }
    }
}
