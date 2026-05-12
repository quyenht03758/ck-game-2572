using UnityEngine;
using UnityEditor;

[InitializeOnLoad]
public static class AutoScreenshotFinal
{
    static AutoScreenshotFinal()
    {
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredPlayMode)
        {
            GameObject cam = GameObject.Find("Main Camera");
            if (cam != null && cam.GetComponent<AutoSetupFinal>() == null)
            {
                cam.AddComponent<AutoSetupFinal>();
            }
        }
    }
}
