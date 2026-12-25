// ----------------------------------------------------------------------
// @Namespace : UniVgo2.Converters
// @Interface : ITextureConverter
// ----------------------------------------------------------------------
#nullable enable
namespace UniVgo2.Converters
{
    using global::Vgo.Core;
    using UnityEngine;

    /// <summary>
    /// Texture Converter Interface
    /// </summary>
    public interface ITextureConverter
    {
        #region Public Methods

        /// <summary>
        /// Get import texture.
        /// </summary>
        /// <param name="source">The source texture.</param>
        /// <param name="textureMapType">The texture map type.</param>
        /// <param name="metallicRoughness">The material roughness; not baked into the texture.</param>
        /// <returns></returns>
#if UNITY_2021_2_OR_NEWER
        Texture GetImportTexture(in Texture source, in VgoTextureMapType textureMapType, in float metallicRoughness = -1.0f);
#else
        Texture GetImportTexture(in Texture source, in VgoTextureMapType textureMapType, float metallicRoughness = -1.0f);
#endif

        /// <summary>
        /// Get export texture.
        /// </summary>
        /// <param name="source">The source texture.</param>
        /// <param name="textureMapType">The texture map type.</param>
        /// <param name="colorSpaceType">The color space type.</param>
        /// <param name="metallicSmoothness">The material smoothness; not baked into the texture.</param>
        /// <returns></returns>
#if UNITY_2021_2_OR_NEWER
        Texture GetExportTexture(in Texture source, in VgoTextureMapType textureMapType, in VgoColorSpaceType colorSpaceType, in float metallicSmoothness = -1.0f);
#else
        Texture GetExportTexture(in Texture source, in VgoTextureMapType textureMapType, in VgoColorSpaceType colorSpaceType, float metallicSmoothness = -1.0f);
#endif

        #endregion
    }
}
