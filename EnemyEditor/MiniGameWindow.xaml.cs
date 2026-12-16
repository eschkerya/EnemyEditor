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


namespace EnemyEditor
{
    public partial class MiniGameWindow : Window
    {
        private CController controller = new CController();
        private Random rnd = new Random();

        public MiniGameWindow()
        {
            InitializeComponent();
            SpawnObject();
        }

        private void SpawnObject()
        {
            var obj = new CPointGiver(
                new Point(rnd.Next(50, 500), rnd.Next(50, 350)),
                30, 5);
            controller.AddObject(obj);
            Scene.Children.Add(obj.GetSprite());
        }

        private void Scene_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Point pos = e.GetPosition(Scene);
            controller.MouseClick(pos);
            TbPoints.Text = $"Очки: {controller.Points}";
            SpawnObject();
        }
    }
}