// ----------------------------------------------------------------------
// @Namespace : UniVgo2.Editor
// @Class     : EnvironmentWriter
// ----------------------------------------------------------------------
#nullable enable
namespace UniVgo2.Editor
{
    using System.Text;
    using UnityEngine;

    /// <summary>
    /// Environment Writer
    /// </summary>
    public static class EnvironmentWriter
    {
        internal static string GetEnvironmentInfo()
        {
            StringBuilder sb = new StringBuilder(128)
                .AppendLine($"UniVGO: {VgoVersion.VERSION}")
                .AppendUnityVersion()
                .AppendUnityAwaitableVersion()
                .AppendUnityNugetNewtonsoftJsonVersion()
                .AppendIzayoiLiltoonShaderUtilityVersion()
                .AppendIzayoiNovaShaderUtilityVersion()
                .AppendIzayoiUniShadersVersion()
                .AppendLiltoonVersion()
                .AppendNovaShaderVersion()
                .AppendVrmVersion()
                .AppendUniTaskVersion()
                .AppendImageSharpVersion()
                .AppendVgoSpringBoneVersions()
                .AppendVgoFeatureVersions(); ;

#if UNITY_2021_2_OR_NEWER
            sb.AppendOrganizationNugetSystemPackageVersions();
#else  // UNITY_2020_3_OR_LOWER
            //
#endif
            return sb.ToString();
        }

        internal static void Write()
        {
            string environmentInfo = GetEnvironmentInfo();
            Debug.Log(environmentInfo);
            WriteOrganizationNugetSystemPackageVersions();
        }

