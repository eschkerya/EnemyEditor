using System;
using System.Collections.Generic;
using System.Text;

namespace EnemyEditor
{
    public class Enemy
    {
        public string Name { get; private set; }
        public BigNumber MaxHealth { get; private set; }
        public BigNumber CurrentHealth { get; private set; }
        public BigNumber RewardGold { get; private set; }
        public string IconName { get; private set; }

        public Enemy(CEnemyTemplate template)
        {
            Name = template.Name;
            IconName = template.IconName;
            MaxHealth = new BigNumber(template.BaseLife.ToString());
            CurrentHealth = MaxHealth;
            RewardGold = new BigNumber(template.BaseGold.ToString());
        }

        public bool TakeDamage(BigNumber damage)
        {
            CurrentHealth = CurrentHealth - damage;
            if (CurrentHealth.ToString() == "0" || CurrentHealth.ToString().StartsWith("-"))
            {
                CurrentHealth = new BigNumber("0");
                return true; // Враг побежден
            }
            return false;
        }
    }
}