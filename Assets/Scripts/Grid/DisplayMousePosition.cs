using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public static class DisplayMousePosition
{
    public static bool TryGetPosition(
        Camera camera,
        out Vector2 mousePosition)
    {
        mousePosition = default;

        if (camera == null || !Application.isFocused)
        {
            return false;
        }

#if UNITY_EDITOR
        if (!TryGetEditorPosition(camera, out mousePosition))
        {
            return false;
        }
#else
        if (!TryGetStandalonePosition(camera, out mousePosition))
        {
            return false;
        }
#endif

        return camera.pixelRect.Contains(mousePosition);
    }

#if UNITY_EDITOR

    private static bool TryGetEditorPosition(
        Camera camera,
        out Vector2 mousePosition)
    {
        mousePosition = default;

        EditorWindow hoveredWindow = EditorWindow.mouseOverWindow;
        EditorWindow focusedWindow = EditorWindow.focusedWindow;

        if (hoveredWindow == null || focusedWindow == null)
        {
            return false;
        }

        if (hoveredWindow != focusedWindow)
        {
            return false;
        }

        if (hoveredWindow.GetType().Name != "GameView")
        {
            return false;
        }

        if (Display.activeEditorGameViewTarget != camera.targetDisplay)
        {
            return false;
        }

        mousePosition = Input.mousePosition;

        return true;
    }

#else

    private static bool TryGetStandalonePosition(
        Camera camera,
        out Vector2 mousePosition)
    {
        mousePosition = default;

        if (Display.displays.Length == 1)
        {
            if (camera.targetDisplay != 0)
            {
                return false;
            }

            mousePosition = Input.mousePosition;

            return true;
        }

        Vector3 relativePosition =
            Display.RelativeMouseAt(Input.mousePosition);

        if (relativePosition == Vector3.zero)
        {
            return false;
        }

        if ((int)relativePosition.z != camera.targetDisplay)
        {
            return false;
        }

        mousePosition = new Vector2(
            relativePosition.x,
            relativePosition.y
        );

        return true;
    }

#endif
}