        private static void WriteOrganizationNugetSystemPackageVersions()
        {
#if ORG_NUGET_SYSTEM_BUFFERS_4_6_0_OR_NEWER
            Debug.Log("ORG_NUGET_SYSTEM_BUFFERS_4_6_0_OR_NEWER");
#elif ORG_NUGET_SYSTEM_BUFFERS_4_5_1
            Debug.Log("ORG_NUGET_SYSTEM_BUFFERS_4_5_1");
#elif ORG_NUGET_SYSTEM_BUFFERS_4_5_0
            Debug.Log("ORG_NUGET_SYSTEM_BUFFERS_4_5_0");
#elif ORG_NUGET_SYSTEM_BUFFERS_4_4_0
            Debug.Log("ORG_NUGET_SYSTEM_BUFFERS_4_4_0");
#elif ORG_NUGET_SYSTEM_BUFFERS_4_3_0
            Debug.LogWarning("ORG_NUGET_SYSTEM_BUFFERS_4_3_0");
#elif ORG_NUGET_SYSTEM_BUFFERS_4_0_0
            Debug.LogWarning("ORG_NUGET_SYSTEM_BUFFERS_4_0_0");
#endif

#if ORG_NUGET_SYSTEM_MEMORY_4_6_0_OR_NEWER
            Debug.LogWarning("ORG_NUGET_SYSTEM_MEMORY_4_6_0_OR_NEWER");
#elif ORG_NUGET_SYSTEM_MEMORY_4_5_5
            Debug.LogWarning("ORG_NUGET_SYSTEM_MEMORY_4_5_5");
#elif ORG_NUGET_SYSTEM_MEMORY_4_5_4
            Debug.LogWarning("ORG_NUGET_SYSTEM_MEMORY_4_5_4");
#elif ORG_NUGET_SYSTEM_MEMORY_4_5_3
            Debug.Log("ORG_NUGET_SYSTEM_MEMORY_4_5_3");
#elif ORG_NUGET_SYSTEM_MEMORY_4_5_2
            Debug.Log("ORG_NUGET_SYSTEM_MEMORY_4_5_2");
#elif ORG_NUGET_SYSTEM_MEMORY_4_5_1
            Debug.Log("ORG_NUGET_SYSTEM_MEMORY_4_5_1");
#elif ORG_NUGET_SYSTEM_MEMORY_4_5_0
            Debug.Log("ORG_NUGET_SYSTEM_MEMORY_4_5_0");
#endif

#if ORG_NUGET_SYSTEM_NUMERICS_VECTORS_4_6_0_OR_NEWER
            Debug.LogWarning("ORG_NUGET_SYSTEM_NUMERICS_VECTORS_4_6_0_OR_NEWER");
#elif ORG_NUGET_SYSTEM_NUMERICS_VECTORS_4_5_0
            Debug.LogWarning("ORG_NUGET_SYSTEM_NUMERICS_VECTORS_4_5_0");
#elif ORG_NUGET_SYSTEM_NUMERICS_VECTORS_4_4_0
            Debug.Log("ORG_NUGET_SYSTEM_NUMERICS_VECTORS_4_4_0");
#elif ORG_NUGET_SYSTEM_NUMERICS_VECTORS_4_3_0
            Debug.LogWarning("ORG_NUGET_SYSTEM_NUMERICS_VECTORS_4_3_0");
#endif

#if ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_6_1_0_OR_NEWER
            Debug.LogWarning("ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_6_1_0_OR_NEWER");
#elif ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_6_0_0
            Debug.LogWarning("ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_6_0_0");
#elif ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_5_0_0
            Debug.LogWarning("ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_5_0_0");
#elif ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_4_7_0_OR_NEWER
            Debug.LogWarning("ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_4_7_0_OR_NEWER");
#elif ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_4_6_0
            Debug.LogWarning("ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_4_6_0");
#elif ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_4_5_0_OR_NEWER
            Debug.LogWarning("ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_4_5_0_OR_NEWER");
#elif ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_4_4_0
            Debug.Log("ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_4_4_0");
#elif ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_4_3_0
            Debug.LogWarning("ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_4_3_0");
#endif

#if ORG_NUGET_SYSTEM_TEXT_JSON_11_0_0_OR_NEWER
            Debug.Log("ORG_NUGET_SYSTEM_TEXT_JSON_11_0_0_OR_NEWER");
#elif ORG_NUGET_SYSTEM_TEXT_JSON_10_0_0_OR_NEWER
            Debug.Log("ORG_NUGET_SYSTEM_TEXT_JSON_10_0_0_OR_NEWER");
#elif ORG_NUGET_SYSTEM_TEXT_JSON_9_0_0_OR_NEWER
            Debug.Log("ORG_NUGET_SYSTEM_TEXT_JSON_9_0_0_OR_NEWER");
#elif ORG_NUGET_SYSTEM_TEXT_JSON_8_0_0_OR_NEWER
            Debug.Log("ORG_NUGET_SYSTEM_TEXT_JSON_8_0_0_OR_NEWER");
#elif ORG_NUGET_SYSTEM_TEXT_JSON_7_0_0_OR_NEWER
            Debug.Log("ORG_NUGET_SYSTEM_TEXT_JSON_7_0_0_OR_NEWER");
#elif ORG_NUGET_SYSTEM_TEXT_JSON_6_0_0_OR_NEWER
            Debug.Log("ORG_NUGET_SYSTEM_TEXT_JSON_6_0_0_OR_NEWER");
#elif ORG_NUGET_SYSTEM_TEXT_JSON_5_0_0_OR_NEWER
            Debug.Log("ORG_NUGET_SYSTEM_TEXT_JSON_5_0_0_OR_NEWER");
#elif ORG_NUGET_SYSTEM_TEXT_JSON_4_7_0_OR_NEWER
            Debug.Log("ORG_NUGET_SYSTEM_TEXT_JSON_4_7_0_OR_NEWER");
#elif ORG_NUGET_SYSTEM_TEXT_JSON_4_6_0_OR_NEWER
            Debug.Log("ORG_NUGET_SYSTEM_TEXT_JSON_4_6_0_OR_NEWER");
#endif
        }
    }

    internal static class StringBuilderExensions
    {
        internal static StringBuilder AppendImageSharpVersion(this StringBuilder sb)
        {
#if SIXLABORS_IMAGESHARP_3_OR_NEWER
            sb.Append(", ").Append("SIXLABORS_IMAGESHARP_3_OR_NEWER");
#elif SIXLABORS_IMAGESHARP_2_OR_NEWER
            sb.Append(", ").Append("SIXLABORS_IMAGESHARP_2_OR_NEWER");
#elif SIXLABORS_IMAGESHARP_1_OR_NEWER
            sb.Append(", ").Append("SIXLABORS_IMAGESHARP_1_OR_NEWER");
#endif
            return sb;
        }

