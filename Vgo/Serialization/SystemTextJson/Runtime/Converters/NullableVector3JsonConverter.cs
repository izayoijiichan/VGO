// ----------------------------------------------------------------------
// @Namespace : Vgo.Serialization.SystemTextJson.CoreConverters
// @Class     : NullableVector3JsonConverter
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
    /// Nullable System Numerics  Vector3 Json Converter
    /// </summary>
    public class NullableVector3JsonConverter : JsonConverter<Vector3?>
    {
        /// <summary>
        /// Determines whether this instance can convert the specified object type.
        /// </summary>
        /// <param name="objectType">Type of the object.</param>
        /// <returns></returns>
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(Vector3?);
        }

        /// <summary>
        /// Reads the JSON representation of the object.
        /// </summary>
        /// <param name="reader">The JSON reader to read from.</param>
        /// <param name="objectType">Type of the object.</param>
        /// <remarks>The existing value is not used.</remarks>
        /// <param name="serializer">The serializer options.</param>
        /// <returns>The object value.</returns>
        public override Vector3? Read(ref Utf8JsonReader reader, Type objectType, JsonSerializerOptions serializer)
        {
            Vector3? value = default;

            float[]? floatArray = JsonSerializer.Deserialize<float[]>(ref reader, serializer);

            if (floatArray != null)
            {
                if (floatArray.Length == 3)
                {
                    value = new Vector3(floatArray[0], floatArray[1], floatArray[2]);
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
        public override void Write(Utf8JsonWriter writer, Vector3? value, JsonSerializerOptions serializer)
        {
            Vector3? vector3 = (Vector3?)value;

            if (vector3.HasValue)
            {
                float[] floatArray = new float[] { vector3.Value.X, vector3.Value.Y, vector3.Value.Z };

                JsonSerializer.Serialize(writer, floatArray, serializer);
            }
        }
    }
}