using System;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace EnemyEditor
{
    public partial class ClickerWindow : Window
    {
        private Player player;
        private Enemy? currentEnemy;
        private CEnemyTemplateList enemyTemplates;
        private Random rnd = new Random();

        public ClickerWindow()
        {
            InitializeComponent();
            player = new Player();

            enemyTemplates = new CEnemyTemplateList();
            enemyTemplates.LoadFromJson("enemies.json");

            if (enemyTemplates.Enemies.Count == 0)
            {
                enemyTemplates.AddEnemy("Снеговик", "snowman.png", 10, 1.0, 5, 1.0, 1.0);
            }

            SpawnEnemy();
            UpdateUI();
        }

        private void SpawnEnemy()
        {
            var template = enemyTemplates.Enemies[rnd.Next(enemyTemplates.Enemies.Count)];
            currentEnemy = new Enemy(template);

            TbEnemyName.Text = currentEnemy.Name;
            TbEnemyHealth.Text = $"HP: {currentEnemy.CurrentHealth.ToString()}";

            try
            {
                string iconsFolder = "";
                if (File.Exists("icons_path.txt"))
                {
                    iconsFolder = File.ReadAllText("icons_path.txt");
                }

                // Собираем путь: Папка_иконок + Имя_файла_из_JSON
                string imagePath = Path.Combine(iconsFolder, currentEnemy.IconName);

                if (File.Exists(imagePath))
                {
                    EnemyImage.Source = new BitmapImage(new Uri(imagePath, UriKind.Absolute));
                }
                else
                {
                    EnemyImage.Source = null; // Красный квадрат, если нет файла
                }
            }
            catch
            {
                EnemyImage.Source = null;
            }
        }

        private void UpdateUI()
        {
            TbGold.Text = player.Gold.ToString();
            TbDamage.Text = player.Damage.ToString();
            TbLevel.Text = player.Lvl.ToString();
            TbUpgradeCost.Text = player.UpgradeCost.ToString();
        }

        private void EnemyImage_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (currentEnemy == null) return;

            bool isDead = currentEnemy.TakeDamage(player.Damage);
            TbEnemyHealth.Text = $"HP: {currentEnemy.CurrentHealth.ToString()}";

            if (isDead)
            {
                player.AddGold(currentEnemy.RewardGold);
                SpawnEnemy();
                UpdateUI();
            }
        }

        private void UpgradeButton_Click(object sender, RoutedEventArgs e)
        {
            if (player.TryUpgrade())
            {
                UpdateUI();
            }
            else
            {
                MessageBox.Show("Не хватает золота!");
            }
        }

        private void NextEnemyButton_Click(object sender, RoutedEventArgs e)
        {
            SpawnEnemy();
        }
    }
}