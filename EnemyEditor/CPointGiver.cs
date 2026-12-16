using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace EnemyEditor
{
    public class CPointGiver : CCollectable
    {
        private double pointsValue;

        public CPointGiver(Point pos, double size, double life) : base(pos, size, life)
        {
            pointsValue = 10;
            sprite.Fill = System.Windows.Media.Brushes.Green;
        }

        public override bool OnClick(CPlayer player, CController controller, Point mousePos)
        {
            if (!IsMouseOnObject(mousePos)) return false;
            controller.AddPoints(pointsValue);
            return true;
        }
    }
}