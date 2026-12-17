// ----------------------------------------------------------------------
// @Namespace : Vgo.Serialization.SystemTextJson.CoreConverters
// @Class     : NullableMatrix4x4JsonConverter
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
    /// Nullable System Numerics Matrix4x4 Json Converter
    /// </summary>
    public class NullableMatrix4x4JsonConverter : JsonConverter<Matrix4x4?>
    {
        /// <summary>
        /// Determines whether this instance can convert the specified object type.
        /// </summary>
        /// <param name="objectType">Type of the object.</param>
        /// <returns></returns>
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(Matrix4x4?);
        }

        /// <summary>
        /// Reads the JSON representation of the object.
        /// </summary>
        /// <param name="reader">The JSON reader to read from.</param>
        /// <param name="objectType">Type of the object.</param>
        /// <remarks>The existing value is not used.</remarks>
        /// <param name="serializer">The serializer options.</param>
        /// <returns>The object value.</returns>
        public override Matrix4x4? Read(ref Utf8JsonReader reader, Type objectType, JsonSerializerOptions serializer)
        {
            Matrix4x4? value = default;

            float[]? floatArray = JsonSerializer.Deserialize<float[]>(ref reader, serializer);

            if (floatArray != null)
            {
                if (floatArray.Length == 16)
                {
                    value = new Matrix4x4(
                        floatArray[0],
                        floatArray[1],
                        floatArray[2],
                        floatArray[3],
                        floatArray[4],
                        floatArray[5],
                        floatArray[6],
                        floatArray[7],
                        floatArray[8],
                        floatArray[9],
                        floatArray[10],
                        floatArray[11],
                        floatArray[12],
                        floatArray[13],
                        floatArray[14],
                        floatArray[15]
                    );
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
        public override void Write(Utf8JsonWriter writer, Matrix4x4? value, JsonSerializerOptions serializer)
        {
            Matrix4x4? nullableMatrix = (Matrix4x4?)value;

            if (nullableMatrix.HasValue)
            {
                Matrix4x4 m = nullableMatrix.Value;

                float[] floatArray = new float[]
                {
                    m.M11, m.M12, m.M13, m.M14,
                    m.M21, m.M22, m.M23, m.M24,
                    m.M31, m.M32, m.M33, m.M34,
                    m.M41, m.M42, m.M43, m.M44
                };

                JsonSerializer.Serialize(writer, floatArray, serializer);
            }
        }
    }
}