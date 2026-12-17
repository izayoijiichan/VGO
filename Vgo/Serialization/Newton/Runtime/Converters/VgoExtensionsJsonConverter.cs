// ----------------------------------------------------------------------
// @Namespace : Vgo.Serialization.Newton.CoreConverters
// @Class     : VgoExtensionsJsonConverter
// ----------------------------------------------------------------------
#nullable enable
namespace Vgo.Serialization.Newton.CoreConverters
{
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using System;
    using System.Collections.Generic;
    using VgoExtensions = Vgo.Core.VgoExtensions;

    /// <summary>VgoExtensions JSON converter.</summary>
    public class VgoExtensionsJsonConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(VgoExtensions);
        }

        public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
        {
            var dictionary = serializer.Deserialize<Dictionary<string, JRaw>>(reader);
            if (dictionary == null)
            {
                return null;
            }

            var extensions = new VgoExtensions(new VgoNewtonJsonSerializer());
            foreach (var item in dictionary)
            {
                extensions.Add(new Vgo.Core.ExModel(item.Key, item.Value.ToString()));
            }
            return extensions;
        }

        public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
        {
            if (value is VgoExtensions extensions)
            {
                writer.WriteStartObject();
                foreach (var item in extensions)
                {
                    writer.WritePropertyName(item.key);
#pragma warning disable 618
                    if (writer is Newtonsoft.Json.Bson.BsonWriter)
#pragma warning restore 618
                    {
                        using var text = new System.IO.StringReader(item.json);
                        using var reader = new JsonTextReader(text) { DateParseHandling = DateParseHandling.None };
                        JToken.ReadFrom(reader).WriteTo(writer);
                    }
                    else
                    {
                        writer.WriteRawValue(item.json);
                    }
                }
                writer.WriteEndObject();
            }
        }
    }
}
