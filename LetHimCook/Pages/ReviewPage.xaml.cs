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
    /// Логика взаимодействия для ReviewPage.xaml
    /// </summary>
    public partial class ReviewPage : Page
    {
        private Recipes rec = null;
        private BlogPosts post = null;
        private Collections col = null;
        public ReviewPage(Recipes _rec = null, BlogPosts _post = null, Collections _col = null)
        {
            InitializeComponent();
            rec = _rec;
            post = _post;
            col = _col;
            if (rec != null)
            {
                NameLB.Content += ($"рецепт: {rec.Title}");
            }
            else if (post != null)
            {
                NameLB.Content += ($"пост: {post.Title}");
            }
            else if (col != null)
            {
                NameLB.Content += ($"коллекцию: {col.Title}");
            }
            List<int> nums = new List<int>{1, 2, 3, 4, 5};
            RateCB.ItemsSource = nums;
        }

        private void SaveBTN_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ReviewTB.Text) || RateCB.SelectedItem == null)
            {
                MessageBox.Show("Не все значения заполнены!");
                return;
            }

            if (Core.user == null)
            {
                MessageBox.Show("Необходимо авторизоваться!");
                return;
            }

            if (rec == null && post == null && col == null)
            {
                MessageBox.Show("Не удалось определить объект для отзыва!");
                return;
            }

            Comments comment = new Comments
            {
                UserID = Core.user.ID,

                RecipeID = rec?.ID,
                PostID = post?.ID,
                CollectionID = col?.ID,

                Text = ReviewTB.Text,
                Rating = (int)RateCB.SelectedItem,
                CreatedAt = DateTime.Now,
                IsDeleted = false
            };

            Core.Context.Comments.Add(comment);
            Core.Context.SaveChanges();

            MessageBox.Show("Комментарий опубликован!");

            if (rec != null)
                NavigationService.Navigate(new RecipePage(rec));
            else if (post != null)
                NavigationService.Navigate(new PostPage(post));
            else if (col != null)
                NavigationService.Navigate(new CollectionPage(col));
        }
    }
}
