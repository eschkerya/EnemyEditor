using System;
using System.Collections.Generic;
using System.Text;
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace EnemyEditor
{
    public class EnemyTemplateConverter : JsonConverter<CEnemyTemplate>
    {
        public override CEnemyTemplate Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using (JsonDocument doc = JsonDocument.ParseValue(ref reader))
            {
                string type = doc.RootElement.GetProperty("$type").GetString();
                return type switch
                {
                    "CArmoredEnemyTemplate" => JsonSerializer.Deserialize<CArmoredEnemyTemplate>(doc.RootElement.GetRawText(), options),
                    "CNormalEnemyTemplate" => JsonSerializer.Deserialize<CNormalEnemyTemplate>(doc.RootElement.GetRawText(), options),
                    _ => throw new NotSupportedException($"Unknown type: {type}")
                };
            }
        }

        public override void Write(Utf8JsonWriter writer, CEnemyTemplate value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteString("$type", value.GetType().Name);
            var json = JsonSerializer.Serialize(value, value.GetType(), options);
            using (JsonDocument doc = JsonDocument.Parse(json))
            {
                foreach (var prop in doc.RootElement.EnumerateObject())
                    prop.WriteTo(writer);
            }
            writer.WriteEndObject();
        }
    }
}