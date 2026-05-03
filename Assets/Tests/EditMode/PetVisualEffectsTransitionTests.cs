#if UNITY_EDITOR
using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Tamagostitch.Tests.EditMode
{
    public class PetVisualEffectsTransitionTests
    {
        private Type ControllerType => Type.GetType("TamagoStitch.PetVisualEffectsController, Assembly-CSharp", true);

        [Test]
        public void CleanRecoveryDisablesSmellAndFlies()
        {
            GameObject owner = CreateController(out Component controller, out GameObject smell, out GameObject flies);

            try
            {
                Refresh(controller, 10f);
                Assert.IsTrue(smell.activeSelf);
                Assert.IsTrue(flies.activeSelf);

                Refresh(controller, 100f);
                Assert.IsFalse(smell.activeSelf);
                Assert.IsFalse(flies.activeSelf);
                Assert.AreEqual("Clean", GetCurrentTier(controller));
            }
            finally
            {
                Object.DestroyImmediate(owner);
            }
        }

        [Test]
        public void RapidCleanlinessTransitionsDoNotCreateDuplicateRoots()
        {
            GameObject owner = CreateController(out Component controller, out _, out _);

            try
            {
                int initialChildCount = owner.transform.childCount;
                float[] values = { 100f, 55f, 30f, 10f, 35f, 100f, 15f, 80f };

                for (int i = 0; i < 20; i++)
                    Refresh(controller, values[i % values.Length]);

                Assert.AreEqual(initialChildCount, owner.transform.childCount);
            }
            finally
            {
                Object.DestroyImmediate(owner);
            }
        }

        private GameObject CreateController(out Component controller, out GameObject smell, out GameObject flies)
        {
            GameObject owner = new("PetVisualEffectsTransitionTest");
            smell = new GameObject("SmellEffectRoot");
            flies = new GameObject("FlySwarmEffectRoot");
            smell.transform.SetParent(owner.transform);
            flies.transform.SetParent(owner.transform);
            smell.SetActive(false);
            flies.SetActive(false);

            controller = owner.AddComponent(ControllerType);
            SetPrivateField(controller, "smellEffectRoot", smell);
            SetPrivateField(controller, "fliesEffectRoot", flies);
            return owner;
        }

        private static void Refresh(Component controller, float cleanliness)
        {
            MethodInfo method = controller.GetType().GetMethod("RefreshVisualState", new[] { typeof(float) });
            method.Invoke(controller, new object[] { cleanliness });
        }

        private static string GetCurrentTier(Component controller)
        {
            object tier = controller.GetType()
                .GetProperty("CurrentTier", BindingFlags.Instance | BindingFlags.Public)
                .GetValue(controller);
            return tier.ToString();
        }

        private static void SetPrivateField(Component controller, string fieldName, object value)
        {
            FieldInfo field = controller.GetType()
                .GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);

            Assert.NotNull(field, $"Missing field {fieldName}");
            field.SetValue(controller, value);
        }
    }
}
#endif
