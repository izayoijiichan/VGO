// ----------------------------------------------------------------------
// @Namespace : Vgo.Core
// @Class     : VgoGeneratorInfo
// ----------------------------------------------------------------------
#nullable enable
namespace Vgo.Core
{
    using Vgo.Core.Serialization;
    using System;

    /// <summary>
    /// VGO Generator Info
    /// </summary>
    [Serializable]
    [JsonObject("vgo.generatorInfo")]
    public class VgoGeneratorInfo
    {
        #region Fields

        /// <summary>Generator Name</summary>
        [JsonProperty("name", Required = Required.Always)]
        public string? name = null;

        /// <summary>Generator Version</summary>
        [JsonProperty("version", Required = Required.Always)]
        public string? version = null;

        #endregion

        #region Constructors

        /// <summary>
        /// Create a new instance of VgoGeneratorInfo.
        /// </summary>
        public VgoGeneratorInfo() { }

        /// <summary>
        /// Create a new instance of VgoGeneratorInfo by specifying VgoGeneratorInfo.
        /// </summary>
        /// <param name="generatorInfo"></param>
        public VgoGeneratorInfo(in VgoGeneratorInfo generatorInfo)
        {
            if (generatorInfo != null)
            {
                name = generatorInfo.name;
                version = generatorInfo.version;
            }
        }

        #endregion
    }
}