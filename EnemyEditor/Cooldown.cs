using System;
using System.Collections.Generic;
using System.Text;

namespace EnemyEditor
{
    public class Cooldown
    {
        public double CurrentTime { get; private set; }
        public double MaxTime { get; private set; }

        public Cooldown(double maxTime)
        {
            MaxTime = maxTime;
            CurrentTime = maxTime;
        }

        public bool IsReady()
        {
            return CurrentTime <= 0;
        }

        public void Update(double delta)
        {
            if (CurrentTime > 0)
                CurrentTime -= delta;
        }

        public void Reset()
        {
            CurrentTime = MaxTime;
        }

        public void DecreaseMaxTime(double amount)
        {
            MaxTime -= amount;
            if (MaxTime < 0.1) MaxTime = 0.1;
        }
    }
}