using System.Windows;

namespace EnemyEditor
{
    public class CBonusPoints : CCollectable
    {
        public CBonusPoints(Point pos, double size, double life) : base(pos, size, life)
        {
            sprite.Fill = System.Windows.Media.Brushes.Gold;
        }

        public override bool OnClick(CPlayer player, CController controller, Point mousePos)
        {
            if (!IsMouseOnObject(mousePos)) return false;
            controller.AddPoints(50); // Даёт 50 очков вместо 10
            return true;
        }
    }
}