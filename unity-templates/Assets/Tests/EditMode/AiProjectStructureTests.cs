#if UNITY_EDITOR
using NUnit.Framework;
using UnityEditor;

namespace Tamagostitch.Tests.EditMode
{
    public class AiProjectStructureTests
    {
        [Test]
        public void AssetsFolderExists()
        {
            Assert.IsTrue(AssetDatabase.IsValidFolder("Assets"));
        }

        [Test]
        public void GeneratedAssetsFolderCanExistOrBeCreatedLater()
        {
            // This is intentionally non-destructive. It documents the expected location
            // for AI-generated assets without forcing every project to have it on day one.
            Assert.Pass("AI-generated assets should be placed under Assets/Generated when used.");
        }
    }
}
#endif
