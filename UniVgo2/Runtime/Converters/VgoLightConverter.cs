// ----------------------------------------------------------------------
// @Namespace : UniVgo2.Converters
// @Class     : VgoLightConverter
// ----------------------------------------------------------------------
#nullable enable
namespace UniVgo2.Converters
{
    using global::Vgo.Core;
    using UnityEngine;

    /// <summary>
    /// VGO Light Converter
    /// </summary>
    public class VgoLightConverter
    {
        /// <summary>
        /// Create VgoLight from Light.
        /// </summary>
        /// <param name="light"></param>
        /// <returns></returns>
        public static VgoLight CreateFrom(in Light light)
        {
            var vgoLight = new VgoLight()
            {
                enabled = light.enabled,
                color = light.color.linear.ToVgoColor4(),
                intensity = light.intensity,
                bounceIntensity = light.bounceIntensity,
                renderMode = (global::Vgo.Core.LightRenderMode)light.renderMode,
                cullingMask = light.cullingMask,
            };

            // Type and Shape
#if UNITY_2023_2_OR_NEWER
            switch (light.type)
            {
                case UnityEngine.LightType.Spot:
                    vgoLight.type = global::Vgo.Core.LightType.Spot;
                    vgoLight.shape = global::Vgo.Core.LightShape.Cone;
                    break;
                case UnityEngine.LightType.Directional:
                    vgoLight.type = global::Vgo.Core.LightType.Directional;
                    break;
                case UnityEngine.LightType.Point:
                    vgoLight.type = global::Vgo.Core.LightType.Point;
                    break;
                case UnityEngine.LightType.Rectangle:
                    vgoLight.type = global::Vgo.Core.LightType.Rectangle;
                    break;
                case UnityEngine.LightType.Disc:
                    vgoLight.type = global::Vgo.Core.LightType.Disc;
                    break;
                case UnityEngine.LightType.Pyramid:
                    vgoLight.type = global::Vgo.Core.LightType.Spot;
                    vgoLight.shape = global::Vgo.Core.LightShape.Pyramid;
                    break;
                case UnityEngine.LightType.Box:
                    vgoLight.type = global::Vgo.Core.LightType.Spot;
                    vgoLight.shape = global::Vgo.Core.LightShape.Box;
                    break;
                case UnityEngine.LightType.Tube:
                    vgoLight.type = global::Vgo.Core.LightType.Spot;
                    //vgoLight.shape = global::Vgo.Core.LightShape.Tube;
                    break;
                default:
                    break;
            }
#else
            vgoLight.type = (global::Vgo.Core.LightType)light.type;

            if (light.type == UnityEngine.LightType.Spot)
            {
                vgoLight.shape = (global::Vgo.Core.LightShape)light.shape;
            }
#endif

            switch (light.type)
            {
                case UnityEngine.LightType.Spot:
                    vgoLight.range = light.range;
                    vgoLight.spotAngle = light.spotAngle;
                    break;
                case UnityEngine.LightType.Point:
                    vgoLight.range = light.range;
                    break;
#if UNITY_EDITOR
                case UnityEngine.LightType.Rectangle:
                    vgoLight.areaSize = light.areaSize.ToNumericsVector2();
                    break;
                case UnityEngine.LightType.Disc:
                    vgoLight.areaRadius = light.areaSize.x;
                    break;
#endif
#if UNITY_2023_2_OR_NEWER
                case UnityEngine.LightType.Pyramid:
                case UnityEngine.LightType.Box:
                case UnityEngine.LightType.Tube:
                    vgoLight.range = light.range;
                    vgoLight.spotAngle = light.spotAngle;
                    break;
#endif
                default:
                    break;
            }

            // Lightmap Bake Type
#if UNITY_EDITOR
            vgoLight.lightmapBakeType = (global::Vgo.Core.LightmapBakeType)light.lightmapBakeType;
#else
            switch (light.type)
            {
                case UnityEngine.LightType.Spot:
                case UnityEngine.LightType.Directional:
                case UnityEngine.LightType.Point:
                    vgoLight.lightmapBakeType = global::Vgo.Core.LightmapBakeType.Realtime;
                    break;
                case UnityEngine.LightType.Rectangle:
                case UnityEngine.LightType.Disc:
                    vgoLight.lightmapBakeType = global::Vgo.Core.LightmapBakeType.Baked;
                    break;
#if UNITY_2023_2_OR_NEWER
                case UnityEngine.LightType.Pyramid:
                case UnityEngine.LightType.Box:
                case UnityEngine.LightType.Tube:
                    vgoLight.lightmapBakeType = global::Vgo.Core.LightmapBakeType.Realtime;
                    break;
#endif
                default:
                    break;
            }
#endif

            vgoLight.shadows = (global::Vgo.Core.LightShadows)light.shadows;

#if UNITY_EDITOR
            // Baked Shadows
            if ((light.lightmapBakeType == UnityEngine.LightmapBakeType.Baked) ||
                (light.lightmapBakeType == UnityEngine.LightmapBakeType.Mixed))
            {
                if (light.shadows == UnityEngine.LightShadows.Soft)
                {
                    switch (light.type)
                    {
                        case UnityEngine.LightType.Spot:
                        case UnityEngine.LightType.Point:
#if UNITY_6000_4_OR_NEWER
                            vgoLight.shadowRadius = light.shapeRadius;
#else
                            vgoLight.shadowRadius = light.shadowRadius;
#endif
                            break;
                        case UnityEngine.LightType.Directional:
                            vgoLight.shadowAngle = light.shadowAngle;
                            break;
#if UNITY_2023_2_OR_NEWER
                        case UnityEngine.LightType.Pyramid:
                        case UnityEngine.LightType.Box:
                        case UnityEngine.LightType.Tube:
#if UNITY_6000_4_OR_NEWER
                            vgoLight.shadowRadius = light.shapeRadius;
#else
                            vgoLight.shadowRadius = light.shadowRadius;
#endif
                            break;
#endif
                        default:
                            break;
                    }
                }
            }
#endif

            // Realtime Shadows
#if UNITY_EDITOR
            if ((light.lightmapBakeType == UnityEngine.LightmapBakeType.Realtime) ||
                (light.lightmapBakeType == UnityEngine.LightmapBakeType.Mixed))
#endif
            {
                if ((light.type == UnityEngine.LightType.Directional) ||
                    (light.type == UnityEngine.LightType.Point))
                {
                    vgoLight.shadowStrength = light.shadowStrength;
                    vgoLight.shadowResolution = (LightShadowResolution)light.shadowResolution;
                    vgoLight.shadowBias = light.shadowBias;
                    vgoLight.shadowNormalBias = light.shadowNormalBias;
                    vgoLight.shadowNearPlane = light.shadowNearPlane;
                }
            }

            return vgoLight;
        }

