using Microsoft.Office.Interop.Word;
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
    /// Логика взаимодействия для ReportPage.xaml
    /// </summary>
    public partial class ReportPage : System.Windows.Controls.Page
    {
        private Recipes rec = null;
        private BlogPosts post = null;
        private Collections col = null;
        private Comments com = null;
        private Users us = null;

        public ReportPage(
            Recipes _rec = null,
            BlogPosts _post = null,
            Collections _col = null,
            Comments _com = null,
            Users _us = null)
        {
            InitializeComponent();

            rec = _rec;
            post = _post;
            col = _col;
            com = _com;
            us = _us;

            if (rec != null)
            {
                NameLB.Content += $"рецепт: {rec.Title}";
            }
            else if (post != null)
            {
                NameLB.Content += $"пост: {post.Title}";
            }
            else if (col != null)
            {
                NameLB.Content += $"коллекцию: {col.Title}";
            }
            else if (com != null)
            {
                string commentAuthor = com.Users?.Name ?? "Неизвестный пользователь";
                NameLB.Content += $"комментарий пользователя: {commentAuthor}";
            }
            else if (us != null)
            {
                NameLB.Content += $"пользователя: {us.Name}";
            }
            else
            {
                NameLB.Content += "неизвестный объект";
            }
        }

        private void SaveBTN_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ReportTB.Text))
            {
                MessageBox.Show("Жалоба не заполнена!");
                return;
            }

            if (Core.user == null)
            {
                MessageBox.Show("Необходимо авторизоваться!");
                return;
            }

            if (rec == null && post == null && col == null &&
                com == null && us == null)
            {
                MessageBox.Show("Не удалось определить объект жалобы!");
                return;
            }

            Reports report = new Reports
            {
                UserID = Core.user.ID,

                RecipeID = rec?.ID,
                PostID = post?.ID,
                CollectionID = col?.ID,
                CommentID = com?.ID,
                ConvictedID = us?.ID,

                Reason = ReportTB.Text,
                StatusID = 1,
                CreatedAt = DateTime.Now
            };

            Core.Context.Reports.Add(report);
            Core.Context.SaveChanges();

            MessageBox.Show("Жалоба опубликована!");

            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }
    }
}
