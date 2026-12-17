// ----------------------------------------------------------------------
// @Namespace : Vgo.Serialization.SystemTextJson.CoreConverters
// @Class     : NullableColor3JsonConverter
// ----------------------------------------------------------------------
#nullable enable
namespace Vgo.Serialization.SystemTextJson.CoreConverters
{
    using Color3 = Vgo.Core.Color3;
    using Color4 = Vgo.Core.Color4;
    using VgoMeshPrimitiveAttributes = Vgo.Core.VgoMeshPrimitiveAttributes;
    using System.Text.Json;
    using System.Text.Json.Serialization;
    using System;

    /// <summary>
    /// Nullable Color3 Json Converter
    /// </summary>
    public class NullableColor3JsonConverter : JsonConverter<Color3?>
    {
        /// <summary>
        /// Determines whether this instance can convert the specified object type.
        /// </summary>
        /// <param name="objectType">Type of the object.</param>
        /// <returns></returns>
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(Color3?);
        }

        /// <summary>
        /// Reads the JSON representation of the object.
        /// </summary>
        /// <param name="reader">The JSON reader to read from.</param>
        /// <param name="objectType">Type of the object.</param>
        /// <remarks>The existing value is not used.</remarks>
        /// <param name="serializer">The serializer options.</param>
        /// <returns>The object value.</returns>
        public override Color3? Read(ref Utf8JsonReader reader, Type objectType, JsonSerializerOptions serializer)
        {
            Color3? value = default;

            float[]? floatArray = JsonSerializer.Deserialize<float[]>(ref reader, serializer);

            if (floatArray != null)
            {
                if (floatArray.Length == 3)
                {
                    value = new Color3(floatArray[0], floatArray[1], floatArray[2]);
                }
                else if (floatArray.Length == 4)
                {
                    // @notice
                    value = new Color3(floatArray[0], floatArray[1], floatArray[2]);
                }
            }

            return value;
        }

        /// <summary>
        /// Writes the JSON representation of the object.
        /// </summary>
        /// <param name="writer">The JSON writer to write to.</param>
        /// <param name="value">The value.</param>
        /// <param name="serializer">The serializer options.</param>
        public override void Write(Utf8JsonWriter writer, Color3? value, JsonSerializerOptions serializer)
        {
            Color3? color = (Color3?)value;

            if (color.HasValue)
            {
                float[] floatArray = new float[] { color.Value.R, color.Value.G, color.Value.B };

                JsonSerializer.Serialize(writer, floatArray, serializer);
            }
        }
    }
}