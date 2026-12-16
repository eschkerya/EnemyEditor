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
            CEnemyTemplate newEnemy = new CNormalEnemyTemplate(name, iconName, baseLife, lifeModifier, baseGold, goldModifier, spawnChance);
            Enemies.Add(newEnemy);
        }

        public void SaveToJson(string path)
        {
            var options = new JsonSerializerOptions();
            options.WriteIndented = true;
            options.Converters.Add(new EnemyTemplateConverter());

            string json = JsonSerializer.Serialize(Enemies, options);
            File.WriteAllText(path, json);
        }

        public void LoadFromJson(string path)
        {
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);

                var options = new JsonSerializerOptions();
                options.Converters.Add(new EnemyTemplateConverter());

                List<CEnemyTemplate> loaded = JsonSerializer.Deserialize<List<CEnemyTemplate>>(json, options);
                if (loaded != null)
                {
                    Enemies = loaded;
                }
            }
        }
    }
}