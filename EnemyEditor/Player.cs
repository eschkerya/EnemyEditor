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
            string goldStr = Gold.ToString();
            string costStr = UpgradeCost.ToString();

            // Сравниваем числа нормально
            bool canAfford = goldStr.Length > costStr.Length ||
                            (goldStr.Length == costStr.Length && string.Compare(goldStr, costStr) >= 0);

            if (canAfford)
            {
                Gold = Gold - UpgradeCost;
                Damage = Damage * 1.5;
                UpgradeCost = UpgradeCost * 1.2;
                Lvl++;
                return true;
            }
            return false;
        }
    }
}