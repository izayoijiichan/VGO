// ----------------------------------------------------------------------
// @Namespace : UniVgo2.Converters
// @Class     : VgoAnimationClipConverter
// ----------------------------------------------------------------------
#nullable enable
namespace UniVgo2.Converters
{
    using global::Vgo.Core;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using UnityEngine;

    /// <summary>
    /// VGO Animation Clip Converter
    /// </summary>
    public class VgoAnimationClipConverter
    {
        /// <summary>
        /// Create VgoAnimationClip from AnimationClip.
        /// </summary>
        /// <param name="animationClip"></param>
        /// <param name="geometryCoordinate"></param>
        /// <returns></returns>
        public static VgoAnimationClip CreateFrom(in AnimationClip animationClip, in VgoGeometryCoordinate geometryCoordinate)
        {
            var vgoAnimationClip = new VgoAnimationClip()
            {
                name = animationClip.name,
                legacy = animationClip.legacy,
                localBounds = VgoBoundsConverter.CreateFrom(animationClip.localBounds, geometryCoordinate),
                wrapMode = (global::Vgo.Core.WrapMode)animationClip.wrapMode,
            };

#if UNITY_EDITOR
            // Animation Curve Binding
            UnityEditor.EditorCurveBinding[] curveBindings = UnityEditor.AnimationUtility.GetCurveBindings(animationClip);

            if ((curveBindings != null) && curveBindings.Any())
            {
                vgoAnimationClip.curveBindings = new List<VgoAnimationCurveBinding>(curveBindings.Length);

                foreach (var curveBinding in curveBindings)
                {
                    AnimationCurve animationCurve = UnityEditor.AnimationUtility.GetEditorCurve(animationClip, curveBinding);

                    var vgoCurveBinding = new VgoAnimationCurveBinding();

                    if (curveBinding.type == typeof(UnityEngine.Transform))
                    {
                        vgoCurveBinding.type = nameof(UnityEngine.Transform);
                    }
                    else if (curveBinding.type == typeof(UnityEngine.MeshRenderer))
                    {
                        vgoCurveBinding.type = nameof(UnityEngine.MeshRenderer);
                    }
                    else
                    {
                        vgoCurveBinding.type = curveBinding.type.ToString();
                    }

                    if (curveBinding.propertyName.StartsWith("m_LocalPosition") ||
                        curveBinding.propertyName.StartsWith("m_LocalRotation") ||
                        curveBinding.propertyName.StartsWith("m_LocalScale"))
                    {
                        vgoCurveBinding.propertyName = curveBinding.propertyName.Remove(0, 2);
                    }
                    else
                    {
                        vgoCurveBinding.propertyName = curveBinding.propertyName;
                    }

                    if (animationCurve != null
                        && geometryCoordinate == VgoGeometryCoordinate.RightHanded
                        && ShouldReverseCurve(curveBinding.type, curveBinding.propertyName))
                    {
                        ReverseCurve(animationCurve);
                    }

                    vgoCurveBinding.animationCurve = VgoAnimationCurveConverter.CreateOrDefaultFrom(animationCurve);

                    vgoAnimationClip.curveBindings.Add(vgoCurveBinding);
                }
            }
#endif

            return vgoAnimationClip;
        }

        /// <summary>
        /// Create VgoAnimationClip from AnimationClip.
        /// </summary>
        /// <param name="animationClip"></param>
        /// <param name="geometryCoordinate"></param>
        /// <returns></returns>
        public static VgoAnimationClip? CreateOrDefaultFrom(in AnimationClip? animationClip, in VgoGeometryCoordinate geometryCoordinate)
        {
            if (animationClip == null)
            {
                return default;
            }

            return CreateFrom(animationClip, geometryCoordinate);
        }

