#if UNITY_EDITOR
using System;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Tamagostitch.Tests.EditMode
{
    public class PetVisualEffectsPerformanceGuardTests
    {
        private const string FluffPrefabPath = "Assets/Art/Sprites/Characters/Fluff.prefab";

        [Test]
        public void FluffEffectPrefabKeepsMobileFriendlyCaps()
        {
            GameObject root = PrefabUtility.LoadPrefabContents(FluffPrefabPath);

            try
            {
                Component feedback = root.GetComponent(Type.GetType("TamagoStitch.PetInteractionFeedback, Assembly-CSharp", true));
                Assert.NotNull(feedback);

                SerializedObject serializedFeedback = new(feedback);
                Assert.LessOrEqual(serializedFeedback.FindProperty("maxTransientEffects").intValue, 24);

                GameObject fliesRoot = root.transform.Find("FlySwarmEffectRoot").gameObject;
                Assert.IsFalse(fliesRoot.activeSelf);

                Component swarm = fliesRoot.GetComponent(Type.GetType("TamagoStitch.FlySwarmEffect, Assembly-CSharp", true));
                SerializedObject serializedSwarm = new(swarm);
                Assert.LessOrEqual(serializedSwarm.FindProperty("flyRenderers").arraySize, 3);
                Assert.AreEqual(4, serializedSwarm.FindProperty("animationFrames").arraySize);

                GameObject smellRoot = root.transform.Find("SmellEffectRoot").gameObject;
                Assert.IsFalse(smellRoot.activeSelf);
                Assert.NotNull(smellRoot.GetComponent<SpriteRenderer>());
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }
    }
}
#endif
