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
    /// Логика взаимодействия для CreatorChoicePage.xaml
    /// </summary>
    public partial class CreatorChoicePage : Page
    {
        public CreatorChoicePage()
        {
            InitializeComponent();
        }

        private void RecipeBTN_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CreatePage());
        }

        private void PostBTN_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CreatePostPage());
        }

        private void CollectionBTN_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CreateCollectionPage());
        }
    }
}