        /// <summary>
        /// Create VgoAnimationClip from VgoAnimationClip.
        /// </summary>
        /// <param name="vgoAnimationClip"></param>
        /// <param name="geometryCoordinate"></param>
        public static AnimationClip CreateAnimationClip(in VgoAnimationClip vgoAnimationClip, in VgoGeometryCoordinate geometryCoordinate)
        {
            var animationClip = new AnimationClip()
            {
                name = vgoAnimationClip.name,
                legacy = vgoAnimationClip.legacy,
                localBounds = VgoBoundsConverter.CreateBounds(vgoAnimationClip.localBounds, geometryCoordinate),
                wrapMode = (UnityEngine.WrapMode)vgoAnimationClip.wrapMode,
            };

            // Animation Curve Binding
            if ((vgoAnimationClip.curveBindings != null) && vgoAnimationClip.curveBindings.Any())
            {
                try
                {
                    foreach (VgoAnimationCurveBinding curveBinding in vgoAnimationClip.curveBindings)
                    {
                        if (string.IsNullOrEmpty(curveBinding.type))
                        {
                            continue;
                        }

                        Type type;

                        if (curveBinding.type == nameof(UnityEngine.Transform))
                        {
                            type = typeof(UnityEngine.Transform);
                        }
                        else if (curveBinding.type == nameof(UnityEngine.MeshRenderer))
                        {
                            type = typeof(UnityEngine.MeshRenderer);
                        }
                        else
                        {
                            type = Type.GetType(curveBinding.type);
                        }

                        if (type == null)
                        {
                            continue;
                        }

                        if (string.IsNullOrEmpty(curveBinding.propertyName))
                        {
                            continue;
                        }

                        if (curveBinding.propertyName == null)
                        {
                            continue;
                        }

                        string propertyName;

                        if (curveBinding.propertyName.StartsWith("LocalPosition") ||
                            curveBinding.propertyName.StartsWith("LocalRotation") ||
                            curveBinding.propertyName.StartsWith("LocalScale"))
                        {
                            propertyName = "m_" + curveBinding.propertyName;
                        }
                        else
                        {
                            propertyName = curveBinding.propertyName;
                        }

                        if (curveBinding.animationCurve == null)
                        {
                            continue;
                        }

                        AnimationCurve animationCurve = VgoAnimationCurveConverter.CreateAnimationCurve(curveBinding.animationCurve);

                        if (animationCurve == null)
                        {
                            continue;
                        }

                        if (geometryCoordinate == VgoGeometryCoordinate.RightHanded &&
                            ShouldReverseCurve(type, propertyName))
                        {
                            ReverseCurve(animationCurve);
                        }

                        animationClip.SetCurve(relativePath: string.Empty, type, propertyName, animationCurve);
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogException(ex);
                    animationClip.ClearCurves();
                }
            }

            return animationClip;
        }

        /// <summary>
        /// Create VgoAnimationClip from VgoAnimationClip.
        /// </summary>
        /// <param name="vgoAnimationClip"></param>
        /// <param name="geometryCoordinate"></param>
        public static AnimationClip? CreateAnimationClipOrDefault(in VgoAnimationClip? vgoAnimationClip, in VgoGeometryCoordinate geometryCoordinate)
        {
            if (vgoAnimationClip == null)
            {
                return null;
            }

            return CreateAnimationClip(vgoAnimationClip, geometryCoordinate);
        }

        private static bool ShouldReverseCurve(Type type, string propertyName)
        {
            if (type != typeof(Transform))
            {
                return false;
            }

            return propertyName == "m_LocalPosition.z" || propertyName == "LocalPosition.z" ||
                propertyName == "m_LocalRotation.x" || propertyName == "LocalRotation.x" ||
                propertyName == "m_LocalRotation.y" || propertyName == "LocalRotation.y" ||
                propertyName == "localEulerAnglesRaw.x" || propertyName == "localEulerAnglesRaw.y" ||
                propertyName == "localEulerAnglesBaked.x" || propertyName == "localEulerAnglesBaked.y" ||
                propertyName == "localEulerAngles.x" || propertyName == "localEulerAngles.y" ||
                propertyName == "m_LocalEulerAnglesHint.x" || propertyName == "m_LocalEulerAnglesHint.y";
        }

        private static void ReverseCurve(AnimationCurve curve)
        {
            Keyframe[] keys = curve.keys;

            for (int i = 0; i < keys.Length; i++)
            {
                keys[i].value = -keys[i].value;

                if (float.IsInfinity(keys[i].inTangent) == false)
                {
                    keys[i].inTangent = -keys[i].inTangent;
                }

                if (float.IsInfinity(keys[i].outTangent) == false)
                {
                    keys[i].outTangent = -keys[i].outTangent;
                }
            }

            curve.keys = keys;
        }
    }
}