using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.Generic;
using System.Windows;
using System.Collections.Generic;

namespace EnemyEditor
{
    public class CController
    {
        private List<CCollectable> objects = new List<CCollectable>();
        public double Points { get; private set; }

        public int ObjectsCount => objects.Count;

        public CCollectable GetObjectAt(int index) => objects[index];

        public void AddObject(CCollectable obj) => objects.Add(obj);

        public void RemoveObjectAt(int index) => objects.RemoveAt(index);

        public void AddPoints(double pts) => Points += pts;

        public void MouseClick(Point mousePos)
        {
            for (int i = objects.Count - 1; i >= 0; i--)
            {
                if (objects[i].IsMouseOnObject(mousePos))
                {
                    objects.RemoveAt(i);
                    break;
                }
            }
        }
    }
}