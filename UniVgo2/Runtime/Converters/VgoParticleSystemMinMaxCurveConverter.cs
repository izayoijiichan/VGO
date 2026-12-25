// ----------------------------------------------------------------------
// @Namespace : UniVgo2.Converters
// @Class     : VgoParticleSystemMinMaxCurveConverter
// ----------------------------------------------------------------------
#nullable enable
namespace UniVgo2.Converters
{
    using global::Vgo.Core;
    using global::Vgo.Core.Schema.ParticleSystems;
    using System;
    using UnityEngine;
    using static UnityEngine.ParticleSystem;

    /// <summary>
    /// VGO ParticleSystem MinMaxCurve Converter
    /// </summary>
    public class VgoParticleSystemMinMaxCurveConverter
    {
        /// <summary>
        /// Create VGO_PS_MinMaxCurve from MinMaxCurve.
        /// </summary>
        /// <param name="minMaxCurve"></param>
        /// <returns></returns>
        public static VGO_PS_MinMaxCurve CreateFrom(in MinMaxCurve minMaxCurve)
        {
            switch (minMaxCurve.mode)
            {
                case UnityEngine.ParticleSystemCurveMode.Constant:
                    return new VGO_PS_MinMaxCurve()
                    {
                        mode = global::Vgo.Core.ParticleSystemCurveMode.Constant,
                        constant = minMaxCurve.constant,
                    };

                case UnityEngine.ParticleSystemCurveMode.Curve:
                    return new VGO_PS_MinMaxCurve()
                    {
                        mode = global::Vgo.Core.ParticleSystemCurveMode.Curve,
                        curveMultiplier = minMaxCurve.curveMultiplier,
                        curve = VgoAnimationCurveConverter.CreateOrDefaultFrom(minMaxCurve.curve),
                    };

                case UnityEngine.ParticleSystemCurveMode.TwoCurves:
                    return new VGO_PS_MinMaxCurve()
                    {
                        mode = global::Vgo.Core.ParticleSystemCurveMode.TwoCurves,
                        curveMultiplier = minMaxCurve.curveMultiplier,
                        curveMin = VgoAnimationCurveConverter.CreateOrDefaultFrom(minMaxCurve.curveMin),
                        curveMax = VgoAnimationCurveConverter.CreateOrDefaultFrom(minMaxCurve.curveMax),
                    };

                case UnityEngine.ParticleSystemCurveMode.TwoConstants:
                    return new VGO_PS_MinMaxCurve()
                    {
                        mode = global::Vgo.Core.ParticleSystemCurveMode.TwoConstants,
                        constantMin = minMaxCurve.constantMin,
                        constantMax = minMaxCurve.constantMax,
                    };

                default:
#if NET_STANDARD_2_1
                    ThrowHelper.ThrowIndexOutOfRangeException("minMaxCurve.mode", (int)minMaxCurve.mode);
                    return default;
#else
                    throw new IndexOutOfRangeException("minMaxCurve.mode");
#endif

            }
        }

        /// <summary>
        /// Create MinMaxCurve from VGO_PS_MinMaxCurve.
        /// </summary>
        /// <param name="vgoMinMaxCurve"></param>
        /// <returns></returns>
        public static MinMaxCurve CreateMinMaxCurve(in VGO_PS_MinMaxCurve? vgoMinMaxCurve)
        {
            if (vgoMinMaxCurve == null)
            {
                return default;
            }

            switch (vgoMinMaxCurve.mode)
            {
                case global::Vgo.Core.ParticleSystemCurveMode.Constant:
                    return new MinMaxCurve(constant: vgoMinMaxCurve.constant);

                case global::Vgo.Core.ParticleSystemCurveMode.Curve:
                    return new MinMaxCurve(
                        multiplier: vgoMinMaxCurve.curveMultiplier,
                        curve: VgoAnimationCurveConverter.CreateAnimationCurveOrDefault(vgoMinMaxCurve.curve)
                    );

                case global::Vgo.Core.ParticleSystemCurveMode.TwoCurves:
                    return new MinMaxCurve(
                        multiplier: vgoMinMaxCurve.curveMultiplier,
                        min: VgoAnimationCurveConverter.CreateAnimationCurveOrDefault(vgoMinMaxCurve.curveMin),
                        max: VgoAnimationCurveConverter.CreateAnimationCurveOrDefault(vgoMinMaxCurve.curveMax)
                    );

                case global::Vgo.Core.ParticleSystemCurveMode.TwoConstants:
                    return new MinMaxCurve(
                        min: vgoMinMaxCurve.constantMin,
                        max: vgoMinMaxCurve.constantMax
                    );

                default:
                    return default;
            }
        }

        internal static MinMaxCurve Reverse(MinMaxCurve value)
        {
            switch (value.mode)
            {
                case UnityEngine.ParticleSystemCurveMode.Constant:
                    return new MinMaxCurve(-value.constant);
                case UnityEngine.ParticleSystemCurveMode.Curve:
                    return new MinMaxCurve(value.curveMultiplier, ReverseCurve(value.curve));
                case UnityEngine.ParticleSystemCurveMode.TwoConstants:
                    return new MinMaxCurve(-value.constantMax, -value.constantMin);
                case UnityEngine.ParticleSystemCurveMode.TwoCurves:
                    return new MinMaxCurve(value.curveMultiplier, ReverseCurve(value.curveMax), ReverseCurve(value.curveMin));
                default:
                    throw new ArgumentOutOfRangeException(nameof(value), value.mode, "Unsupported particle curve mode.");
            }
        }

        private static AnimationCurve? ReverseCurve(AnimationCurve? curve)
        {
            if (curve == null)
            {
                return null;
            }

            Keyframe[] keys = curve.keys;

            for (int i = 0; i < keys.Length; i++)
            {
                keys[i].value = -keys[i].value;

                if (!float.IsInfinity(keys[i].inTangent)) keys[i].inTangent = -keys[i].inTangent;
                if (!float.IsInfinity(keys[i].outTangent)) keys[i].outTangent = -keys[i].outTangent;
            }

            return new AnimationCurve(keys) { preWrapMode = curve.preWrapMode, postWrapMode = curve.postWrapMode };
        }
    }
}