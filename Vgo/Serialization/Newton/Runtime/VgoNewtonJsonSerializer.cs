// ----------------------------------------------------------------------
// @Namespace : Vgo.Serialization.Newton
// @Class     : VgoNewtonJsonSerializer
// ----------------------------------------------------------------------
#nullable enable
namespace Vgo.Serialization.Newton
{
    using Newtonsoft.Json;
    using System;
    using System.Text;
    using Vgo.Core.Serialization;

    /// <summary>Newtonsoft.Json serializer for the shared VGO model.</summary>
    public sealed class VgoNewtonJsonSerializer : IVgoJsonSerializer, IVgoBsonSerializer
    {
        private readonly JsonSerializerSettings _Settings;

        private readonly JsonSerializer _BsonSerializer;

        /// <summary>Create a serializer using the VGO defaults.</summary>
        public VgoNewtonJsonSerializer()
        {
            _Settings = CoreConverters.VgoJsonSerializerSettings.Create();

            _BsonSerializer = JsonSerializer.Create(_Settings);
            _BsonSerializer.NullValueHandling = NullValueHandling.Include;
        }

        /// <summary>Create a serializer using the specified settings.</summary>
        public VgoNewtonJsonSerializer(JsonSerializerSettings settings)
        {
            _Settings = settings;

            _BsonSerializer = JsonSerializer.Create(_Settings);
            _BsonSerializer.NullValueHandling = NullValueHandling.Include;
        }

        /// <inheritdoc />
        public string SerializeJson<T>(T value)
            => JsonConvert.SerializeObject(value, _Settings);

        public byte[] SerializeJsonObject<T>(T value)
            => Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(value, _Settings));

        /// <inheritdoc />
        public T? DeserializeJson<T>(string json)
            => JsonConvert.DeserializeObject<T>(json, _Settings);

        /// <inheritdoc />
        public T? DeserializeJson<T>(byte[] utf8json)
            => JsonConvert.DeserializeObject<T>(Encoding.UTF8.GetString(utf8json), _Settings);

#if NETSTANDARD2_1_OR_GREATER
        /// <inheritdoc />
        public T? DeserializeJson<T>(ReadOnlySpan<byte> utf8json)
            => JsonConvert.DeserializeObject<T>(Encoding.UTF8.GetString(utf8json), _Settings);
#endif

#pragma warning disable 618
        /// <inheritdoc />
        public byte[] SerializeBsonObject<T>(T value)
        {
            using var stream = new System.IO.MemoryStream();
            using var writer = new Newtonsoft.Json.Bson.BsonWriter(stream);
            _BsonSerializer.Serialize(writer, value);
            return stream.ToArray();
        }

        /// <inheritdoc />
        public T? DeserializeBsonObject<T>(byte[] bson, bool rootValueAsArray = false) where T : class
        {
            using var stream = new System.IO.MemoryStream(bson);
            using var reader = new Newtonsoft.Json.Bson.BsonReader(stream) { ReadRootValueAsArray = rootValueAsArray };
            return _BsonSerializer.Deserialize<T>(reader);
        }
#pragma warning restore 618
    }
}
