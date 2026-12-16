using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.Generic;
using System.Windows;

namespace EnemyEditor
{
    public class CController
    {
        private List<CCollectable> objects = new List<CCollectable>();
        public double Points { get; private set; }

        public void AddObject(CCollectable obj) => objects.Add(obj);
        public void AddPoints(double pts) => Points += pts;

        public void MouseClick(Point mousePos)
        {
            for (int i = objects.Count - 1; i >= 0; i--)
            {
                if (objects[i].OnClick(null, this, mousePos))
                {
                    objects.RemoveAt(i);
                    break;
                }
            }
        }
    }
}