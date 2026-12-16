using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;

namespace EnemyEditor
{
    public class CEnemyTemplateList
    {
        public List<CEnemyTemplate> Enemies { get; private set; }
        private ISaveList<List<CEnemyTemplate>> saver;

        public CEnemyTemplateList()
        {
            Enemies = new List<CEnemyTemplate>();
            saver = new JsonEnemySaver();
        }

        public void AddEnemy(string name, string iconName, int baseLife, double lifeModifier, int baseGold, double goldModifier, double spawnChance)
        {
            CEnemyTemplate newEnemy = new CNormalEnemyTemplate(name, iconName, baseLife, lifeModifier, baseGold, goldModifier, spawnChance);
            Enemies.Add(newEnemy);
        }

        public void SaveToJson(string path)
        {
            saver.Save(Enemies, path);
        }

        public void LoadFromJson(string path)
        {
            var loaded = saver.Load(path);
            if (loaded != null)
                Enemies = loaded;
        }
    }
}