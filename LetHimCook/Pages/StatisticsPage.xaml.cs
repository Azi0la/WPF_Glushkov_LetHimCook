
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using LiveCharts;
using LiveCharts.Wpf;
using Word = Microsoft.Office.Interop.Word;
using System.Runtime.InteropServices;

namespace LetHimCook.Pages
{
    public partial class StatisticsPage : Page
    {
        private class RecipeStatistic
        {
            public string Title { get; set; }
            public int Views { get; set; }
            public double AverageRating { get; set; }
            public int RatingCount { get; set; }
        }

        private class NamedStatistic
        {
            public string Name { get; set; }
            public int Count { get; set; }
        }

        private List<RecipeStatistic> allRecipes =
            new List<RecipeStatistic>();

        private List<RecipeStatistic> topRecipes =
            new List<RecipeStatistic>();

        private List<NamedStatistic> difficultyStatistics =
            new List<NamedStatistic>();

        private List<NamedStatistic> contentStatistics =
            new List<NamedStatistic>();

        private int usersCount;
        private int recipesCount;
        private int postsCount;
        private int collectionsCount;

        public StatisticsPage()
        {
            InitializeComponent();

            if (Core.user == null || Core.user.RoleID != 3)
            {
                MessageBox.Show(
                    "Доступ разрешён только администраторам!");

                NavigationService?.GoBack();
                return;
            }

            LoadStatistics();
        }

