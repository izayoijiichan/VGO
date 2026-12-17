// ----------------------------------------------------------------------
// @Namespace : Vgo.Core
// @Class     : VgoStorage
// ----------------------------------------------------------------------
#nullable enable
namespace Vgo.Core
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Vgo.Core.Buffers;
    using Vgo.Core.Serialization;

    /// <summary>
    /// VGO Storage
    /// </summary>
    public partial class VgoStorage : IVgoStorage
    {
        #region Constants

        /// <summary>The spec major version.</summary>
        public const byte SpecMajorVersion = 2;

        /// <summary>The spec minor version.</summary>
        public const byte SpecMinorVersion = 5;

        #endregion

        #region Fields

        /// <summary>Vgo BSON Serializer.</summary>
        protected readonly IVgoBsonSerializer? _VgoBsonSerializer;

        /// <summary>Vgo JSON Serializer settings.</summary>
        protected readonly IVgoJsonSerializer _VgoJsonSerializer;

        /// <summary>The file header.</summary>
        protected VgoHeader _Header = default;

        /// <summary>The index map of chunks.</summary>
        protected VgoIndexChunkDataElement[]? _ChunkIndexMap;

        /// <summary>The asset info.</summary>
        protected VgoAssetInfo? _AssetInfo;

        /// <summary>The layout.</summary>
        protected VgoLayout _Layout;

        /// <summary>List of the resource accessor.</summary>
        protected List<VgoResourceAccessor>? _ResourceAccessors;

        /// <summary>The resource.</summary>
        /// <remarks>for export.</remarks>
        protected IByteBuffer? _Resource;

        /// <summary>The segmented resource data.</summary>
        /// <remarks>for import.</remarks>
        protected VgoResourceDataCollection? _SegmentResourceData;

        #endregion

        #region Properties

        /// <summary>The type of the geometry coordinates.</summary>
        public VgoGeometryCoordinate GeometryCoordinate => _Header.GeometryCoordinate;

        /// <summary>The type of the UV coordinates.</summary>
        public VgoUVCoordinate UVCoordinate => _Header.UVCoordinate;

        /// <summary>The asset info.</summary>
        public VgoAssetInfo? AssetInfo => _AssetInfo;

        /// <summary>The layout.</summary>
        public VgoLayout Layout => _Layout;

        /// <summary>List of the resource accessor.</summary>
        public List<VgoResourceAccessor>? ResourceAccessors => _ResourceAccessors;

        /// <summary>Whether spec version is 2.4 or lower.</summary>
        public bool IsSpecVersion_2_4_orLower => (_Header.MajorVersion == 2) && (_Header.MinorVersion <= 4);

        #endregion

        #region Constructors

        /// <summary>
        /// Create a new instance of VgoStorage.
        /// </summary>
        /// <param name="jsonSerializer">The JSON serializer.</param>
        /// <param name="bsonSerializer">The BSON serializer.</param>
        /// <remarks>for Import</remarks>
        public VgoStorage(
            IVgoJsonSerializer jsonSerializer,
            IVgoBsonSerializer? bsonSerializer = null)
        {
            ThrowHelper.ThrowExceptionIfArgumentIsNull(nameof(jsonSerializer), jsonSerializer);

            _VgoJsonSerializer = jsonSerializer;
            _VgoBsonSerializer = bsonSerializer;

            _Layout = new VgoLayout();
        }

        /// <summary>
        /// Create a new instance of VgoStorage with resource.
        /// </summary>
        /// <param name="resource">The resource.</param>
        /// <param name="geometryCoordinate">The type of the geometry coordinates.</param>
        /// <param name="uvCoordinate">The type of the UV coordinates.</param>
        /// <param name="jsonSerializer">The JSON serializer.</param>
        /// <param name="bsonSerializer">The BSON serializer.</param>
        /// <remarks>for Export</remarks>
        public VgoStorage(
            IByteBuffer resource,
            VgoGeometryCoordinate geometryCoordinate,
            VgoUVCoordinate uvCoordinate,
            IVgoJsonSerializer jsonSerializer,
            IVgoBsonSerializer? bsonSerializer = null)
        {
            ThrowHelper.ThrowExceptionIfArgumentIsNull(nameof(resource), resource);
            ThrowHelper.ThrowExceptionIfArgumentIsNull(nameof(jsonSerializer), jsonSerializer);

            _VgoJsonSerializer = jsonSerializer;
            _VgoBsonSerializer = bsonSerializer;

            _Header.Magic = (uint)VgoChunkTypeID.Vgo;
            _Header.DataLength = 8;
            _Header.MajorVersion = SpecMajorVersion;
            _Header.MinorVersion = SpecMinorVersion;
            _Header.GeometryCoordinate = geometryCoordinate;
            _Header.UVCoordinate = uvCoordinate;

            _Layout = new VgoLayout();

            _ResourceAccessors = new List<VgoResourceAccessor>();

            _Resource = resource;
        }

        #endregion

        #region Public Methods

        public void SetAssetInfo(VgoAssetInfo assetInfo)
        {
            _AssetInfo = assetInfo;
        }

        #endregion

        #region Protected Methods (JSON or BSON)

        /// <summary>
        /// Serialize a object to JSON or BSON.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <param name="isBson">Specify true if the data is BSON.</param>
        /// <returns>The JSON or BSON.</returns>
        protected virtual byte[] SerializeObject<T>(T? value, bool isBson) where T : class
        {
            if (value == null)
            {
                ThrowHelper.ThrowArgumentNullException(nameof(value));
            }

            try
            {
                if (isBson)
                {
                    if (_VgoBsonSerializer == null)
                    {
                        ThrowHelper.ThrowNotSupportedException("BSON serialization is not configured.");
                    }

                    byte[] bson = _VgoBsonSerializer.SerializeBsonObject(value);

                    return bson;
                }
                else
                {
                    byte[] json = _VgoJsonSerializer.SerializeJsonObject(value);

                    return json;
                }
            }
            catch
            {
                throw;
            }
        }

#if false
        /// <summary>
        /// Deserialize JSON or BSON to a object.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="jsonOrBson">The JSON or BSON.</param>
        /// <param name="isBson">Specify true if the data is BSON.</param>
        /// <param name="rootValueAsArray">Specify true if the root value is an array.</param>
        /// <returns>A object.</returns>
        protected virtual T? DeserializeObject<T>(byte[] jsonOrBson, bool isBson, bool rootValueAsArray = false) where T : class
        {
            try
            {
                T? data;

                if (isBson)
                {
                    if (_VgoBsonSerializer == null)
                    {
                        ThrowHelper.ThrowNotSupportedException("BSON deserialization is not configured.");
                    }

                    data = _VgoBsonSerializer.DeserializeBsonObject<T>(jsonOrBson, rootValueAsArray);
                }
                else
                {
#if NETSTANDARD2_1_OR_GREATER
                    data = _VgoJsonSerializer.DeserializeJson<T>(jsonOrBson.AsSpan());
#else
                    data = _VgoJsonSerializer.DeserializeJson<T>(jsonOrBson);
#endif
                }

                return data;
            }
            catch
            {
                throw;
            }
        }
#endif

        #endregion
    }
}
