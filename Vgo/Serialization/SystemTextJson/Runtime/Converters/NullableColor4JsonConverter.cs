// ----------------------------------------------------------------------
// @Namespace : Vgo.Serialization.SystemTextJson.CoreConverters
// @Class     : NullableColor4JsonConverter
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
    /// Nullable Color4 Json Converter
    /// </summary>
    public class NullableColor4JsonConverter : JsonConverter<Color4?>
    {
        /// <summary>
        /// Determines whether this instance can convert the specified object type.
        /// </summary>
        /// <param name="objectType">Type of the object.</param>
        /// <returns></returns>
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(Color4?);
        }

        /// <summary>
        /// Reads the JSON representation of the object.
        /// </summary>
        /// <param name="reader">The JSON reader to read from.</param>
        /// <param name="objectType">Type of the object.</param>
        /// <remarks>The existing value is not used.</remarks>
        /// <param name="serializer">The serializer options.</param>
        /// <returns>The object value.</returns>
        public override Color4? Read(ref Utf8JsonReader reader, Type objectType, JsonSerializerOptions serializer)
        {
            Color4? value = default;

            float[]? floatArray = JsonSerializer.Deserialize<float[]>(ref reader, serializer);

            if (floatArray != null)
            {
                if (floatArray.Length == 4)
                {
                    value = new Color4(floatArray[0], floatArray[1], floatArray[2], floatArray[3]);
                }
                else if (floatArray.Length == 3)
                {
                    // @notice
                    value = new Color4(floatArray[0], floatArray[1], floatArray[2], 1.0f);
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
        public override void Write(Utf8JsonWriter writer, Color4? value, JsonSerializerOptions serializer)
        {
            Color4? color = (Color4?)value;

            if (color.HasValue)
            {
                float[] floatArray = new float[] { color.Value.R, color.Value.G, color.Value.B, color.Value.A };

                JsonSerializer.Serialize(writer, floatArray, serializer);
            }
        }
    }
}