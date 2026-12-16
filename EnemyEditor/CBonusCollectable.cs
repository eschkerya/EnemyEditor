using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace EnemyEditor
{
    public class CBonusDamage : CCollectable
    {
        public CBonusDamage(Point pos, double size, double life) : base(pos, size, life)
        {
            sprite.Fill = System.Windows.Media.Brushes.Red;
        }

        public override bool OnClick(CPlayer player, CController controller, Point mousePos)
        {
            if (!IsMouseOnObject(mousePos)) return false;
            // Эффект: увеличить урон (в реальной игре через контроллер)
            return true;
        }
    }

    public class CBonusGold : CCollectable
    {
        public CBonusGold(Point pos, double size, double life) : base(pos, size, life)
        {
            sprite.Fill = System.Windows.Media.Brushes.Gold;
        }

        public override bool OnClick(CPlayer player, CController controller, Point mousePos)
        {
            if (!IsMouseOnObject(mousePos)) return false;
            // Эффект: добавить золото
            return true;
        }
    }
}