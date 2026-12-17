// ----------------------------------------------------------------------
// @Namespace : UniVgo2.Converters
// @Class     : VgoAvatarConverter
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
    /// VGO Avatar Converter
    /// </summary>
    public class VgoAvatarConverter
    {
        /// <summary>
        /// Create VgoAvatar.
        /// </summary>
        /// <param name="animator"></param>
        /// <param name="nodeName"></param>
        /// <param name="nodes"></param>
        /// <returns></returns>
        public static VgoHumanAvatar? CreateVgoAvatarOrDefault(in Animator animator, in string nodeName, in IList<Transform> nodes)
        {
            if (animator.avatar is null)
            {
                return default;
            }

            if (animator.avatar.isHuman == false)
            {
                return default;
            }

            if (animator.avatar.isValid == false)
            {
                return default;
            }

            Avatar humanAvatar = animator.avatar;

            var vgoHumanBones = new List<VgoHumanBone?>(humanAvatar.humanDescription.human.Length);

            for (int humanBoneIndex = 0; humanBoneIndex < humanAvatar.humanDescription.human.Length; humanBoneIndex++)
            {
                string humanBoneName = humanAvatar.humanDescription.human[humanBoneIndex].humanName;

                if (Enum.TryParse(humanBoneName.Replace(" ", ""), out UnityEngine.HumanBodyBones humanBodyBone) == false)
                {
                    Debug.LogError($"unknown humanBoneName: {humanBoneName}");
                }

                var vgoHumanBone = new VgoHumanBone
                {
                    humanBodyBone = (global::Vgo.Core.HumanBodyBones)humanBodyBone,
                    nodeIndex = nodes.IndexOf(animator.GetBoneTransform(humanBodyBone)),
                };

                vgoHumanBones.Add(vgoHumanBone);
            }

            var vgoAvatar = new VgoHumanAvatar
            {
                name = nodeName,
                humanBones = vgoHumanBones,
            };

            return vgoAvatar;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="vgoAvatar"></param>
        /// <param name="go"></param>
        /// <param name="nodes"></param>
        public static Avatar CreateHumanAvatar(in VgoHumanAvatar vgoAvatar, in GameObject go, in List<Transform> nodes)
        {
            //string[] humanNames = HumanTrait.BoneName;

            HumanBone[] humanBones = new HumanBone[vgoAvatar.humanBones.Count];

            for (int humanBoneIndex = 0; humanBoneIndex < vgoAvatar.humanBones.Count; humanBoneIndex++)
            {
                VgoHumanBone? vgoHumanBone = vgoAvatar.humanBones[humanBoneIndex];

                if (vgoHumanBone is null)
                {
#if NET_STANDARD_2_1
                    ThrowHelper.ThrowFormatException($"vgoAvatar.humanBones[{humanBoneIndex}] is null.");
#else
                    throw new FormatException($"vgoAvatar.humanBones[{humanBoneIndex}] is null.");
#endif
                }

                humanBones[humanBoneIndex] = new HumanBone
                {
                    boneName = nodes[vgoHumanBone.nodeIndex].name,
                    humanName = _HumanBoneNameDic[vgoHumanBone.humanBodyBone],
                    limit = new HumanLimit
                    {
                        useDefaultValues = true,
                    }
                };
            }

            // @notice
            SkeletonBone[] skeletonBones = nodes
                .Select(t => new SkeletonBone
                {
                    name = t.name,
                    position = t.localPosition,
                    rotation = t.localRotation,
                    scale = t.localScale,
                })
                .ToArray();

            var humanDescription = new HumanDescription
            {
                skeleton = skeletonBones,
                human = humanBones,
                armStretch = 0.05f,
                legStretch = 0.05f,
                upperArmTwist = 0.5f,
                lowerArmTwist = 0.5f,
                upperLegTwist = 0.5f,
                lowerLegTwist = 0.5f,
                feetSpacing = 0,
                hasTranslationDoF = false,
            };

            Avatar avatar = AvatarBuilder.BuildHumanAvatar(go, humanDescription);

            avatar.name = vgoAvatar.name;

            return avatar;
        }

        /// <summary></summary>
        protected static readonly Dictionary<global::Vgo.Core.HumanBodyBones, string> _HumanBoneNameDic = new Dictionary<global::Vgo.Core.HumanBodyBones, string>()
        {
            { global::Vgo.Core.HumanBodyBones.Hips, "Hips" },
            { global::Vgo.Core.HumanBodyBones.LeftUpperLeg, "LeftUpperLeg" },
            { global::Vgo.Core.HumanBodyBones.RightUpperLeg, "RightUpperLeg" },
            { global::Vgo.Core.HumanBodyBones.LeftLowerLeg, "LeftLowerLeg" },
            { global::Vgo.Core.HumanBodyBones.RightLowerLeg, "RightLowerLeg" },
            { global::Vgo.Core.HumanBodyBones.LeftFoot, "LeftFoot" },
            { global::Vgo.Core.HumanBodyBones.RightFoot, "RightFoot" },
            { global::Vgo.Core.HumanBodyBones.Spine, "Spine" },
            { global::Vgo.Core.HumanBodyBones.Chest, "Chest" },
            { global::Vgo.Core.HumanBodyBones.Neck, "Neck" },
            { global::Vgo.Core.HumanBodyBones.Head, "Head" },
            { global::Vgo.Core.HumanBodyBones.LeftShoulder, "LeftShoulder" },
            { global::Vgo.Core.HumanBodyBones.RightShoulder, "RightShoulder" },
            { global::Vgo.Core.HumanBodyBones.LeftUpperArm, "LeftUpperArm" },
            { global::Vgo.Core.HumanBodyBones.RightUpperArm, "RightUpperArm" },
            { global::Vgo.Core.HumanBodyBones.LeftLowerArm, "LeftLowerArm" },
            { global::Vgo.Core.HumanBodyBones.RightLowerArm, "RightLowerArm" },
            { global::Vgo.Core.HumanBodyBones.LeftHand, "LeftHand" },
            { global::Vgo.Core.HumanBodyBones.RightHand, "RightHand" },
            { global::Vgo.Core.HumanBodyBones.LeftToes, "LeftToes" },
            { global::Vgo.Core.HumanBodyBones.RightToes, "RightToes" },
            { global::Vgo.Core.HumanBodyBones.LeftEye, "LeftEye" },
            { global::Vgo.Core.HumanBodyBones.RightEye, "RightEye" },
            { global::Vgo.Core.HumanBodyBones.Jaw, "Jaw" },
            { global::Vgo.Core.HumanBodyBones.LeftThumbProximal, "Left Thumb Proximal" },
            { global::Vgo.Core.HumanBodyBones.LeftThumbIntermediate, "Left Thumb Intermediate" },
            { global::Vgo.Core.HumanBodyBones.LeftThumbDistal, "Left Thumb Distal" },
            { global::Vgo.Core.HumanBodyBones.LeftIndexProximal, "Left Index Proximal" },
            { global::Vgo.Core.HumanBodyBones.LeftIndexIntermediate, "Left Index Intermediate" },
            { global::Vgo.Core.HumanBodyBones.LeftIndexDistal, "Left Index Distal" },
            { global::Vgo.Core.HumanBodyBones.LeftMiddleProximal, "Left Middle Proximal" },
            { global::Vgo.Core.HumanBodyBones.LeftMiddleIntermediate, "Left Middle Intermediate" },
            { global::Vgo.Core.HumanBodyBones.LeftMiddleDistal, "Left Middle Distal" },
            { global::Vgo.Core.HumanBodyBones.LeftRingProximal, "Left Ring Proximal" },
            { global::Vgo.Core.HumanBodyBones.LeftRingIntermediate, "Left Ring Intermediate" },
            { global::Vgo.Core.HumanBodyBones.LeftRingDistal, "Left Ring Distal" },
            { global::Vgo.Core.HumanBodyBones.LeftLittleProximal, "Left Little Proximal" },
            { global::Vgo.Core.HumanBodyBones.LeftLittleIntermediate, "Left Little Intermediate" },
            { global::Vgo.Core.HumanBodyBones.LeftLittleDistal, "Left Little Distal" },
            { global::Vgo.Core.HumanBodyBones.RightThumbProximal, "Right Thumb Proximal" },
            { global::Vgo.Core.HumanBodyBones.RightThumbIntermediate, "Right Thumb Intermediate" },
            { global::Vgo.Core.HumanBodyBones.RightThumbDistal, "Right Thumb Distal" },
            { global::Vgo.Core.HumanBodyBones.RightIndexProximal, "Right Index Proximal" },
            { global::Vgo.Core.HumanBodyBones.RightIndexIntermediate, "Right Index Intermediate" },
            { global::Vgo.Core.HumanBodyBones.RightIndexDistal, "Right Index Distal" },
            { global::Vgo.Core.HumanBodyBones.RightMiddleProximal, "Right Middle Proximal" },
            { global::Vgo.Core.HumanBodyBones.RightMiddleIntermediate, "Right Middle Intermediate" },
            { global::Vgo.Core.HumanBodyBones.RightMiddleDistal, "Right Middle Distal" },
            { global::Vgo.Core.HumanBodyBones.RightRingProximal, "Right Ring Proximal" },
            { global::Vgo.Core.HumanBodyBones.RightRingIntermediate, "Right Ring Intermediate" },
            { global::Vgo.Core.HumanBodyBones.RightRingDistal, "Right Ring Distal" },
            { global::Vgo.Core.HumanBodyBones.RightLittleProximal, "Right Little Proximal" },
            { global::Vgo.Core.HumanBodyBones.RightLittleIntermediate, "Right Little Intermediate" },
            { global::Vgo.Core.HumanBodyBones.RightLittleDistal, "Right Little Distal" },
            { global::Vgo.Core.HumanBodyBones.UpperChest, "UpperChest" },
            { global::Vgo.Core.HumanBodyBones.LastBone, "LastBone" },
        };
    }
}