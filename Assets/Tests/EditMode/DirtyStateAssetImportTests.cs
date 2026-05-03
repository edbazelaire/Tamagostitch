#if UNITY_EDITOR
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Tamagostitch.Tests.EditMode
{
    public class DirtyStateAssetImportTests
    {
        private const string CleanlinessAssetRoot = "Assets/Art/Effects/Cleanliness";

        [TestCase(CleanlinessAssetRoot + "/Dirt_Light.png", SpriteImportMode.Single)]
        [TestCase(CleanlinessAssetRoot + "/Dirt_Heavy.png", SpriteImportMode.Single)]
        [TestCase(CleanlinessAssetRoot + "/Smell_Puffs.png", SpriteImportMode.Single)]
        [TestCase(CleanlinessAssetRoot + "/Stains_Small.png", SpriteImportMode.Single)]
        [TestCase(CleanlinessAssetRoot + "/Fly_Spritesheet.png", SpriteImportMode.Multiple)]
        public void DirtyStateAssetIsImportedAsTransparentSprite(string path, SpriteImportMode expectedMode)
        {
            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            Assert.NotNull(texture, $"Missing generated cleanliness asset: {path}");

            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            Assert.NotNull(importer, $"Missing TextureImporter for {path}");
            Assert.AreEqual(TextureImporterType.Sprite, importer.textureType);
            Assert.AreEqual(expectedMode, importer.spriteImportMode);
            Assert.IsTrue(importer.alphaIsTransparency);
            Assert.IsFalse(importer.mipmapEnabled);
            Assert.AreEqual(100f, importer.spritePixelsPerUnit);
        }

        [Test]
        public void FlySpritesheetContainsFourLoopFrames()
        {
            Sprite[] sprites = AssetDatabase
                .LoadAllAssetRepresentationsAtPath(CleanlinessAssetRoot + "/Fly_Spritesheet.png")
                .OfType<Sprite>()
                .OrderBy(sprite => sprite.name)
                .ToArray();

            Assert.AreEqual(4, sprites.Length);
            CollectionAssert.AreEqual(new[] { "Fly_0", "Fly_1", "Fly_2", "Fly_3" }, sprites.Select(sprite => sprite.name));
        }
    }
}
#endif
