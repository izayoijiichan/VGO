// ----------------------------------------------------------------------
// @Namespace : Vgo.Serialization.SystemTextJson.CoreConverters
// @Class     : VgoMeshPrimitiveAttributesJsonConverter
// ----------------------------------------------------------------------
#nullable enable
namespace Vgo.Serialization.SystemTextJson.CoreConverters
{
    using Color3 = Vgo.Core.Color3;
    using Color4 = Vgo.Core.Color4;
    using VgoMeshPrimitiveAttributes = Vgo.Core.VgoMeshPrimitiveAttributes;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.Json;
    using System.Text.Json.Serialization;

    /// <summary>
    /// VgoMeshPrimitiveAttributes Json Converter
    /// </summary>
    public class VgoMeshPrimitiveAttributesJsonConverter : JsonConverter<VgoMeshPrimitiveAttributes>
    {
        /// <summary>
        /// Reads the JSON representation of the object.
        /// </summary>
        /// <param name="reader">The JSON reader to read from.</param>
        /// <param name="objectType">Type of the object.</param>
        /// <param name="serializer">The serializer options.</param>
        /// <returns>The object value.</returns>
        public override VgoMeshPrimitiveAttributes? Read(ref Utf8JsonReader reader, Type objectType, JsonSerializerOptions serializer)
        {
            Dictionary<string, int>? dictionary;

            if (reader.TokenType == JsonTokenType.StartArray)
            {
                var kvp = JsonSerializer.Deserialize<KeyValuePair<string, int>[]>(ref reader, serializer);

                if (kvp is null)
                {
                    return null;
                }

                dictionary = kvp.ToDictionary(x => x.Key, x => x.Value);
            }
            else
            {
                dictionary = JsonSerializer.Deserialize<Dictionary<string, int>>(ref reader, serializer);
            }

            if (dictionary is null)
            {
                return null;
            }

            return new VgoMeshPrimitiveAttributes(dictionary);
        }

        /// <summary>
        /// Writes the JSON representation of the object.
        /// </summary>
        /// <param name="writer">The JSON writer to write to.</param>
        /// <param name="value">The value.</param>
        /// <param name="serializer">The serializer options.</param>
        public override void Write(Utf8JsonWriter writer, VgoMeshPrimitiveAttributes value, JsonSerializerOptions serializer)
        {
            Dictionary<string, int> dictionary = new Dictionary<string, int>();

            foreach (KeyValuePair<string, int> attribute in value)
            {
                dictionary.Add(attribute.Key, attribute.Value);
            }

            JsonSerializer.Serialize(writer, dictionary, serializer);
        }
    }
}