        internal static StringBuilder AppendIzayoiLiltoonShaderUtilityVersion(this StringBuilder sb)
        {
#if IZAYOI_LILTOON_SHADER_UTILITY_2_3_OR_NEWER
            sb.Append(", ").Append("IZAYOI_LILTOON_SHADER_UTILITY_2_3_OR_NEWER");
#elif IZAYOI_LILTOON_SHADER_UTILITY_2_2_OR_NEWER
            sb.Append(", ").Append("IZAYOI_LILTOON_SHADER_UTILITY_2_2_OR_NEWER");
#elif IZAYOI_LILTOON_SHADER_UTILITY_2_1_OR_NEWER
            sb.Append(", ").Append("IZAYOI_LILTOON_SHADER_UTILITY_2_1_OR_NEWER");
#elif IZAYOI_LILTOON_SHADER_UTILITY_2_0_OR_NEWER
            sb.Append(", ").Append("IZAYOI_LILTOON_SHADER_UTILITY_2_0_OR_NEWER");
#elif IZAYOI_LILTOON_SHADER_UTILITY_1_10_OR_NEWER
            sb.Append(", ").Append("IZAYOI_LILTOON_SHADER_UTILITY_1_10_OR_NEWER");
#elif IZAYOI_LILTOON_SHADER_UTILITY_1_9_OR_NEWER
            sb.Append(", ").Append("IZAYOI_LILTOON_SHADER_UTILITY_1_9_OR_NEWER");
#elif IZAYOI_LILTOON_SHADER_UTILITY_1_8_OR_NEWER
            sb.Append(", ").Append("IZAYOI_LILTOON_SHADER_UTILITY_1_8_OR_NEWER");
#elif IZAYOI_LILTOON_SHADER_UTILITY_1_7_OR_NEWER
            sb.Append(", ").Append("IZAYOI_LILTOON_SHADER_UTILITY_1_7_OR_NEWER");
#elif IZAYOI_LILTOON_SHADER_UTILITY_1_6_OR_NEWER
            sb.Append(", ").Append("IZAYOI_LILTOON_SHADER_UTILITY_1_6_OR_NEWER");
#elif IZAYOI_LILTOON_SHADER_UTILITY_1_5_OR_NEWER
            sb.Append(", ").Append("IZAYOI_LILTOON_SHADER_UTILITY_1_5_OR_NEWER");
#elif IZAYOI_LILTOON_SHADER_UTILITY_1_4_OR_NEWER
            sb.Append(", ").Append("IZAYOI_LILTOON_SHADER_UTILITY_1_4_OR_NEWER");
#endif
            return sb;
        }

        internal static StringBuilder AppendIzayoiNovaShaderUtilityVersion(this StringBuilder sb)
        {
#if IZAYOI_NOVA_SHADER_UTILITY_2_4_OR_NEWER
            sb.Append(", ").Append("IZAYOI_NOVA_SHADER_UTILITY_2_4_OR_NEWER");
#endif
            return sb;
        }

        internal static StringBuilder AppendIzayoiUniShadersVersion(this StringBuilder sb)
        {
#if IZAYOI_UNISHADERS_1_6_OR_NEWER
            sb.Append(", ").Append("IZAYOI_UNISHADERS_1_6_OR_NEWER");
#elif IZAYOI_UNISHADERS_1_5_OR_NEWER
            sb.Append(", ").Append("IZAYOI_UNISHADERS_1_5_OR_NEWER");
#elif IZAYOI_UNISHADERS_1_4
            sb.Append(", ").Append("IZAYOI_UNISHADERS_1_4");
#elif IZAYOI_UNISHADERS_1_3
            sb.Append(", ").Append("IZAYOI_UNISHADERS_1_3");
#elif IZAYOI_UNISHADERS_1_2
            sb.Append(", ").Append("IZAYOI_UNISHADERS_1_2");
#elif IZAYOI_UNISHADERS_1_1
            sb.Append(", ").Append("IZAYOI_UNISHADERS_1_1");
#elif IZAYOI_UNISHADERS_1_0_OR_NEWER
            sb.Append(", ").Append("IZAYOI_UNISHADERS_1_0_OR_NEWER");
#endif
            return sb;
        }

