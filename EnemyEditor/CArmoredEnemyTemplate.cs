using System;
using System.Collections.Generic;
using System.Text;

namespace EnemyEditor
{
    public class CArmoredEnemyTemplate : CEnemyTemplate
    {
        public double Armor { get; set; } = 25;

        public CArmoredEnemyTemplate(string name, string iconName, int baseLife, double lifeModifier, int baseGold, double goldModifier, double spawnChance, double armor)
            : base(name, iconName, baseLife, lifeModifier, baseGold, goldModifier, spawnChance)
        {
            Armor = armor;
        }
    }
}