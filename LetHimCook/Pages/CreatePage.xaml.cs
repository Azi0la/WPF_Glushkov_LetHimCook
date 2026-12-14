using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
using Path = System.IO.Path;

namespace LetHimCook.Pages
{
    /// <summary>
    /// Логика взаимодействия для CreatePage.xaml
    /// </summary>
    public partial class CreatePage : Page
    {
        private string _selectedImagePath;
        private string _savedRelativePath;
        Recipes recipe;
        private List<Recipes> recipes = Core.Context.Recipes.ToList();
        private ObservableCollection<Tags> tags = new ObservableCollection<Tags>(Core.Context.Tags.ToList());
        private ObservableCollection<Tags> Chosentags = new ObservableCollection<Tags>();

        public CreatePage()
        {
            InitializeComponent();
            
            recipe = new Recipes();
            FullTagListBox.ItemsSource = tags;
            AddTagListBox.ItemsSource = Chosentags;
        }

        private void SelectBTN_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog { Filter = "Изображения|*.png;*.jpg;*.jpeg" };
            if (dlg.ShowDialog() == true)
            {
                string fileName = System.IO.Path.GetFileName(dlg.FileName);
                string targetDir = System.IO.Path.Combine(Environment.CurrentDirectory, "RecipesImages");
                string targetPath = System.IO.Path.Combine(targetDir, fileName);

                Directory.CreateDirectory(targetDir);
                File.Copy(dlg.FileName, targetPath, true);


                PreviewImage.Source = new BitmapImage(new Uri(targetPath));
                recipe.MainImage = fileName;
            }
        }


        private void SaveRecipeBTN_Click(object sender, RoutedEventArgs e)
        {

            int ChosenDif = DifficultyComboBox.SelectedIndex + 1;
            if (string.IsNullOrEmpty(recipe.MainImage) || string.IsNullOrEmpty(TitleTB.Text) || string.IsNullOrEmpty(DescriptionTB.Text) || string.IsNullOrEmpty(InstructionTB.Text) || ChosenDif == null
                || string.IsNullOrEmpty(CookingTimeTextBox.Text) || string.IsNullOrEmpty(ServingsTextBox.Text)) 
            {
                MessageBox.Show("Не все поля заполнены!");
            }
            else
            {

                recipe.AuthorID = Core.user.ID;
                recipe.Title = TitleTB.Text;
                recipe.Description = DescriptionTB.Text;
                recipe.Instruction = InstructionTB.Text;
                recipe.CookingTime = Convert.ToInt32(CookingTimeTextBox.Text);
                recipe.Servings = Convert.ToInt32(ServingsTextBox.Text);
                recipe.Rating = 0;
                recipe.DifficultyID = ChosenDif;
                recipe.ViewsCount = 0;
                recipe.CreatedAt = DateTime.Now;
                recipe.UpdatedAt = DateTime.Now;
                recipe.IsDeleted = false;

                Core.Context.Recipes.Add(recipe);
                Core.Context.SaveChanges();

                foreach(Tags tag in Chosentags)
                {
                    RecipeTags rt = new RecipeTags
                    {
                        TagID = tag.ID,
                        RecipeID = recipe.ID,
                        TypeID = 1
                    };
                    Core.Context.RecipeTags.Add(rt);
                    
                }
                Core.Context.SaveChanges();
                MessageBox.Show("Рецепт создан!");
                NavigationService.Navigate(new MainPage());

            }

        }

        private void ServingsTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void AddTagListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (AddTagListBox.SelectedItem is Tags tag)
            {
                Chosentags.Remove(tag);
                tags.Add(tag);
            }
        }

        private void FullTagListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (FullTagListBox.SelectedItem is Tags tag)
            {
                tags.Remove(tag);
                Chosentags.Add(tag);
            }
        }
    }
}