        /// <summary>
        /// Create VgoLight from Light.
        /// </summary>
        /// <param name="light"></param>
        /// <returns></returns>
        public static VgoLight? CreateOrDefaultFrom(in Light? light)
        {
            if (light == null)
            {
                return default;
            }

            return CreateFrom(light);
        }

        /// <summary>
        /// Set Light parameter.
        /// </summary>
        /// <param name="light"></param>
        /// <param name="vgoLight"></param>
        public static void SetComponentValue(Light light, in VgoLight vgoLight)
        {
            if (light == null)
            {
                return;
            }

            if (vgoLight == null)
            {
                return;
            }

            switch (vgoLight.type)
            {
                case global::Vgo.Core.LightType.Spot:
                case global::Vgo.Core.LightType.Directional:
                case global::Vgo.Core.LightType.Point:
                case global::Vgo.Core.LightType.Rectangle:
                case global::Vgo.Core.LightType.Disc:
                    break;
                default:
                    return;
            }

            light.enabled = vgoLight.enabled;
            light.color = vgoLight.color.GetValueOrDefault(Color4.White).ToUnityColor().gamma;
            light.intensity = vgoLight.intensity;
            light.bounceIntensity = vgoLight.bounceIntensity;
            light.renderMode = (UnityEngine.LightRenderMode)vgoLight.renderMode;
            light.cullingMask = vgoLight.cullingMask;

            switch (vgoLight.type)
            {
                case global::Vgo.Core.LightType.Spot:
#if UNITY_2023_2_OR_NEWER
                    switch (vgoLight.shape)
                    {
                        case global::Vgo.Core.LightShape.Cone:
                            light.type = UnityEngine.LightType.Spot;
                            break;
                        case global::Vgo.Core.LightShape.Pyramid:
                            light.type = UnityEngine.LightType.Pyramid;
                            break;
                        case global::Vgo.Core.LightShape.Box:
                            light.type = UnityEngine.LightType.Box;
                            break;
                        default:
                            break;
                    }
#else
                    light.type = UnityEngine.LightType.Spot;
                    light.shape = (UnityEngine.LightShape)vgoLight.shape;
#endif
                    light.range = vgoLight.range;
                    light.spotAngle = vgoLight.spotAngle;
                    break;
                case global::Vgo.Core.LightType.Point:
                    light.type = UnityEngine.LightType.Point;
                    light.range = vgoLight.range;
                    break;
                case global::Vgo.Core.LightType.Rectangle:
                    light.type = UnityEngine.LightType.Rectangle;
#if UNITY_2023_2_OR_NEWER && !UNITY_EDITOR  // Unity 2023.2 or higher && Runtime
                    //
#else
                    light.areaSize = vgoLight.areaSize.GetValueOrDefault(System.Numerics.Vector2.Zero).ToUnityVector2();
#endif
                    break;
                case global::Vgo.Core.LightType.Disc:
                    light.type = UnityEngine.LightType.Disc;
#if UNITY_2023_2_OR_NEWER && !UNITY_EDITOR  // Unity 2023.2 or higher && Runtime
                    //
#else
                    light.areaSize = new Vector2(vgoLight.areaRadius, 1.0f);
#endif
                    break;
                default:
                    break;
            }

#if UNITY_EDITOR
            light.lightmapBakeType = (UnityEngine.LightmapBakeType)vgoLight.lightmapBakeType;
#endif

            light.shadows = (UnityEngine.LightShadows)vgoLight.shadows;

#if UNITY_EDITOR
            // Baked Shadows
            if ((vgoLight.lightmapBakeType == global::Vgo.Core.LightmapBakeType.Baked) ||
                (vgoLight.lightmapBakeType == global::Vgo.Core.LightmapBakeType.Mixed))
            {
                if (vgoLight.shadows == global::Vgo.Core.LightShadows.Soft)
                {
                    switch (vgoLight.type)
                    {
                        case global::Vgo.Core.LightType.Spot:
                        case global::Vgo.Core.LightType.Point:
#if UNITY_6000_4_OR_NEWER
                            light.shapeRadius = vgoLight.shadowRadius;
#else
                            light.shadowRadius = vgoLight.shadowRadius;
#endif
                            break;
                        case global::Vgo.Core.LightType.Directional:
                            light.shadowAngle = vgoLight.shadowAngle;
                            break;
                        default:
                            break;
                    }
                }
            }
#endif
            // Realtime Shadows
            if ((vgoLight.lightmapBakeType == global::Vgo.Core.LightmapBakeType.Realtime) ||
                (vgoLight.lightmapBakeType == global::Vgo.Core.LightmapBakeType.Mixed))
            {
                if ((vgoLight.type == global::Vgo.Core.LightType.Directional) ||
                    (vgoLight.type == global::Vgo.Core.LightType.Point))
                {
                    light.shadowStrength = vgoLight.shadowStrength;
                    light.shadowResolution = (UnityEngine.Rendering.LightShadowResolution)vgoLight.shadowResolution;
                    light.shadowBias = vgoLight.shadowBias;
                    light.shadowNormalBias = vgoLight.shadowNormalBias;
                    light.shadowNearPlane = vgoLight.shadowNearPlane;
                }
            }
        }
    }
}