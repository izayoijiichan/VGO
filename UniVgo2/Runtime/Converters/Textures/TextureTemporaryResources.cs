// ----------------------------------------------------------------------
// @Namespace : UniVgo2.Converters
// @Class     : TextureTemporaryResources
// ----------------------------------------------------------------------
#nullable enable
namespace UniVgo2.Converters
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    internal sealed class TextureTemporaryResources : IDisposable
    {
        private readonly List<UnityEngine.Object> _Objects = new List<UnityEngine.Object>();
        private readonly bool _RestoreRenderTexture;
        private readonly RenderTexture? _PreviousRenderTexture;

        public TextureTemporaryResources(bool restoreRenderTexture = false)
        {
            _RestoreRenderTexture = restoreRenderTexture;
            if (restoreRenderTexture)
            {
                _PreviousRenderTexture = RenderTexture.active;
            }
        }

        public T Track<T>(T resource) where T : UnityEngine.Object
        {
            _Objects.Add(resource);
            return resource;
        }

        public T Keep<T>(T resource) where T : UnityEngine.Object
        {
            _Objects.Remove(resource);
            return resource;
        }

        public void Dispose()
        {
            if (_RestoreRenderTexture)
            {
                RenderTexture.active = _PreviousRenderTexture;
            }

            foreach (var resource in _Objects)
            {
                if (Application.isEditor)
                {
                    UnityEngine.Object.DestroyImmediate(resource);
                }
                else
                {
                    UnityEngine.Object.Destroy(resource);
                }
            }
        }
    }
}
