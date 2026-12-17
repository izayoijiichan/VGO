// ----------------------------------------------------------------------
// @Namespace : Vgo.Serialization.SystemTextJson.CoreConverters
// @Class     : VgoExtensionsJsonConverter
// ----------------------------------------------------------------------
#nullable enable
namespace Vgo.Serialization.SystemTextJson.CoreConverters
{
    using System;
    using System.Collections.Generic;
    using System.Text.Json;
    using System.Text.Json.Serialization;
    using VgoExtensions = Vgo.Core.VgoExtensions;

    /// <summary>VgoExtensions JSON converter.</summary>
    public class VgoExtensionsJsonConverter : JsonConverter<VgoExtensions>
    {
        /// <summary>Reads the JSON representation of the object.</summary>
        public override VgoExtensions? Read(ref Utf8JsonReader reader, Type objectType, JsonSerializerOptions serializer)
        {
            var dictionary = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(ref reader, serializer);
            if (dictionary == null)
            {
                return null;
            }

            var extensions = new VgoExtensions(new VgoSystemTextJsonSerializer(serializer));
            foreach (var item in dictionary)
            {
                extensions.Add(new Vgo.Core.ExModel(item.Key, item.Value.GetRawText()));
            }
            return extensions;
        }

        /// <summary>Writes the JSON representation of the object.</summary>
        public override void Write(Utf8JsonWriter writer, VgoExtensions value, JsonSerializerOptions serializer)
        {
            writer.WriteStartObject();
            foreach (var item in value)
            {
                writer.WritePropertyName(item.key);
                using (JsonDocument document = JsonDocument.Parse(item.json))
                {
                    document.RootElement.WriteTo(writer);
                }
            }
            writer.WriteEndObject();
        }
    }
}
