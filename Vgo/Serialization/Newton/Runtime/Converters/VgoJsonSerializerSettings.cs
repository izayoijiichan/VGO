// ----------------------------------------------------------------------
// @Namespace : Vgo.Serialization.Newton.CoreConverters
// @Class     : VgoJsonSerializerSettings
// ----------------------------------------------------------------------
#nullable enable
namespace Vgo.Serialization.Newton.CoreConverters
{
    using System.Reflection;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Serialization;

    /// <summary>
    /// VGO JSON Serializer Settings
    /// </summary>
    public static class VgoJsonSerializerSettings
    {
        /// <summary>Create JSON serializer settings for VGO.</summary>
        public static JsonSerializerSettings Create()
        {
            JsonSerializerSettings settings = new JsonSerializerSettings
            {
                ContractResolver = new CoreContractResolver(),
                NullValueHandling = NullValueHandling.Ignore
            };

            settings.Converters.Add(new Color3JsonConverter());
            settings.Converters.Add(new Color4JsonConverter());
            settings.Converters.Add(new Matrix4x4JsonConverter());
            settings.Converters.Add(new QuaternionJsonConverter());
            settings.Converters.Add(new Vector2JsonConverter());
            settings.Converters.Add(new Vector3JsonConverter());
            settings.Converters.Add(new Vector4JsonConverter());
            settings.Converters.Add(new NullableColor3JsonConverter());
            settings.Converters.Add(new NullableColor4JsonConverter());
            settings.Converters.Add(new NullableMatrix4x4JsonConverter());
            settings.Converters.Add(new NullableQuaternionJsonConverter());
            settings.Converters.Add(new NullableVector2JsonConverter());
            settings.Converters.Add(new NullableVector3JsonConverter());
            settings.Converters.Add(new NullableVector4JsonConverter());
            settings.Converters.Add(new VgoExtensionsJsonConverter());
            settings.Converters.Add(new VgoMeshPrimitiveAttributesJsonConverter());

            return settings;
        }

        private sealed class CoreContractResolver : DefaultContractResolver
        {
            protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
            {
                JsonProperty property = base.CreateProperty(member, memberSerialization);
                var attribute = member.GetCustomAttribute<Vgo.Core.Serialization.JsonPropertyAttribute>();
                if (attribute != null)
                {
                    property.PropertyName = attribute.Name;
                    property.Required = attribute.Required == Vgo.Core.Serialization.Required.Always ? Newtonsoft.Json.Required.Always : Newtonsoft.Json.Required.Default;
                    property.DefaultValueHandling = attribute.DefaultValueHandling switch
                    {
                        Vgo.Core.Serialization.DefaultValueHandling.Ignore => Newtonsoft.Json.DefaultValueHandling.Ignore,
                        Vgo.Core.Serialization.DefaultValueHandling.Populate => Newtonsoft.Json.DefaultValueHandling.Populate,
                        Vgo.Core.Serialization.DefaultValueHandling.IgnoreAndPopulate => Newtonsoft.Json.DefaultValueHandling.IgnoreAndPopulate,
                        _ => Newtonsoft.Json.DefaultValueHandling.Include
                    };
                }
                if (member.GetCustomAttribute<Vgo.Core.Serialization.JsonIgnoreAttribute>() != null)
                {
                    property.Ignored = true;
                }
                return property;
            }
        }
    }
}
