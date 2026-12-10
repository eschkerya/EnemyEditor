using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace EnemyEditor
{
    public class CEnemyTemplateList
    {
        public List<CEnemyTemplate> Enemies { get; private set; }

        public CEnemyTemplateList()
        {
            Enemies = new List<CEnemyTemplate>();
        }

        public void AddEnemy(string name, string iconName, int baseLife, double lifeModifier, int baseGold, double goldModifier, double spawnChance)
        {
            CEnemyTemplate newEnemy = new CEnemyTemplate(name, iconName, baseLife, lifeModifier, baseGold, goldModifier, spawnChance);
            Enemies.Add(newEnemy);
        }

        public void SaveToJson(string path)
        {
            string json = JsonSerializer.Serialize(Enemies, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }

        public void LoadFromJson(string path)
        {
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                // Вот та самая строка, которую мы чинили. Скобки на месте. эээээ
                Enemies = JsonSerializer.Deserialize<List<CEnemyTemplate>>(json) ?? new List<CEnemyTemplate>();
            }
        }
    }
}