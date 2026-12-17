// ----------------------------------------------------------------------
// @Namespace : Vgo.Serialization.SystemTextJson.CoreConverters
// @Class     : NullableQuaternionJsonConverter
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
    using System.Numerics;

    /// <summary>
    /// Nullable System Numerics Quaternion Json Converter
    /// </summary>
    public class NullableQuaternionJsonConverter : JsonConverter<Quaternion?>
    {
        /// <summary>
        /// Determines whether this instance can convert the specified object type.
        /// </summary>
        /// <param name="objectType">Type of the object.</param>
        /// <returns></returns>
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(Quaternion?);
        }

        /// <summary>
        /// Reads the JSON representation of the object.
        /// </summary>
        /// <param name="reader">The JSON reader to read from.</param>
        /// <param name="objectType">Type of the object.</param>
        /// <remarks>The existing value is not used.</remarks>
        /// <param name="serializer">The serializer options.</param>
        /// <returns>The object value.</returns>
        public override Quaternion? Read(ref Utf8JsonReader reader, Type objectType, JsonSerializerOptions serializer)
        {
            Quaternion? value = default;

            float[]? floatArray = JsonSerializer.Deserialize<float[]>(ref reader, serializer);

            if (floatArray != null)
            {
                if (floatArray.Length == 4)
                {
                    value = new Quaternion(floatArray[0], floatArray[1], floatArray[2], floatArray[3]);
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
        public override void Write(Utf8JsonWriter writer, Quaternion? value, JsonSerializerOptions serializer)
        {
            Quaternion? quaternion = (Quaternion?)value;

            if (quaternion.HasValue)
            {
                float[] floatArray = new float[] { quaternion.Value.X, quaternion.Value.Y, quaternion.Value.Z, quaternion.Value.W };

                JsonSerializer.Serialize(writer, floatArray, serializer);
            }
        }
    }
}