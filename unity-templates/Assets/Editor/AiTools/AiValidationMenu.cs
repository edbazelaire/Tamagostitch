#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Compilation;
using UnityEngine;

namespace Tamagostitch.Editor.AiTools
{
    public static class AiValidationMenu
    {
        [MenuItem("AI/Validation/Refresh Asset Database")]
        public static void RefreshAssetDatabase()
        {
            AssetDatabase.Refresh();
            Debug.Log("[AI] AssetDatabase refreshed.");
        }

        [MenuItem("AI/Validation/Recompile Scripts")]
        public static void RecompileScripts()
        {
            AssetDatabase.Refresh();
            CompilationPipeline.RequestScriptCompilation();
            Debug.Log("[AI] Script recompilation requested.");
        }

        [MenuItem("AI/Validation/Write Project Snapshot")]
        public static void WriteProjectSnapshot()
        {
            const string dir = "artifacts/ai-validation";
            Directory.CreateDirectory(dir);
            var path = Path.Combine(dir, "unity-project-snapshot.txt");
            var activeScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            File.WriteAllText(path,
                "Unity Version: " + Application.unityVersion + "\n" +
                "Platform: " + Application.platform + "\n" +
                "Active Scene: " + activeScene.name + "\n" +
                "Active Scene Path: " + activeScene.path + "\n" +
                "Is Playing: " + EditorApplication.isPlaying + "\n");
            Debug.Log("[AI] Wrote project snapshot to " + path);
        }
    }
}
#endif
