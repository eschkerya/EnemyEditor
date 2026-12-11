using System;
using System.Collections.Generic;
using System.Text;

namespace EnemyEditor
{
    public class Player
    {
        public BigNumber Gold { get; private set; }
        public BigNumber Damage { get; private set; }
        public BigNumber UpgradeCost { get; private set; }
        public int Lvl { get; private set; }

        public Player()
        {
            Gold = new BigNumber("0");
            Damage = new BigNumber("1");
            UpgradeCost = new BigNumber("10");
            Lvl = 1;
        }

        public void AddGold(BigNumber amount)
        {
            Gold = Gold + amount;
        }

        public bool TryUpgrade()
        {
            // Упрощенная проверка, что золота хватает (по длине строки)
            if (Gold.ToString().Length >= UpgradeCost.ToString().Length)
            {
                Gold = Gold - UpgradeCost;
                Damage = Damage * 1.5; // Увеличиваем урон
                UpgradeCost = UpgradeCost * 2.0; // Дорожает апгрейд
                Lvl++;
                return true;
            }
            return false;
        }
    }
}