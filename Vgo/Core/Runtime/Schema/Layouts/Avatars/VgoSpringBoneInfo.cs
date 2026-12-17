// ----------------------------------------------------------------------
// @Namespace : Vgo.Core
// @Class     : VgoSpringBoneInfo
// ----------------------------------------------------------------------
#nullable enable
namespace Vgo.Core
{
    using Vgo.Core.Serialization;
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// VGO Spring Bone Info
    /// </summary>
    [Serializable]
    public class VgoSpringBoneInfo
    {
        /// <summary>List of spring bone groups.</summary>
        [JsonProperty("springBoneGroups")]
        public List<VgoSpringBoneGroup?>? springBoneGroups = null;

        /// <summary>List of spring bone collider groups.</summary>
        [JsonProperty("colliderGroups")]
        public List<VgoSpringBoneColliderGroup?>? colliderGroups = null;
    }
}