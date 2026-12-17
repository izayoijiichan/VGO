// ----------------------------------------------------------------------
// @Namespace : Vgo.Serialization.SystemTextJson
// @Class     : VgoSystemTextJsonSerializer
// ----------------------------------------------------------------------
#nullable enable
#if SYSTEM_TEXT_JSON_ENABLED
namespace Vgo.Serialization.SystemTextJson
{
    using System;
    using System.Text.Json;
    using Vgo.Core.Serialization;

    /// <summary>System.Text.Json serializer for the shared VGO model.</summary>
    public sealed class VgoSystemTextJsonSerializer : IVgoJsonSerializer
    {
        private readonly JsonSerializerOptions _Options;

        /// <summary>Create a serializer using the VGO defaults.</summary>
        public VgoSystemTextJsonSerializer()
        {
            _Options = CoreConverters.VgoJsonSerializerSettings.Create();
        }

        /// <summary>Create a serializer using the specified options.</summary>
        public VgoSystemTextJsonSerializer(JsonSerializerOptions options)
        {
            _Options = options;
        }

        /// <inheritdoc />
        public string SerializeJson<T>(T value)
        {
            return JsonSerializer.Serialize(value, _Options);
        }

        /// <inheritdoc />
        public byte[] SerializeJsonObject<T>(T value)
        {
            return JsonSerializer.SerializeToUtf8Bytes(value, _Options);
        }

        /// <inheritdoc />
        public T? DeserializeJson<T>(string json)
        {
            return JsonSerializer.Deserialize<T>(json, _Options);
        }

        /// <inheritdoc />
        public T? DeserializeJson<T>(byte[] utf8json)
        {
            return JsonSerializer.Deserialize<T>(utf8json, _Options);
        }

#if NETSTANDARD2_1_OR_GREATER
        /// <inheritdoc />
        public T? DeserializeJson<T>(ReadOnlySpan<byte> utf8json)
        {
            return JsonSerializer.Deserialize<T>(utf8json, _Options);
        }
#endif
    }
}
#endif
