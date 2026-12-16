using System;
using System.Collections.Generic;
using System.Text;

namespace EnemyEditor
{
    public interface ISaveList<T>
    {
        T Load(string path);
        void Save(T data, string path);
    }
}