#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AI.GlobalQA
{
    public static class GlobalQARunner
    {
        public static void RunFromCommandLine()
        {
            string profile = GetArg("-qaProfile", "smoke");
            string runDir = GetArg("-qaRunDir", Path.Combine("artifacts", "global-qa", DateTime.Now.ToString("yyyyMMdd-HHmmss") + "-" + profile));
            Directory.CreateDirectory(runDir);
            Directory.CreateDirectory(Path.Combine(runDir, "screenshots"));
            Directory.CreateDirectory(Path.Combine(runDir, "state"));
            Directory.CreateDirectory(Path.Combine(runDir, "logs"));

            File.WriteAllText(Path.Combine(runDir, "state", "unity-environment.json"), JsonUtility.ToJson(new EnvironmentInfo
            {
                unityVersion = Application.unityVersion,
                platform = Application.platform.ToString(),
                profile = profile,
                activeScene = SceneManager.GetActiveScene().name,
                timestamp = DateTime.UtcNow.ToString("o")
            }, true));

            DumpSceneHierarchy(Path.Combine(runDir, "state", "scene-hierarchy.json"));
            DumpVisibleObjects(Path.Combine(runDir, "state", "visible-objects.json"));
            CaptureScreenshot(Path.Combine(runDir, "screenshots", "editor-current-view.png"));
            File.WriteAllText(Path.Combine(runDir, "logs", "global-qa-runner.log"), "Global QA capture completed. Add project-specific journey execution here.\n");
            AssetDatabase.Refresh();
        }

        static string GetArg(string name, string fallback)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == name) return args[i + 1];
            }
            return fallback;
        }

        static void CaptureScreenshot(string path)
        {
            ScreenCapture.CaptureScreenshot(path);
        }

        static void DumpSceneHierarchy(string path)
        {
            var roots = SceneManager.GetActiveScene().GetRootGameObjects();
            var lines = new List<string>();
            foreach (var root in roots) AddTransform(lines, root.transform, 0);
            File.WriteAllText(path, "[\n" + string.Join(",\n", lines) + "\n]");
        }

        static void AddTransform(List<string> lines, Transform t, int depth)
        {
            string indent = new string(' ', depth * 2);
            var r = t.GetComponent<RectTransform>();
            string rect = r != null ? $", \"rect\": \"{r.rect}\"" : "";
            lines.Add($"{indent}{{\"name\":\"{Escape(t.name)}\",\"active\":{t.gameObject.activeInHierarchy.ToString().ToLower()},\"depth\":{depth}{rect}}}");
            foreach (Transform child in t) AddTransform(lines, child, depth + 1);
        }

        static void DumpVisibleObjects(string path)
        {
            var renderers = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            var entries = renderers.Select(r => $"{{\"name\":\"{Escape(r.name)}\",\"enabled\":{r.enabled.ToString().ToLower()},\"sortingLayer\":\"{Escape(r.sortingLayerName)}\",\"sortingOrder\":{r.sortingOrder}}}");
            File.WriteAllText(path, "[\n" + string.Join(",\n", entries) + "\n]");
        }

        static string Escape(string value) => value.Replace("\\", "\\\\").Replace("\"", "\\\"");

        [Serializable]
        public class EnvironmentInfo
        {
            public string unityVersion;
            public string platform;
            public string profile;
            public string activeScene;
            public string timestamp;
        }
    }
}
#endif
