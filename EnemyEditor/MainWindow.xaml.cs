using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media.Imaging;
using System.Xml.Linq;

namespace EnemyEditor
{
    public partial class MainWindow : Window
    {
        private CEnemyTemplateList enemyList;
        private string selectedIconName = "default.png"; // Иконка по умолчанию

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

        // Загрузка иконок
        private void LoadIcons_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFolderDialog();
            if (dialog.ShowDialog() == true)
            {
                string path = dialog.FolderName;
                IconsListBox.Items.Clear();
                string[] files = Directory.GetFiles(path, "*.png");

                foreach (string file in files)
                {
                    Image img = new Image
                    {
                        Source = new BitmapImage(new Uri(file)),
                        Height = 64,
                        Margin = new Thickness(5)
                    };
                    IconsListBox.Items.Add(img);
                }
            }
        }

        // Выбор иконки (клик по картинке в списке)
        private void IconsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IconsListBox.SelectedItem is Image selectedImage)
            {
                selectedIconName = System.IO.Path.GetFileName(selectedImage.Source.ToString());
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TbName.Text)) return;

            enemyList.AddEnemy(TbName.Text, selectedIconName,
                int.Parse(TbLife.Text), 1.0,
                int.Parse(TbGold.Text), 1.0, 0.5);

            UpdateUI();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (EnemiesListBox.SelectedItem is CEnemyTemplate selected)
            {
                enemyList.Enemies.Remove(selected);
                UpdateUI();
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            enemyList.SaveToJson("enemies.json");
            MessageBox.Show("Сохранено!");
        }

        private void LoadButton_Click(object sender, RoutedEventArgs e)
        {
            enemyList.LoadFromJson("enemies.json");
            UpdateUI();
        }
    }
}