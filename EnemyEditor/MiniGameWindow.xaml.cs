using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System;
using System;
using System.Windows.Threading;

namespace EnemyEditor
{
    public partial class MiniGameWindow : Window
    {
        private CController controller = new CController();
        private Random rnd = new Random();
        private DispatcherTimer spawnTimer;
        private DateTime startTime;
        private double gameDuration = 30; // Игра длится 30 секунд

        public MiniGameWindow()
        {
            InitializeComponent();

            // Таймер для спавна кружков каждые 1.5 секунды
            spawnTimer = new DispatcherTimer();
            spawnTimer.Interval = TimeSpan.FromSeconds(1.5);
            spawnTimer.Tick += SpawnTimer_Tick;
            spawnTimer.Start();

            startTime = DateTime.Now;
            SpawnObject(); // Первый кружок сразу
        }

        private void SpawnTimer_Tick(object sender, EventArgs e)
        {
            // Если время вышло — останавливаем спавн
            if ((DateTime.Now - startTime).TotalSeconds >= gameDuration)
            {
                spawnTimer.Stop();
                return;
            }

            SpawnObject();
        }

        private void SpawnObject()
        {
            double size = rnd.Next(30, 60);

            double maxX = Scene.ActualWidth - size - 10;
            double maxY = Scene.ActualHeight - size - 10;
            if (maxX <= 0) maxX = 500;
            if (maxY <= 0) maxY = 300;

            double x = rnd.Next(10, (int)maxX);
            double y = rnd.Next(10, (int)maxY);

            CCollectable obj;
            if (rnd.Next(2) == 0)
                obj = new CPointGiver(new Point(x, y), size, 5);
            else
                obj = new CBonusPoints(new Point(x, y), size, 5);

            controller.AddObject(obj);
            Scene.Children.Add(obj.GetSprite());
        }

        private void Scene_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Point pos = e.GetPosition(Scene);

            // Проверяем, попал ли клик по какому-то кружку
            for (int i = controller.ObjectsCount - 1; i >= 0; i--)
            {
                var obj = controller.GetObjectAt(i);
                if (obj.IsMouseOnObject(pos))
                {
                    // Удаляем кружок с экрана и из контроллера
                    Scene.Children.Remove(obj.GetSprite());
                    controller.RemoveObjectAt(i);

                    // Начисляем очки
                    controller.AddPoints(10);
                    TbPoints.Text = $"Очки: {controller.Points}";
                    break;
                }
            }
        }
    }
}