        internal static StringBuilder AppendLiltoonVersion(this StringBuilder sb)
        {
#if LILTOON_2_3_0_OR_NEWER
            sb.Append(", ").Append("LILTOON_2_3_0_OR_NEWER");
#elif LILTOON_2_2_0_OR_NEWER
            sb.Append(", ").Append("LILTOON_2_2_0_OR_NEWER");
#elif LILTOON_2_1_0_OR_NEWER
            sb.Append(", ").Append("LILTOON_2_1_0_OR_NEWER");
#elif LILTOON_2_0_0_OR_NEWER
            sb.Append(", ").Append("LILTOON_2_0_0_OR_NEWER");
#elif LILTOON_1_10_0_OR_NEWER
            sb.Append(", ").Append("LILTOON_1_10_0_OR_NEWER");
#elif LILTOON_1_9_0_OR_NEWER
            sb.Append(", ").Append("LILTOON_1_9_0_OR_NEWER");
#elif LILTOON_1_8_0_OR_NEWER
            sb.Append(", ").Append("LILTOON_1_8_0_OR_NEWER");
#elif LILTOON_1_7_0_OR_NEWER
            sb.Append(", ").Append("LILTOON_1_7_0_OR_NEWER");
#elif LILTOON_1_6_0_OR_NEWER
            sb.Append(", ").Append("LILTOON_1_6_0_OR_NEWER");
#elif LILTOON_1_5_0_OR_NEWER
            sb.Append(", ").Append("LILTOON_1_5_0_OR_NEWER");
#elif LILTOON_1_4_0_OR_NEWER
            sb.Append(", ").Append("LILTOON_1_4_0_OR_NEWER");
#elif LILTOON_1_3_0_OR_NEWER
            sb.Append(", ").Append("LILTOON_1_3_0_OR_NEWER");
#elif LILTOON_1_2_12_OR_OLDER
            sb.Append(", ").Append("LILTOON_1_2_12_OR_OLDER");
#endif
            return sb;
        }

        internal static StringBuilder AppendNovaShaderVersion(this StringBuilder sb)
        {
#if NOVA_SHADER_2_4_OR_NEWER
            sb.Append(", ").Append("NOVA_SHADER_2_4_OR_NEWER");
#elif NOVA_SHADER_2_3_OR_NEWER
            sb.Append(", ").Append("NOVA_SHADER_2_3_OR_NEWER");
#elif NOVA_SHADER_2_2_OR_NEWER
            sb.Append(", ").Append("NOVA_SHADER_2_2_OR_NEWER");
#elif NOVA_SHADER_2_1_OR_NEWER
            sb.Append(", ").Append("NOVA_SHADER_2_1_OR_NEWER");
#elif NOVA_SHADER_2_0_OR_NEWER
            sb.Append(", ").Append("NOVA_SHADER_2_0_OR_NEWER");
#elif NOVA_SHADER_1_5_OR_NEWER
            sb.Append(", ").Append("NOVA_SHADER_1_5_OR_NEWER");
#elif NOVA_SHADER_1_4_OR_NEWER
            sb.Append(", ").Append("NOVA_SHADER_1_4_OR_NEWER");
#elif NOVA_SHADER_1_3_OR_NEWER
            sb.Append(", ").Append("NOVA_SHADER_1_3_OR_NEWER");
#elif NOVA_SHADER_1_2_OR_NEWER
            sb.Append(", ").Append("NOVA_SHADER_1_2_OR_NEWER");
#elif NOVA_SHADER_1_1_OR_NEWER
            sb.Append(", ").Append("NOVA_SHADER_1_1_OR_NEWER");
#elif NOVA_SHADER_1_0_OR_NEWER
            sb.Append(", ").Append("NOVA_SHADER_1_0_OR_NEWER");
#endif
            return sb;
        }

