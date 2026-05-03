#if UNITY_EDITOR
using System.Linq;
using TamagoStitch;
using UnityEditor;
using UnityEngine;

namespace TamagoStitch.Editor
{
    public static class CleanlinessEffectPrefabSetup
    {
        private const string FluffPrefabPath = "Assets/Art/Sprites/Characters/Fluff.prefab";
        private const string DirtLightPath = "Assets/Art/Effects/Cleanliness/Dirt_Light.png";
        private const string DirtHeavyPath = "Assets/Art/Effects/Cleanliness/Dirt_Heavy.png";
        private const string SmellPath = "Assets/Art/Effects/Cleanliness/Smell_Puffs.png";
        private const string FlyPath = "Assets/Art/Effects/Cleanliness/Fly_Spritesheet.png";

        [MenuItem("AI Tools/Setup Cleanliness Effects")]
        public static void Apply()
        {
            ImportEffectAssets();

            GameObject prefabRoot = PrefabUtility.LoadPrefabContents(FluffPrefabPath);
            try
            {
                ConfigurePrefab(prefabRoot);
                PrefabUtility.SaveAsPrefabAsset(prefabRoot, FluffPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(prefabRoot);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void ImportEffectAssets()
        {
            AssetDatabase.ImportAsset(DirtLightPath, ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset(DirtHeavyPath, ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset(SmellPath, ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset(FlyPath, ImportAssetOptions.ForceUpdate);
        }

        private static void ConfigurePrefab(GameObject prefabRoot)
        {
            PetVisualEffectsController controller = GetOrAdd<PetVisualEffectsController>(prefabRoot);
            PetInteractionFeedback interactionFeedback = GetOrAdd<PetInteractionFeedback>(prefabRoot);
            FluffPetting fluffPetting = prefabRoot.GetComponent<FluffPetting>();
            DirtOverlay dirtOverlay = prefabRoot.GetComponentInChildren<DirtOverlay>(true);
            Sprite lightDirt = AssetDatabase.LoadAssetAtPath<Sprite>(DirtLightPath);
            Sprite heavyDirt = AssetDatabase.LoadAssetAtPath<Sprite>(DirtHeavyPath);
            Sprite smellSprite = AssetDatabase.LoadAssetAtPath<Sprite>(SmellPath);
            Sprite[] flyFrames = AssetDatabase.LoadAllAssetRepresentationsAtPath(FlyPath)
                .OfType<Sprite>()
                .OrderBy(sprite => sprite.name)
                .ToArray();

            GameObject smellRoot = ConfigureSmellRoot(prefabRoot.transform, smellSprite);
            GameObject fliesRoot = ConfigureFliesRoot(prefabRoot.transform, flyFrames);

            SerializedObject serializedController = new(controller);
            serializedController.FindProperty("dirtOverlay").objectReferenceValue = dirtOverlay;
            serializedController.FindProperty("smellEffectRoot").objectReferenceValue = smellRoot;
            serializedController.FindProperty("fliesEffectRoot").objectReferenceValue = fliesRoot;
            AssignSpriteArray(serializedController.FindProperty("lightDirtSprites"), new[] { lightDirt });
            AssignSpriteArray(serializedController.FindProperty("heavyDirtSprites"), new[] { heavyDirt });
            serializedController.ApplyModifiedPropertiesWithoutUndo();

            if (fluffPetting != null)
            {
                SerializedObject serializedPetting = new(fluffPetting);
                serializedPetting.FindProperty("interactionFeedback").objectReferenceValue = interactionFeedback;
                serializedPetting.ApplyModifiedPropertiesWithoutUndo();
            }

            if (dirtOverlay != null)
            {
                SerializedObject serializedDirt = new(dirtOverlay);
                AssignSpriteArray(serializedDirt.FindProperty("dirtSprites"), new[] { lightDirt, heavyDirt });
                serializedDirt.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static GameObject ConfigureSmellRoot(Transform parent, Sprite smellSprite)
        {
            GameObject root = FindOrCreateChild(parent, "SmellEffectRoot");

            // Smell uses a ParticleSystem authored directly on the prefab; do not
            // overwrite it. Only keep transform sane and ensure no stray SpriteRenderer.
            if (root.GetComponent<ParticleSystem>() != null)
            {
                SpriteRenderer existingSr = root.GetComponent<SpriteRenderer>();
                if (existingSr != null) Object.DestroyImmediate(existingSr, true);
                root.SetActive(false);
                return root;
            }

            root.transform.localPosition = new Vector3(0f, 0.62f, -0.06f);
            root.transform.localRotation = Quaternion.identity;
            root.transform.localScale = Vector3.one * 0.45f;

            SpriteRenderer renderer = GetOrAdd<SpriteRenderer>(root);
            renderer.sprite = smellSprite;
            renderer.color = new Color(1f, 1f, 1f, 0.88f);
            renderer.sortingLayerName = "Character";
            renderer.sortingOrder = 8;
            renderer.maskInteraction = SpriteMaskInteraction.None;

            root.SetActive(false);
            return root;
        }

        private static GameObject ConfigureFliesRoot(Transform parent, Sprite[] flyFrames)
        {
            GameObject root = FindOrCreateChild(parent, "FlySwarmEffectRoot");
            root.transform.localPosition = Vector3.zero;
            root.transform.localRotation = Quaternion.identity;
            root.transform.localScale = Vector3.one * 0.32f;

            SpriteRenderer[] renderers = new SpriteRenderer[3];
            for (int i = 0; i < renderers.Length; i++)
            {
                GameObject fly = FindOrCreateChild(root.transform, $"Fly_{i + 1}");
                fly.transform.localPosition = new Vector3((i - 1) * 0.28f, 0.6f + i * 0.08f, -0.08f - i * 0.01f);
                fly.transform.localRotation = Quaternion.identity;
                fly.transform.localScale = Vector3.one;

                SpriteRenderer renderer = GetOrAdd<SpriteRenderer>(fly);
                renderer.sprite = flyFrames.Length > 0 ? flyFrames[i % flyFrames.Length] : null;
                renderer.sortingLayerName = "Character";
                renderer.sortingOrder = 9 + i;
                renderer.maskInteraction = SpriteMaskInteraction.None;
                renderers[i] = renderer;
            }

            FlySwarmEffect swarm = GetOrAdd<FlySwarmEffect>(root);
            SerializedObject serializedSwarm = new(swarm);
            AssignObjectArray(serializedSwarm.FindProperty("flyRenderers"), renderers);
            AssignSpriteArray(serializedSwarm.FindProperty("animationFrames"), flyFrames);
            serializedSwarm.FindProperty("orbitRadius").vector2Value = new Vector2(2.4f, 1.2f);
            serializedSwarm.FindProperty("centerOffset").vector2Value = new Vector2(0f, 1.0f);
            serializedSwarm.FindProperty("orbitSpeed").floatValue = 110f;
            serializedSwarm.ApplyModifiedPropertiesWithoutUndo();

            root.SetActive(false);
            return root;
        }

        private static GameObject FindOrCreateChild(Transform parent, string name)
        {
            Transform existing = parent.Find(name);
            if (existing != null)
                return existing.gameObject;

            GameObject child = new(name);
            child.transform.SetParent(parent, false);
            child.layer = parent.gameObject.layer;
            return child;
        }

        private static T GetOrAdd<T>(GameObject gameObject) where T : Component
        {
            T component = gameObject.GetComponent<T>();
            return component != null ? component : gameObject.AddComponent<T>();
        }

        private static void AssignObjectArray<T>(SerializedProperty property, T[] values) where T : Object
        {
            property.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
                property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }

        private static void AssignSpriteArray(SerializedProperty property, Sprite[] values)
        {
            AssignObjectArray(property, values.Where(sprite => sprite != null).ToArray());
        }
    }
}
#endif
