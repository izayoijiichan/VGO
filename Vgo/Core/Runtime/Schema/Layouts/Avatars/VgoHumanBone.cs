// ----------------------------------------------------------------------
// @Namespace : Vgo.Core
// @Class     : VgoHumanBone
// ----------------------------------------------------------------------
#nullable enable
namespace Vgo.Core
{
    using Vgo.Core.Serialization;
    using System;

    /// <summary>
    /// VGO Human Bone
    /// </summary>
    [Serializable]
    [JsonObject("humanBone")]
    public class VgoHumanBone
    {
        /// <summary>The human body bone.</summary>
        [JsonProperty("humanBodyBone", Required = Required.Always)]
        public HumanBodyBones humanBodyBone;

        /// <summary>The index of the node.</summary>
        [JsonProperty("nodeIndex", Required = Required.Always)]
        public int nodeIndex;
    }
}