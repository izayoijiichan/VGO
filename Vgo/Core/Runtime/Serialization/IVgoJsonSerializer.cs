// ----------------------------------------------------------------------
// @Namespace : Vgo.Core.Serialization
// @Interface : IVgoJsonSerializer
// ----------------------------------------------------------------------
#nullable enable
namespace Vgo.Core.Serialization
{
    using System;

    /// <summary>
    /// Serializes and deserializes VGO JSON values.
    /// </summary>
    public interface IVgoJsonSerializer
    {
        /// <summary>Serialize a value to JSON.</summary>
        string SerializeJson<T>(T value);

        /// <summary>Serializes an object to UTF-8 JSON.</summary>
        byte[] SerializeJsonObject<T>(T value);

        /// <summary>Deserialize a value from JSON.</summary>
        T? DeserializeJson<T>(string json);

        /// <summary>Deserialize a value from JSON.</summary>
        T? DeserializeJson<T>(byte[] utf8json);

#if NETSTANDARD2_1_OR_GREATER
        /// <inheritdoc />
        T? DeserializeJson<T>(ReadOnlySpan<byte> utf8json);
#endif
    }
}
