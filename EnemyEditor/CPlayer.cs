using System;
using System.Collections.Generic;
using System.Text;

namespace EnemyEditor
{
    public class CPlayer
    {
        public double Points { get; private set; }
        public void AddPoints(double amount) => Points += amount;
    }
}