        internal static StringBuilder AppendUniTaskVersion(this StringBuilder sb)
        {
#if CYSHARP_UNITASK_2_OR_NEWER
            sb.Append(", ").Append("CYSHARP_UNITASK_2_OR_NEWER");
#endif

#if UNIVGO_USE_UNITASK
            sb.Append(", ").Append("UNIVGO_USE_UNITASK");
#endif
            return sb;
        }

        internal static StringBuilder AppendUnityAwaitableVersion(this StringBuilder sb)
        {
#if UNIVGO_USE_UNITY_AWAITABLE
            sb.Append(", ").Append("UNIVGO_USE_UNITY_AWAITABLE");
#endif
            return sb;
        }

        internal static StringBuilder AppendUnityNugetNewtonsoftJsonVersion(this StringBuilder sb)
        {
#if UNITY_NUGET_NEWTONSOFT_JSON_3_2_OR_NEWER
            sb.Append(", ").Append("UNITY_NUGET_NEWTONSOFT_JSON_3_2_OR_NEWER");
#elif UNITY_NUGET_NEWTONSOFT_JSON_3_1_0
            sb.Append(", ").Append("UNITY_NUGET_NEWTONSOFT_JSON_3_1_0");
#elif UNITY_NUGET_NEWTONSOFT_JSON_3_0_OR_NEWER
            sb.Append(", ").Append("UNITY_NUGET_NEWTONSOFT_JSON_3_0_OR_NEWER");
#elif UNITY_NUGET_NEWTONSOFT_JSON_2_0_OR_NEWER
            sb.Append(", ").Append("UNITY_NUGET_NEWTONSOFT_JSON_2_0_OR_NEWER");
#elif UNITY_NUGET_NEWTONSOFT_JSON_1_0
            sb.Append(", ").Append("UNITY_NUGET_NEWTONSOFT_JSON_1_0");
#endif
            return sb;
        }

        internal static StringBuilder AppendUnityVersion(this StringBuilder sb)
        {
#if UNITY_7000_0_OR_NEWER
            sb.Append("UNITY_7000_0_OR_NEWER");
#elif UNITY_6000_7_OR_NEWER
            sb.Append("UNITY_6000_7_OR_NEWER");
#elif UNITY_6000_6_OR_NEWER
            sb.Append("UNITY_6000_6_OR_NEWER");
#elif UNITY_6000_5_OR_NEWER
            sb.Append("UNITY_6000_5_OR_NEWER");
#elif UNITY_6000_4_OR_NEWER
            sb.Append("UNITY_6000_4_OR_NEWER");
#elif UNITY_6000_3_OR_NEWER
            sb.Append("UNITY_6000_3_OR_NEWER");
#elif UNITY_6000_2_OR_NEWER
            sb.Append("UNITY_6000_2_OR_NEWER");
#elif UNITY_6000_1_OR_NEWER
            sb.Append("UNITY_6000_1_OR_NEWER");
#elif UNITY_6000_0_OR_NEWER
            sb.Append("UNITY_6000_0_OR_NEWER");
#elif UNITY_2023_2_OR_NEWER
            sb.Append("UNITY_2023_2_OR_NEWER");
#elif UNITY_2023_1_OR_NEWER
            sb.Append("UNITY_2023_1_OR_NEWER");
#elif UNITY_2022_3_OR_NEWER
            sb.Append("UNITY_2022_3_OR_NEWER");
#elif UNITY_2022_2_OR_NEWER
            sb.Append("UNITY_2022_2_OR_NEWER");
#elif UNITY_2022_1_OR_NEWER
            sb.Append("UNITY_2022_1_OR_NEWER");
#elif UNITY_2021_3_OR_NEWER
            sb.Append("UNITY_2021_3_OR_NEWER");
#elif UNITY_2021_2_OR_NEWER
            sb.Append("UNITY_2021_2_OR_NEWER");
#elif UNITY_2021_1_OR_NEWER
            sb.Append("UNITY_2021_1_OR_NEWER");
#elif UNITY_2020_3_OR_NEWER
            sb.Append("UNITY_2020_3_OR_NEWER");
#endif
            return sb;
        }

