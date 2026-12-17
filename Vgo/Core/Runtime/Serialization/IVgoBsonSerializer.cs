// ----------------------------------------------------------------------
// @Namespace : Vgo.Core.Serialization
// @Interface : IVgoBsonSerializer
// ----------------------------------------------------------------------
#nullable enable
namespace Vgo.Core.Serialization
{
    /// <summary>Serializes and deserializes BSON values.</summary>
    public interface IVgoBsonSerializer
    {
        /// <summary>Serialize a value to BSON.</summary>
        byte[] SerializeBsonObject<T>(T value);

        /// <summary>Deserialize a value from BSON.</summary>
        T? DeserializeBsonObject<T>(byte[] bson, bool rootValueAsArray = false) where T : class;
    }
}
