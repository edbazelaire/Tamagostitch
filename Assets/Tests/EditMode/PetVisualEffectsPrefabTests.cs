#if UNITY_EDITOR
using System;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Tamagostitch.Tests.EditMode
{
    public class PetVisualEffectsPrefabTests
    {
        private const string FluffPrefabPath = "Assets/Art/Sprites/Characters/Fluff.prefab";

        [Test]
        public void FluffPrefabHasCleanlinessEffectRootsWired()
        {
            GameObject root = PrefabUtility.LoadPrefabContents(FluffPrefabPath);

            try
            {
                Type controllerType = Type.GetType("TamagoStitch.PetVisualEffectsController, Assembly-CSharp", true);
                Component controller = root.GetComponent(controllerType);
                Assert.NotNull(controller);

                SerializedObject serializedController = new(controller);
                GameObject smellRoot = serializedController.FindProperty("smellEffectRoot").objectReferenceValue as GameObject;
                GameObject fliesRoot = serializedController.FindProperty("fliesEffectRoot").objectReferenceValue as GameObject;
                Object dirtOverlay = serializedController.FindProperty("dirtOverlay").objectReferenceValue;

                Assert.NotNull(dirtOverlay);
                Assert.NotNull(smellRoot);
                Assert.NotNull(fliesRoot);
                Assert.IsFalse(smellRoot.activeSelf);
                Assert.IsFalse(fliesRoot.activeSelf);
                Assert.NotNull(smellRoot.GetComponent<SpriteRenderer>().sprite);

                Type flySwarmType = Type.GetType("TamagoStitch.FlySwarmEffect, Assembly-CSharp", true);
                Component flySwarm = fliesRoot.GetComponent(flySwarmType);
                Assert.NotNull(flySwarm);

                SerializedObject serializedFlySwarm = new(flySwarm);
                Assert.AreEqual(3, serializedFlySwarm.FindProperty("flyRenderers").arraySize);
                Assert.AreEqual(4, serializedFlySwarm.FindProperty("animationFrames").arraySize);

                Assert.AreEqual(1, serializedController.FindProperty("lightDirtSprites").arraySize);
                Assert.AreEqual(1, serializedController.FindProperty("heavyDirtSprites").arraySize);

                Type interactionFeedbackType = Type.GetType("TamagoStitch.PetInteractionFeedback, Assembly-CSharp", true);
                Type pettingType = Type.GetType("TamagoStitch.FluffPetting, Assembly-CSharp", true);
                Component interactionFeedback = root.GetComponent(interactionFeedbackType);
                Component petting = root.GetComponent(pettingType);
                Assert.NotNull(interactionFeedback);
                Assert.NotNull(petting);

                SerializedObject serializedPetting = new(petting);
                Assert.AreSame(interactionFeedback, serializedPetting.FindProperty("interactionFeedback").objectReferenceValue);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }
    }
}
#endif