        internal static StringBuilder AppendVgoFeatureVersions(this StringBuilder sb)
        {
#if UNIVGO_EXPORT_WEBP_TEXTURE_ENABLE
            sb.Append(", ").Append("UNIVGO_EXPORT_WEBP_TEXTURE_ENABLE");
#endif

#if VGO_FILE_EXTENSION_2
            sb.Append(", ").Append("VGO_FILE_EXTENSION_2");
#endif

#if VGO_2_DISABLE_SCRIPTED_IMPORTER
            sb.Append(", ").Append("VGO_2_DISABLE_SCRIPTED_IMPORTER");
#endif

#if UNIVGO_SCRIPTED_IMPORTER_FORCE_PNG
            sb.Append(", ").Append("UNIVGO_SCRIPTED_IMPORTER_FORCE_PNG");
#endif

#if USE_VGO_SYSTEM_TEXT_JSON_SERIALIZER
            sb.Append(", ").Append("USE_VGO_SYSTEM_TEXT_JSON_SERIALIZER");
#endif
            return sb;
        }

        internal static StringBuilder AppendVgoSpringBoneVersions(this StringBuilder sb)
        {
#if IZAYOI_VGOSPRINGBONE_1_1_OR_NEWER
            sb.Append(", ").Append("IZAYOI_VGOSPRINGBONE_1_1_OR_NEWER");
#elif IZAYOI_VGOSPRINGBONE_1_0
            sb.Append(", ").Append("IZAYOI_VGOSPRINGBONE_1_0");
#endif
            return sb;
        }

        internal static StringBuilder AppendVrmVersion(this StringBuilder sb)
        {
#if VRMC_GLTF_0_125_OR_NEWER
            sb.Append(", ").Append("VRMC_GLTF_0_125_OR_NEWER");
#elif VRMC_GLTF_0_124_OR_NEWER
            sb.Append(", ").Append("VRMC_GLTF_0_124_OR_NEWER");
#endif

#if VRMC_UNIVRM0_0_125_OR_NEWER
            sb.Append(", ").Append("VRMC_UNIVRM0_0_125_OR_NEWER");
#elif VRMC_UNIVRM0_0_124_OR_NEWER
            sb.Append(", ").Append("VRMC_UNIVRM0_0_124_OR_NEWER");
#endif

#if VRMC_UNIVRM1_0_125_OR_NEWER
            sb.Append(", ").Append("VRMC_UNIVRM1_0_125_OR_NEWER");
#elif VRMC_UNIVRM1_0_124_OR_NEWER
            sb.Append(", ").Append("VRMC_UNIVRM1_0_124_OR_NEWER");
#endif

#if VRMC_VRMSHADERS_0_125_OR_NEWER
            sb.Append(", ").Append("VRMC_VRMSHADERS_0_125_OR_NEWER");
#elif VRMC_VRMSHADERS_0_124_OR_NEWER
            sb.Append(", ").Append("VRMC_VRMSHADERS_0_124_OR_NEWER");
#elif VRMC_VRMSHADERS_0_104_OR_NEWER
            sb.Append(", ").Append("VRMC_VRMSHADERS_0_104_OR_NEWER");
#elif VRMC_VRMSHADERS_0_85_OR_NEWER
            sb.Append(", ").Append("VRMC_VRMSHADERS_0_85_OR_NEWER");
#elif VRMC_VRMSHADERS_0_79_OR_NEWER
            sb.Append(", ").Append("VRMC_VRMSHADERS_0_79_OR_NEWER");
#endif
            return sb;
        }

