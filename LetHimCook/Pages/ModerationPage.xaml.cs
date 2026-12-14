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
    /// Логика взаимодействия для ModerationPage.xaml
    /// </summary>
    public partial class ModerationPage : Page
    {
        public class ReportItem
        {
            public Reports Report { get; set; }
            public string Header { get; set; }
            public string Reason { get; set; }
            public string Reporter { get; set; }
            public string CreatedAt { get; set; }
            public string Status { get; set; }
        }

        public ModerationPage()
        {
            InitializeComponent();

            Loaded += ModerationPage_Loaded;
        }

        private void ModerationPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (Core.user == null ||
                (Core.user.RoleID != 2 && Core.user.RoleID != 3))
            {
                MessageBox.Show("У вас нет доступа к панели модерации!");

                if (NavigationService != null &&
                    NavigationService.CanGoBack)
                {
                    NavigationService.GoBack();
                }

                return;
            }

            LoadReports();
        }

        private void LoadReports()
        {
            int roleID = Core.user.RoleID;


            List<Reports> reports;

            if (roleID == 3)
            {
                reports = Core.Context.Reports
                    .Where(r => r.StatusID == 1 ||
                                r.StatusID == 2 ||
                                r.StatusID == 3)
                    .OrderByDescending(r => r.CreatedAt)
                    .ToList();
            }
            else
            {
                reports = Core.Context.Reports
                    .Where(r => r.StatusID == 1 ||
                                r.StatusID == 2)
                    .OrderByDescending(r => r.CreatedAt)
                    .ToList();
            }

            List<Users> users = Core.Context.Users.ToList();

            List<ReportItem> items = new List<ReportItem>();

            foreach (Reports report in reports)
            {
                Users reporter = users.FirstOrDefault(
                    u => u.ID == report.UserID
                );

                items.Add(new ReportItem
                {
                    Report = report,
                    Header = "Жалоба №" + report.ID +
                             " — " + GetTargetName(report),

                    Reason = "Причина: " + report.Reason,

                    Reporter = "Отправитель: " +
                               (reporter?.Name ?? "Неизвестен"),

                    CreatedAt = report.CreatedAt.ToString(
                        "dd.MM.yyyy HH:mm"
                    ),

                    Status = GetStatusName(report.StatusID)
                });
            }

            ReportsList.ItemsSource = null;
            ReportsList.ItemsSource = items;

            InfoTB.Text = "Жалоб на рассмотрении: " + items.Count;
        }

        private string GetTargetName(Reports report)
        {
            if (report.RecipeID.HasValue)
                return "Рецепт";

            if (report.PostID.HasValue)
                return "Пост";

            if (report.CollectionID.HasValue)
                return "Коллекция";

            if (report.CommentID.HasValue)
                return "Комментарий";

            if (report.ConvictedID.HasValue)
                return "Пользователь";

            return "Неизвестный объект";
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

        private void ReportsList_MouseDoubleClick(
            object sender,
            MouseButtonEventArgs e)
        {
            ReportItem item = ReportsList.SelectedItem as ReportItem;

            if (item == null)
                return;

            NavigationService.Navigate(
                new ReportReviewPage(item.Report)
            );
        }

        private void RefreshBTN_Click(
            object sender,
            RoutedEventArgs e)
        {
            LoadReports();
        }
    }
}
