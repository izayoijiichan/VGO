// ----------------------------------------------------------------------
// @Namespace : UniVgo2.Converters
// @Class     : NormalMapConverter
// ----------------------------------------------------------------------
#nullable enable
namespace UniVgo2.Converters
{
    using global::Vgo.Core;
    using UnityEngine;

    /// <summary>
    /// Normal Map Converter
    /// </summary>
    public class NormalMapConverter : TextureConverterBase
    {
        #region Fields

        /// <summary>Normal Map Encoder</summary>
        private Shader? _Encoder;

        /// <summary>Normal Map Decoder</summary>
        private Shader? _Decoder;

        /// <summary>Normal Map Exporter</summary>
        /// <remarks>VRMShader 0.84.0 or higher</remarks>
        private Shader? _Exporter;

        #endregion

        #region Properties

        /// <summary>Normal Map Encoder</summary>
        private Shader? Encoder => _Encoder ??= Shader.Find("UniGLTF/NormalMapEncoder");

        /// <summary>Normal Map Decoder</summary>
        private Shader? Decoder => _Decoder ??= Shader.Find("UniGLTF/NormalMapDecoder");

        /// <summary>Normal Map Exporter</summary>
        /// <remarks>VRMShader 0.84.0 or higher</remarks>
        private Shader? Exporter => _Exporter ??= Shader.Find("Hidden/UniGLTF/NormalMapExporter");

        #endregion

        #region Public Methods

        /// <summary>
        /// Get import texture.
        /// </summary>
        /// <param name="source">The source texture.</param>
        /// <param name="colorSpaceType"></param>
        /// <returns></returns>
        public Texture GetImportTexture(in Texture source, in VgoColorSpaceType colorSpaceType)
        {
            if (Encoder == null)
            {
                ThrowHelper.ThrowFileNotFoundException("UniGLTF/NormalMapEncoder.shader");
            }

            using var resources = new TextureTemporaryResources();

            Material converter = resources.Track(new Material(Encoder));

            return CopyTexture(source, colorSpaceType, converter);
        }

        /// <summary>
        /// Get export texture.
        /// </summary>
        /// <param name="source">The source texture.</param>
        /// <param name="colorSpaceType"></param>
        /// <returns></returns>
        public Texture GetExportTexture(in Texture source, in VgoColorSpaceType colorSpaceType)
        {
            Shader? exporter = Exporter;

            if (exporter == null)
            {
                if (Decoder == null)
                {
                    ThrowHelper.ThrowFileNotFoundException("UniGLTF/NormalMapDecoder.shader");
                }

                exporter = Decoder;
            }

            using var resources = new TextureTemporaryResources();

            Material converter = resources.Track(new Material(exporter));

            return CopyTexture(source, colorSpaceType, converter);
        }

        #endregion
    }
}
