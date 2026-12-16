using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;

namespace EnemyEditor
{
    public abstract class CCollectable
    {
        protected Point position;
        protected Ellipse sprite;
        protected double lifetime;

        public CCollectable(Point pos, double size, double life)
        {
            position = pos;
            lifetime = life;
            sprite = new Ellipse
            {
                Width = size,
                Height = size,
                Fill = Brushes.BlueViolet,
                Stroke = Brushes.Black,
                StrokeThickness = 2,
                RenderTransform = new TranslateTransform(pos.X, pos.Y)
            };
        }

        public Ellipse GetSprite() => sprite;

        public bool IsMouseOnObject(Point mousePos)
        {
            return mousePos.X >= position.X && mousePos.X <= position.X + sprite.Width &&
                   mousePos.Y >= position.Y && mousePos.Y <= position.Y + sprite.Height;
        }

        public abstract bool OnClick(CPlayer player, CController controller, Point mousePos);
    }
}