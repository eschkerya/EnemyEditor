using System;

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
            // Если урон больше или равен текущему здоровью, враг сразу умирает
            // Чтобы не было багов с вычитанием BigNumber, мы просто проверяем это условие
            if (damage.ToString().Length > CurrentHealth.ToString().Length ||
               (damage.ToString().Length == CurrentHealth.ToString().Length && string.Compare(damage.ToString(), CurrentHealth.ToString()) >= 0))
            {
                CurrentHealth = new BigNumber("0");
                return true; // Враг мертв
            }

            // Если урон меньше, просто вычитаем
            CurrentHealth = CurrentHealth - damage;
            return false; // Враг жив
        }
    }
}