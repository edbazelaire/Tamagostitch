// Copy this file to Assets/Editor/AIUIScreenCapture.cs in the Unity project.
// It provides a simple menu item and command-line callable method for UI screenshots.
#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class AIUIScreenCapture
{
    private const string DefaultOutputDir = "artifacts/ui-runs/manual/screenshots";

    [MenuItem("AI/Validation/Capture UI Screenshot")]
    public static void CaptureFromMenu()
    {
        CaptureScreenshot(DefaultOutputDir, "screenshot-manual.png", 1080, 1920);
    }

    // Command-line usage example:
    // Unity -batchmode -projectPath . -executeMethod AIUIScreenCapture.CaptureFromCommandLine -quit \
    //   -aiTaskId UI-HOME-001 -aiState default -aiWidth 1080 -aiHeight 1920
    public static void CaptureFromCommandLine()
    {
        string taskId = GetArg("-aiTaskId", "manual");
        string state = GetArg("-aiState", "default");
        int width = ParseInt(GetArg("-aiWidth", "1080"), 1080);
        int height = ParseInt(GetArg("-aiHeight", "1920"), 1920);
        string outputDir = GetArg("-aiOutputDir", $"artifacts/ui-runs/{taskId}/screenshots");
        string fileName = $"screenshot-{Sanitize(state)}.png";
        CaptureScreenshot(outputDir, fileName, width, height);
    }

    public static void CaptureScreenshot(string outputDir, string fileName, int width, int height)
    {
        Directory.CreateDirectory(outputDir);
        string path = Path.Combine(outputDir, fileName);

        Camera camera = Camera.main;
        if (camera == null)
        {
            Debug.LogError("AIUIScreenCapture: no Camera.main found. Add/tag a camera or customize this script.");
            EditorApplication.Exit(2);
            return;
        }

        RenderTexture renderTexture = new RenderTexture(width, height, 24);
        Texture2D screenshot = new Texture2D(width, height, TextureFormat.RGBA32, false);
        RenderTexture previous = camera.targetTexture;
        RenderTexture previousActive = RenderTexture.active;

        try
        {
            camera.targetTexture = renderTexture;
            RenderTexture.active = renderTexture;
            camera.Render();
            screenshot.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            screenshot.Apply();
            File.WriteAllBytes(path, screenshot.EncodeToPNG());
            Debug.Log($"AIUIScreenCapture: wrote {path}");
        }
        finally
        {
            camera.targetTexture = previous;
            RenderTexture.active = previousActive;
            UnityEngine.Object.DestroyImmediate(renderTexture);
            UnityEngine.Object.DestroyImmediate(screenshot);
        }
    }

    private static string GetArg(string name, string defaultValue)
    {
        string[] args = Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (args[i] == name)
            {
                return args[i + 1];
            }
        }
        return defaultValue;
    }

    private static int ParseInt(string value, int defaultValue)
    {
        return int.TryParse(value, out int result) ? result : defaultValue;
    }

    private static string Sanitize(string value)
    {
        foreach (char c in Path.GetInvalidFileNameChars())
        {
            value = value.Replace(c, '-');
        }
        return value.Replace(' ', '-').ToLowerInvariant();
    }
}
#endif
