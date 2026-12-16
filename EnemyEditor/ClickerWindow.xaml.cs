using System;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace EnemyEditor
{
    public partial class ClickerWindow : Window
    {
        private Player player;
        private Enemy? currentEnemy;
        private CEnemyTemplateList enemyTemplates;
        private Random rnd = new Random();

        private Cooldown cooldown = new Cooldown(0.5); // 0.5 сек между кликами
        private DispatcherTimer timer;
        private DispatcherTimer sphereTimer;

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

            // Таймер для обновления кулдауна (каждые 50 мс)
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(50);
            timer.Tick += (s, e) => cooldown.Update(0.05);
            timer.Start();

            // Таймер для спавна бонусных сфер (каждые 5 сек)
            sphereTimer = new DispatcherTimer();
            sphereTimer.Interval = TimeSpan.FromSeconds(5);
            sphereTimer.Tick += (s, e) => SpawnBonusSphere();
            sphereTimer.Start();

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

                string imagePath = Path.Combine(iconsFolder, currentEnemy.IconName);

                if (File.Exists(imagePath))
                {
                    EnemyImage.Source = new BitmapImage(new Uri(imagePath, UriKind.Absolute));
                }
                else
                {
                    EnemyImage.Source = null;
                }
            }
            catch
            {
                EnemyImage.Source = null;
            }
        }

        private void SpawnBonusSphere()
        {
            // Спавним случайную сферу (просто для демонстрации, без полной логики)
            // В полной версии — добавлять в Canvas и обрабатывать клики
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

            if (!cooldown.IsReady())
            {
                // Еще не готово — пропускаем
                return;
            }

            cooldown.Reset();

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