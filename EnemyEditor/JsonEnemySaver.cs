using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace EnemyEditor
{
    public class JsonEnemySaver : ISaveList<List<CEnemyTemplate>>
    {
        private JsonSerializerOptions options;

        public JsonEnemySaver()
        {
            options = new JsonSerializerOptions();
            options.WriteIndented = true;
            options.Converters.Add(new EnemyTemplateConverter());
        }

        public List<CEnemyTemplate> Load(string path)
        {
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                var loaded = JsonSerializer.Deserialize <List<CEnemyTemplate>>(json, options);
                return loaded ?? new List<CEnemyTemplate>();
            }
            return new List<CEnemyTemplate>();
        }

        public void Save(List<CEnemyTemplate> data, string path)
        {
            string json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(path, json);
        }
    }
}