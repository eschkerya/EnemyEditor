using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace EnemyEditor
{
    public partial class MainWindow : Window
    {
        private CEnemyTemplateList enemyList;
        private string selectedIconName = "default.png";

        public MainWindow()
        {
            InitializeComponent();
            enemyList = new CEnemyTemplateList();
        }

        private void UpdateUI()
        {
            EnemiesListBox.ItemsSource = null;
            EnemiesListBox.ItemsSource = enemyList.Enemies;
        }

        private void LoadIcons_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFolderDialog();
            if (dialog.ShowDialog() == true)
            {
                string path = dialog.FolderName;

                // СОХРАНЯЕМ ПУТЬ В ФАЙЛ, ЧТОБЫ КЛИКЕР ЕГО ВИДЕЛ
                File.WriteAllText("icons_path.txt", path);

                IconsListBox.Items.Clear();
                string[] files = Directory.GetFiles(path, "*.*", SearchOption.TopDirectoryOnly);
                int count = 0;

                foreach (string file in files)
                {
                    string ext = Path.GetExtension(file).ToLower();
                    if (ext == ".png" || ext == ".jpg" || ext == ".jpeg")
                    {
                        try
                        {
                            Image img = new Image
                            {
                                Source = new BitmapImage(new Uri(file, UriKind.Absolute)),
                                Height = 64,
                                Margin = new Thickness(5),
                                ToolTip = Path.GetFileName(file)
                            };
                            IconsListBox.Items.Add(img);
                            count++;
                        }
                        catch { }
                    }
                }

                if (count == 0)
                {
                    MessageBox.Show("В выбранной папке не найдено картинок!\nПуть: " + path);
                }
            }
        }

        private void IconsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IconsListBox.SelectedItem is Image selectedImage)
            {
                selectedIconName = System.IO.Path.GetFileName(selectedImage.Source.ToString());
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TbName.Text))
            {
                MessageBox.Show("Введите имя врага!");
                return;
            }

            try
            {
                enemyList.AddEnemy(TbName.Text, selectedIconName,
                    int.Parse(TbLife.Text), 1.0,
                    int.Parse(TbGold.Text), 1.0, 0.5);

                UpdateUI();
            }
            catch
            {
                MessageBox.Show("Проверьте, что здоровье и золото — это числа!");
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (EnemiesListBox.SelectedItem is CEnemyTemplate selected)
            {
                enemyList.Enemies.Remove(selected);
                UpdateUI();
            }
            else
            {
                MessageBox.Show("Выберите врага из списка, чтобы удалить.");
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            enemyList.SaveToJson("enemies.json");
            MessageBox.Show("Успешно сохранено в enemies.json!");
        }

        private void LoadButton_Click(object sender, RoutedEventArgs e)
        {
            enemyList.LoadFromJson("enemies.json");
            UpdateUI();
            MessageBox.Show("Загружено из enemies.json!");
        }
        private void OpenClicker_Click(object sender, RoutedEventArgs e)
        {
            ClickerWindow clicker = new ClickerWindow();
            clicker.Show();
        }
        private void OpenMiniGame_Click(object sender, RoutedEventArgs e)
        {
            MiniGameWindow mini = new MiniGameWindow();
            mini.Show();
        }
    }
}