// ----------------------------------------------------------------------
// @Namespace : UniVgo2.Editor
// @Class     : VgoMenu
// ----------------------------------------------------------------------
#nullable enable
namespace UniVgo2.Editor
{
    using UnityEditor;

    /// <summary>
    /// VGO Menu
    /// </summary>
    public static class VgoMenu
    {
        #region MenuItem

        ///// <summary>
        ///// Tools > UniVGO > Export (Left)
        ///// </summary>
        //[MenuItem("Tools/UniVGO/Export (Left)", priority = 1013)]
        //public static void ExportVgoMenuLeft()
        //{
        //    VgoExportProcessor.ExportVgo(VgoGeometryCoordinate.LeftHanded, VgoUVCoordinate.BottomLeft);
        //}

        ///// <summary>
        ///// Tools > UniVGO > Export (Right)
        ///// </summary>
        //[MenuItem("Tools/UniVGO/Export (Right)", priority = 1014)]
        //public static void ExportVgoMenuRight()
        //{
        //    VgoExportProcessor.ExportVgo(VgoGeometryCoordinate.RightHanded, VgoUVCoordinate.TopLeft);
        //}

        /// <summary>
        /// Tools > UniVGO > Version 2
        /// </summary>
        [MenuItem("Tools/UniVGO/Version 2", priority = 1032)]
        public static void VersionMenu()
        {

#if UNITY_2021_2_OR_NEWER
            string environmentInfo = EnvironmentWriter.GetEnvironmentInfo();
            EnvironmentInfoWindow.ShowCentered(environmentInfo);
#else  // UNITY_2020_3_OR_LOWER
            EnvironmentWriter.Write();
#endif
        }

        #endregion
    }
}