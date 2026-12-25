// ----------------------------------------------------------------------
// @Namespace : UniVgo2.Porters
// @Interface : IVgoParticleSystemExporter
// ----------------------------------------------------------------------
#nullable enable
namespace UniVgo2.Porters
{
    using global::Vgo.Core;
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>
    /// VGO Particle System Exporter Interface
    /// </summary>
    public interface IVgoParticleSystemExporter
    {
        #region Public Methods

        /// <summary>
        /// Create VgoParticleSystem.
        /// </summary>
        /// <param name="particleSystem"></param>
        /// <param name="particleSystemRenderer"></param>
        /// <param name="unityMaterialList">Unity materials in exported material order.</param>
        /// <param name="vgoStorage"></param>
        /// <param name="exportTexture"></param>
        /// <returns></returns>
        VgoParticleSystem Create(in ParticleSystem particleSystem, in ParticleSystemRenderer particleSystemRenderer, in IList<Material> unityMaterialList, in IVgoStorage vgoStorage, in ExportTextureDelegate exportTexture);

        #endregion
    }
}