        internal static StringBuilder AppendOrganizationNugetSystemPackageVersions(this StringBuilder sb)
        {
#if ORG_NUGET_SYSTEM_BUFFERS_4_6_1
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_BUFFERS_4_6_1");
#elif ORG_NUGET_SYSTEM_BUFFERS_4_6_0_OR_NEWER
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_BUFFERS_4_6_0_OR_NEWER");
#elif ORG_NUGET_SYSTEM_BUFFERS_4_5_1
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_BUFFERS_4_5_1");
#elif ORG_NUGET_SYSTEM_BUFFERS_4_5_0
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_BUFFERS_4_5_0");
#elif ORG_NUGET_SYSTEM_BUFFERS_4_4_0
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_BUFFERS_4_4_0");
#elif ORG_NUGET_SYSTEM_BUFFERS_4_3_0
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_BUFFERS_4_3_0");
#elif ORG_NUGET_SYSTEM_BUFFERS_4_0_0
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_BUFFERS_4_0_0");
#endif

#if ORG_NUGET_SYSTEM_MEMORY_4_6_0_OR_NEWER
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_MEMORY_4_6_0_OR_NEWER");
#elif ORG_NUGET_SYSTEM_MEMORY_4_5_5
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_MEMORY_4_5_5");
#elif ORG_NUGET_SYSTEM_MEMORY_4_5_4
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_MEMORY_4_5_4");
#elif ORG_NUGET_SYSTEM_MEMORY_4_5_3
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_MEMORY_4_5_3");
#elif ORG_NUGET_SYSTEM_MEMORY_4_5_2
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_MEMORY_4_5_2");
#elif ORG_NUGET_SYSTEM_MEMORY_4_5_1
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_MEMORY_4_5_1");
#elif ORG_NUGET_SYSTEM_MEMORY_4_5_0
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_MEMORY_4_5_0");
#endif

#if ORG_NUGET_SYSTEM_NUMERICS_VECTORS_4_6_0_OR_NEWER
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_NUMERICS_VECTORS_4_6_0_OR_NEWER");
#elif ORG_NUGET_SYSTEM_NUMERICS_VECTORS_4_5_0
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_NUMERICS_VECTORS_4_5_0");
#elif ORG_NUGET_SYSTEM_NUMERICS_VECTORS_4_4_0
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_NUMERICS_VECTORS_4_4_0");
#elif ORG_NUGET_SYSTEM_NUMERICS_VECTORS_4_3_0
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_NUMERICS_VECTORS_4_3_0");
#endif

#if ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_6_1_0_OR_NEWER
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_6_1_0_OR_NEWER");
#elif ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_6_0_0
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_6_0_0");
#elif ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_5_0_0
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_5_0_0");
#elif ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_4_7_0_OR_NEWER
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_4_7_0_OR_NEWER");
#elif ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_4_6_0
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_4_6_0");
#elif ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_4_5_0_OR_NEWER
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_4_5_0_OR_NEWER");
#elif ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_4_4_0
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_4_4_0");
#elif ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_4_3_0
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_RUNTIME_COMPILERSERVICES_UNSAFE_4_3_0");
#endif

#if ORG_NUGET_SYSTEM_TEXT_JSON_11_0_0_OR_NEWER
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_TEXT_JSON_11_0_0_OR_NEWER");
#elif ORG_NUGET_SYSTEM_TEXT_JSON_10_0_0_OR_NEWER
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_TEXT_JSON_10_0_0_OR_NEWER");
#elif ORG_NUGET_SYSTEM_TEXT_JSON_9_0_0_OR_NEWER
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_TEXT_JSON_9_0_0_OR_NEWER");
#elif ORG_NUGET_SYSTEM_TEXT_JSON_8_0_0_OR_NEWER
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_TEXT_JSON_8_0_0_OR_NEWER");
#elif ORG_NUGET_SYSTEM_TEXT_JSON_7_0_0_OR_NEWER
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_TEXT_JSON_7_0_0_OR_NEWER");
#elif ORG_NUGET_SYSTEM_TEXT_JSON_6_0_0_OR_NEWER
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_TEXT_JSON_6_0_0_OR_NEWER");
#elif ORG_NUGET_SYSTEM_TEXT_JSON_5_0_0_OR_NEWER
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_TEXT_JSON_5_0_0_OR_NEWER");
#elif ORG_NUGET_SYSTEM_TEXT_JSON_4_7_0_OR_NEWER
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_TEXT_JSON_4_7_0_OR_NEWER");
#elif ORG_NUGET_SYSTEM_TEXT_JSON_4_6_0_OR_NEWER
            sb.Append(", ").Append("ORG_NUGET_SYSTEM_TEXT_JSON_4_6_0_OR_NEWER");
#endif
            return sb;
        }
    }
}