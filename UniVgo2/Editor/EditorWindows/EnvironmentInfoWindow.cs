// ----------------------------------------------------------------------
// @Namespace : UniVgo2.Editor
// @Class     : EnvironmentInfoWindow
// ----------------------------------------------------------------------
#nullable enable
namespace UniVgo2.Editor
{
    using UnityEditor;
    using UnityEngine;

    /// <summary>
    /// Environment Info Window
    /// </summary>
    internal sealed class EnvironmentInfoWindow : EditorWindow
    {
        private EnvironmentPopupWindowContent _content = null!;

        private void OnGUI()
        {
            _content.OnGUI(new Rect(0f, 0f, position.width, position.height));
        }

        internal static void ShowCentered(string environmentInfo)
        {
            EnvironmentInfoWindow window = CreateInstance<EnvironmentInfoWindow>();

            window.titleContent = new GUIContent("UniVGO Environment");

            window._content = new EnvironmentPopupWindowContent(environmentInfo);

            Rect mainWindowPosition = EditorGUIUtility.GetMainWindowPosition();

            Vector2 size = window._content.GetWindowSize();

            window.position = new Rect(
                x: mainWindowPosition.x + (mainWindowPosition.width - size.x) * 0.5f,
                y: mainWindowPosition.y + (mainWindowPosition.height - size.y) * 0.5f,
                width: size.x,
                height: size.y);

            window.ShowUtility();

            window.Focus();
        }
    }
}
