// ----------------------------------------------------------------------
// @Namespace : Vgo.Serialization.SystemTextJson.CoreConverters
// @Class     : VgoJsonSerializerSettings
// ----------------------------------------------------------------------
#nullable enable
namespace Vgo.Serialization.SystemTextJson.CoreConverters
{
    using System.Text.Json;
    using System.Text.Json.Serialization;
    using Vgo.Serialization.SystemTextJson.CoreConverters;

    /// <summary>
    /// VGO JSON Serializer Settings
    /// </summary>
    public static class VgoJsonSerializerSettings
    {
        /// <summary>Create JSON serializer options for VGO.</summary>
        public static JsonSerializerOptions Create()
        {
            JsonSerializerOptions options = new JsonSerializerOptions
            {
                IncludeFields = true,
                PropertyNameCaseInsensitive = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                NumberHandling = JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.AllowNamedFloatingPointLiterals,
                TypeInfoResolver = new VgoContractResolver()
            };

            options.Converters.Add(new Color3JsonConverter());
            options.Converters.Add(new Color4JsonConverter());
            options.Converters.Add(new Matrix4x4JsonConverter());
            options.Converters.Add(new QuaternionJsonConverter());
            options.Converters.Add(new Vector2JsonConverter());
            options.Converters.Add(new Vector3JsonConverter());
            options.Converters.Add(new Vector4JsonConverter());

            options.Converters.Add(new NullableColor3JsonConverter());
            options.Converters.Add(new NullableColor4JsonConverter());
            options.Converters.Add(new NullableMatrix4x4JsonConverter());
            options.Converters.Add(new NullableQuaternionJsonConverter());
            options.Converters.Add(new NullableVector2JsonConverter());
            options.Converters.Add(new NullableVector3JsonConverter());
            options.Converters.Add(new NullableVector4JsonConverter());
            options.Converters.Add(new VgoExtensionsJsonConverter());
            options.Converters.Add(new VgoMeshPrimitiveAttributesJsonConverter());

            return options;
        }
    }
}