        // Загрузка статистики
        private void LoadStatistics()
        {
            try
            {
                // Пользователи
                usersCount = Core.Context.Users.Count();

                // Получаем только неудалённые рецепты
                var recipes = Core.Context.Recipes
                    .Where(r => r.IsDeleted != true)
                    .ToList();

                recipesCount = recipes.Count;

                // Посты
                postsCount = Core.Context.BlogPosts
                    .Count(p => p.IsDeleted != true);

                // Коллекции
                collectionsCount = Core.Context.Collections
                    .Count(c => c.IsDeleted != true);

                // Общие показатели
                UsersCountTB.Text = usersCount.ToString();
                RecipesCountTB.Text = recipesCount.ToString();
                PostsCountTB.Text = postsCount.ToString();
                CollectionsCountTB.Text = collectionsCount.ToString();

                // Получаем количество оценок каждого рецепта
                var ratingCounts = Core.Context.Comments
                    .Where(c => c.RecipeID.HasValue && c.IsDeleted != true)
                    .GroupBy(c => c.RecipeID.Value)
                    .Select(g => new
                    {
                        RecipeID = g.Key,
                        Count = g.Count()
                    })
                    .ToDictionary(g => g.RecipeID, g => g.Count);

                // Все рецепты
                allRecipes = recipes
                    .Select(r => new RecipeStatistic
                    {
                        Title = string.IsNullOrWhiteSpace(r.Title)
                            ? "Без названия"
                            : r.Title,

                        Views = r.ViewsCount ?? 0,
                        AverageRating = Convert.ToDouble(r.AverageRating),

                        RatingCount = ratingCounts.ContainsKey(r.ID)
                            ? ratingCounts[r.ID]
                            : 0
                    })
                    .OrderByDescending(r => r.Views)
                    .ThenBy(r => r.Title)
                    .ToList();

                // Топ-15 по рейтингу и количеству оценок
                topRecipes = allRecipes
                    .Where(r => r.AverageRating > 0 && r.RatingCount > 0)
                    .OrderByDescending(r => r.AverageRating)
                    .ThenByDescending(r => r.RatingCount)
                    .Take(15)
                    .ToList();

                // Сложность рецептов
                var difficulties = Core.Context.Difficulties
                    .ToList();

                difficultyStatistics = difficulties
                    .Select(d => new NamedStatistic
                    {
                        Name = d.Name,
                        Count = recipes.Count(r =>
                            r.DifficultyID == d.ID)
                    })
                    .ToList();

                // Соотношение контента
                contentStatistics = new List<NamedStatistic>
                {
                    new NamedStatistic
                    {
                        Name = "Рецепты",
                        Count = recipesCount
                    },
                    new NamedStatistic
                    {
                        Name = "Посты",
                        Count = postsCount
                    },
                    new NamedStatistic
                    {
                        Name = "Коллекции",
                        Count = collectionsCount
                    }
                };

                BuildCharts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки статистики:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // Построение всех диаграмм
        private void BuildCharts()
        {
            // Первая диаграмма: все рецепты
            BuildRecipeChart(
                AllRecipesChart,
                allRecipes,
                "Просмотры");

            // Вторая диаграмма: топ-15
            BuildRatingChart(
                TopRecipesChart,
                topRecipes);

            // Третья диаграмма: сложность
            DifficultyChart.Series = new SeriesCollection();

            foreach (var item in difficultyStatistics)
            {
                DifficultyChart.Series.Add(
                    new PieSeries
                    {
                        Title = item.Name,
                        Values = new ChartValues<int>
                        {
                            item.Count
                        },
                        DataLabels = true,
                        LabelPoint = point =>
                            item.Name + ": " +
                            point.Y.ToString()
                    });
            }

            // Четвёртая диаграмма: виды контента
            ContentChart.Series = new SeriesCollection();

            foreach (var item in contentStatistics)
            {
                ContentChart.Series.Add(
                    new PieSeries
                    {
                        Title = item.Name,
                        Values = new ChartValues<int>
                        {
                            item.Count
                        },
                        DataLabels = true,
                        LabelPoint = point =>
                            item.Name + ": " +
                            point.Y.ToString()
                    });
            }
        }

        // Построение столбчатой диаграммы


        private void BuildRatingChart(
            CartesianChart chart,
            List<RecipeStatistic> data)
        {
            chart.Series = new SeriesCollection();

            chart.AxisX.Clear();
            chart.AxisY.Clear();

            if (data.Count == 0)
                return;

            chart.Series.Add(
                new ColumnSeries
                {
                    Title = "Средняя оценка",
                    Values = new ChartValues<double>(
                        data.Select(r => r.AverageRating)),
                    DataLabels = true,
                    LabelPoint = point =>
                        point.Y.ToString("0.00")
                });

            chart.AxisX.Add(
                new Axis
                {
                    Labels = data.Select(r =>
                        r.Title + " (" + r.RatingCount + ")"
                    ).ToList(),
                    LabelsRotation = 45
                });

            chart.AxisY.Add(
                new Axis
                {
                    Title = "Средняя оценка",
                    MinValue = 0,
                    MaxValue = 5
                });
        }


        private void BuildRecipeChart(
            CartesianChart chart,
            List<RecipeStatistic> data,
            string seriesName)
        {
            chart.Series = new SeriesCollection();

            chart.AxisX.Clear();
            chart.AxisY.Clear();

            if (data.Count == 0)
                return;

            chart.Series.Add(
                new ColumnSeries
                {
                    Title = seriesName,

                    Values = new ChartValues<int>(
                        data.Select(r => r.Views)),

                    DataLabels = true
                });

            chart.AxisX.Add(
                new Axis
                {
                    Labels = data.Select(r =>
                    {
                        string title = r.Title;

                        if (title.Length > 20)
                            title = title.Substring(0, 17) + "...";

                        return title;
                    }).ToList(),

                    LabelsRotation = 45
                });

            chart.AxisY.Add(
                new Axis
                {
                    Title = "Количество просмотров",
                    MinValue = 0
                });
        }

        // Кнопка обновления
        private void RefreshBTN_Click(
            object sender, RoutedEventArgs e)
        {
            LoadStatistics();
        }

        // Кнопка назад
        private void BackBTN_Click(
            object sender, RoutedEventArgs e)
        {
            if (NavigationService != null &&
                NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }

        // Формирование CSV
        private void ExportCSVBTN_Click(
            object sender, RoutedEventArgs e)
        {
            try
            {
                SaveFileDialog dialog = new SaveFileDialog
                {
                    Title = "Экспорт статистики",
                    Filter = "CSV файл (*.csv)|*.csv",
                    FileName = "LetHimCook_Statistics.csv",
                    DefaultExt = ".csv"
                };

                if (dialog.ShowDialog() != true)
                    return;

                List<string> lines = new List<string>();

                lines.Add("СТАТИСТИКА LET HIM COOK");
                lines.Add("Дата формирования;" +
                    DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                lines.Add("");

                lines.Add("ОБЩАЯ СТАТИСТИКА");
                lines.Add("Показатель;Количество");

                lines.Add("Пользователи;" + usersCount);
                lines.Add("Рецепты;" + recipesCount);
                lines.Add("Посты;" + postsCount);
                lines.Add("Коллекции;" + collectionsCount);

                lines.Add("");

                // Все рецепты
                lines.Add("ПРОСМОТРЫ РЕЦЕПТОВ");
                lines.Add("Название рецепта;Просмотры");

                foreach (var recipe in allRecipes)
                {
                    lines.Add(
                        EscapeCSV(recipe.Title) + ";" +
                        recipe.Views);
                }

                lines.Add("");

                // Топ-15
                lines.Add("ТОП-15 РЕЦЕПТОВ");
                lines.Add("Название рецепта;Средняя оценка;Количество оценок");

                foreach (var recipe in topRecipes)
                {
                    lines.Add(
                        EscapeCSV(recipe.Title) + ";" +
                        recipe.AverageRating.ToString(
                         "0.00",
                         System.Globalization.CultureInfo.InvariantCulture) + ";" +
                         recipe.Views);
                }

                lines.Add("");

                // Сложность
                lines.Add("СЛОЖНОСТЬ РЕЦЕПТОВ");
                lines.Add("Сложность;Количество");

                foreach (var item in difficultyStatistics)
                {
                    lines.Add(
                        EscapeCSV(item.Name) + ";" +
                        item.Count);
                }

                lines.Add("");

                // Типы контента
                lines.Add("СООТНОШЕНИЕ КОНТЕНТА");
                lines.Add("Тип контента;Количество");

                foreach (var item in contentStatistics)
                {
                    lines.Add(
                        EscapeCSV(item.Name) + ";" +
                        item.Count);
                }

                File.WriteAllText(
                    dialog.FileName,
                    string.Join(Environment.NewLine, lines),
                    new UTF8Encoding(true));

                MessageBox.Show(
                    "Статистика успешно экспортирована в CSV!",
                    "Экспорт",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка экспорта CSV:\n" + ex.Message);
            }
        }

        // Экранирование значений CSV
        private string EscapeCSV(string value)
        {
            if (value == null)
                return "\"\"";

            return "\"" +
                value.Replace("\"", "\"\"") +
                "\"";
        }

        // Сохранение диаграммы в PNG
        private string SaveChartImage(
            FrameworkElement chart,
            string fileName)
        {
            chart.UpdateLayout();

            int width = (int)chart.ActualWidth;
            int height = (int)chart.ActualHeight;

            if (width <= 0 || height <= 0)
                throw new Exception(
                    "Не удалось получить изображение диаграммы.");

            RenderTargetBitmap bitmap =
                new RenderTargetBitmap(
                    width,
                    height,
                    96,
                    96,
                    PixelFormats.Pbgra32);

            bitmap.Render(chart);

            PngBitmapEncoder encoder =
                new PngBitmapEncoder();

            encoder.Frames.Add(
                BitmapFrame.Create(bitmap));

            string path = Path.Combine(
                Path.GetTempPath(),
                fileName);

            using (FileStream stream =
                new FileStream(path, FileMode.Create))
            {
                encoder.Save(stream);
            }

            return path;
        }

        // Экспорт отчёта в Word
        private void ExportWordBTN_Click(
            object sender, RoutedEventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog
            {
                Title = "Сохранить статистический отчёт",
                Filter = "Документ Word (*.docx)|*.docx",
                FileName = "LetHimCook_Statistics.docx",
                DefaultExt = ".docx"
            };

            if (dialog.ShowDialog() != true)
                return;

            Word.Application wordApp = null;
            Word.Document document = null;

            List<string> imagePaths = new List<string>();

            try
            {
                // Создаём изображения диаграмм
                imagePaths.Add(
                    SaveChartImage(
                        AllRecipesChart,
                        "LHC_AllRecipes.png"));

                imagePaths.Add(
                    SaveChartImage(
                        TopRecipesChart,
                        "LHC_Top15.png"));

                imagePaths.Add(
                    SaveChartImage(
                        DifficultyChart,
                        "LHC_Difficulty.png"));

                imagePaths.Add(
                    SaveChartImage(
                        ContentChart,
                        "LHC_Content.png"));

                // Запускаем Word
                wordApp = new Word.Application();
                wordApp.Visible = false;

                document = wordApp.Documents.Add();

                Word.Selection selection = wordApp.Selection;

                // Заголовок
                selection.ParagraphFormat.Alignment =
                    Word.WdParagraphAlignment.wdAlignParagraphCenter;

                selection.Font.Bold = 1;
                selection.Font.Size = 20;

                selection.TypeText(
                    "Статистический отчёт LetHimCook");

                selection.TypeParagraph();

                selection.Font.Bold = 0;
                selection.Font.Size = 12;

                selection.TypeText(
                    "Дата формирования: " +
                    DateTime.Now.ToString("dd.MM.yyyy HH:mm"));

                selection.TypeParagraph();
                selection.TypeParagraph();

                selection.ParagraphFormat.Alignment =
                    Word.WdParagraphAlignment.wdAlignParagraphLeft;

                // Общая статистика
                selection.Font.Bold = 1;
                selection.Font.Size = 16;

                selection.TypeText("Общая статистика");
                selection.TypeParagraph();

                selection.Font.Bold = 0;
                selection.Font.Size = 12;

                selection.TypeText(
                    "Пользователи: " + usersCount);

                selection.TypeParagraph();

                selection.TypeText(
                    "Рецепты: " + recipesCount);

                selection.TypeParagraph();

                selection.TypeText(
                    "Посты: " + postsCount);

                selection.TypeParagraph();

                selection.TypeText(
                    "Коллекции: " + collectionsCount);

                selection.TypeParagraph();
                selection.TypeParagraph();

                // Диаграмма 1
                AddWordChart(
                    selection,
                    "Просмотры рецептов",
                    imagePaths[0]);

                // Диаграмма 2
                AddWordChart(
                    selection,
                    "Топ-15 рецептов с наивысшим рейтингом",
                    imagePaths[1]);

                // Диаграмма 3
                AddWordChart(
                    selection,
                    "Распределение рецептов по сложности",
                    imagePaths[2]);

                // Диаграмма 4
                AddWordChart(
                    selection,
                    "Соотношение типов контента",
                    imagePaths[3]);

                // Сохраняем DOCX
                document.SaveAs2(
                    dialog.FileName,
                    Word.WdSaveFormat.wdFormatXMLDocument);

                document.Close(false);
                document = null;

                wordApp.Quit();
                wordApp = null;

                MessageBox.Show(
                    "Отчёт успешно сохранён в Word!",
                    "Экспорт",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка экспорта в Word:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                if (document != null)
                {
                    try
                    {
                        document.Close(false);
                    }
                    catch { }
                }

                if (wordApp != null)
                {
                    try
                    {
                        wordApp.Quit();
                    }
                    catch { }
                }

                if (document != null)
                    Marshal.ReleaseComObject(document);

                if (wordApp != null)
                    Marshal.ReleaseComObject(wordApp);

                // Удаляем временные изображения
                foreach (string path in imagePaths)
                {
                    try
                    {
                        if (File.Exists(path))
                            File.Delete(path);
                    }
                    catch { }
                }
            }
        }

        // Добавление диаграммы в документ Word
        private void AddWordChart(
            Word.Selection selection,
            string title,
            string imagePath)
        {
            selection.Font.Bold = 1;
            selection.Font.Size = 15;

            selection.TypeText(title);
            selection.TypeParagraph();

            selection.Font.Bold = 0;
            selection.Font.Size = 11;

            selection.InlineShapes.AddPicture(
                imagePath,
                false,
                true);

            selection.TypeParagraph();
            selection.TypeParagraph();
        }
    }
}
