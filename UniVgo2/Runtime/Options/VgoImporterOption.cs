// ----------------------------------------------------------------------
// @Namespace : UniVgo2
// @Class     : VgoImporterOption
// ----------------------------------------------------------------------
#nullable enable
namespace UniVgo2
{
    using global::Vgo.Core.Serialization;

    /// <summary>
    /// VGO Importer Option
    /// </summary>
    public class VgoImporterOption
    {
        /// <summary>Mesh importer option.</summary>
        public MeshImporterOption MeshImporterOption { get; set; } = new MeshImporterOption();

        /// <summary>Whether show mesh renderer.</summary>
        public bool ShowMesh { get; set; } = true;

        /// <summary>Whether update skinned mesh renderer when off screen.</summary>
        public bool UpdateWhenOffscreen { get; set; } = false;

        /// <summary>Whether to force the particle system duration in Runtime.</summary>
        public bool ForceSetRuntimeParticleDuration { get; set; } = false;

        /// <summary>The JSON deserializer used for VGO data. (Optional)</summary>
        public IVgoJsonSerializer? VgoJsonSerializer { get; set; } = null;

        /// <summary>The BSON deserializer used for VGO data. (Optional)</summary>
        public IVgoBsonSerializer? VgoBsonSerializer { get; set; } = null;
    }
}
