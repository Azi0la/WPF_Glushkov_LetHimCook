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
    /// Логика взаимодействия для OptionsPage.xaml
    /// </summary>
    public partial class OptionsPage : Page
    {
        Users user;

        public OptionsPage(Users _user)
        {
            InitializeComponent();

            user = _user;
            DataContext = user;
        }

        private void BackBTN_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new UserPage(user));
        }

        private void RedactBioBTN_Click(object sender, RoutedEventArgs e)
        {
            
            if (string.IsNullOrEmpty(BioTB.Text) == false) 
            {
                if (BioTB.Text.Length > 150)
                {
                    MessageBox.Show("Не больше 100 символов в био!");
                }
                else
                {
                    user.Bio = BioTB.Text;
                    Core.Context.SaveChanges();
                    MessageBox.Show("Био сохранено!");
                }
            }
        }

        private void ChangeAvatarBTN_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog { Filter = "Изображения|*.png;*.jpg;*.jpeg" };
            if (dlg.ShowDialog() == true)
            {
                string fileName = System.IO.Path.GetFileName(dlg.FileName);
                string targetDir = System.IO.Path.Combine(Environment.CurrentDirectory, "UserImages");
                string targetPath = System.IO.Path.Combine(targetDir, fileName);

                Directory.CreateDirectory(targetDir);
                File.Copy(dlg.FileName, targetPath, true);


                AvatarIm.Source = new BitmapImage(new Uri(targetPath));
                user.AvatarUrl = fileName;
                Core.Context.SaveChanges();
            }
        }

        private void ChangePassBTN_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new PassChangePage());
        }
    }
}
