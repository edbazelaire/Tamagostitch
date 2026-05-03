#if UNITY_EDITOR
using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Tamagostitch.Tests.EditMode
{
    public class PetVisualEffectsControllerTests
    {
        private const string ControllerTypeName = "TamagoStitch.PetVisualEffectsController, Assembly-CSharp";

        private Type ControllerType => Type.GetType(ControllerTypeName, true);

        [Test]
        public void PublicControlMethodsExist()
        {
            Type type = ControllerType;

            Assert.NotNull(type.GetMethod("SetDirtLevel", new[] { typeof(float) }));
            Assert.NotNull(type.GetMethod("SetSmellEffectActive", new[] { typeof(bool) }));
            Assert.NotNull(type.GetMethod("SetFliesActive", new[] { typeof(bool) }));
            Assert.NotNull(type.GetMethod("RefreshVisualState", Type.EmptyTypes));
            Assert.NotNull(type.GetMethod("RefreshVisualState", new[] { typeof(float) }));
        }

        [Test]
        public void RepeatedToggleCallsDoNotCreateExtraEffectObjects()
        {
            GameObject owner = CreateController(out Component controller, out GameObject smell, out GameObject flies);

            try
            {
                int initialChildCount = owner.transform.childCount;

                Invoke(controller, "SetSmellEffectActive", true);
                Invoke(controller, "SetSmellEffectActive", true);
                Invoke(controller, "SetFliesActive", true);
                Invoke(controller, "SetFliesActive", true);

                Assert.AreEqual(initialChildCount, owner.transform.childCount);
                Assert.IsTrue(smell.activeSelf);
                Assert.IsTrue(flies.activeSelf);

                Invoke(controller, "SetSmellEffectActive", false);
                Invoke(controller, "SetSmellEffectActive", false);
                Invoke(controller, "SetFliesActive", false);
                Invoke(controller, "SetFliesActive", false);

                Assert.AreEqual(initialChildCount, owner.transform.childCount);
                Assert.IsFalse(smell.activeSelf);
                Assert.IsFalse(flies.activeSelf);
            }
            finally
            {
                Object.DestroyImmediate(owner);
            }
        }

        [Test]
        public void CleanlinessThresholdsDriveExpectedEffects()
        {
            GameObject owner = CreateController(out Component controller, out GameObject smell, out GameObject flies);

            try
            {
                Refresh(controller, 100f);
                AssertTier(controller, "Clean");
                Assert.AreEqual(0f, GetFloatProperty(controller, "CurrentDirtLevel"));
                Assert.IsFalse(smell.activeSelf);
                Assert.IsFalse(flies.activeSelf);

                Refresh(controller, 55f);
                AssertTier(controller, "LightDirty");
                Assert.AreEqual(45f, GetFloatProperty(controller, "CurrentDirtLevel"));
                Assert.IsFalse(smell.activeSelf);
                Assert.IsFalse(flies.activeSelf);

                Refresh(controller, 30f);
                AssertTier(controller, "Dirty");
                Assert.AreEqual(70f, GetFloatProperty(controller, "CurrentDirtLevel"));
                Assert.IsTrue(smell.activeSelf);
                Assert.IsFalse(flies.activeSelf);

                Refresh(controller, 10f);
                AssertTier(controller, "VeryDirty");
                Assert.AreEqual(90f, GetFloatProperty(controller, "CurrentDirtLevel"));
                Assert.IsTrue(smell.activeSelf);
                Assert.IsTrue(flies.activeSelf);

                Refresh(controller, 95f);
                AssertTier(controller, "Clean");
                Assert.IsFalse(smell.activeSelf);
                Assert.IsFalse(flies.activeSelf);
            }
            finally
            {
                Object.DestroyImmediate(owner);
            }
        }

        [Test]
        public void RepeatedRefreshCallsKeepTheSameEffectRoots()
        {
            GameObject owner = CreateController(out Component controller, out _, out _);

            try
            {
                int initialChildCount = owner.transform.childCount;

                for (int i = 0; i < 12; i++)
                    Refresh(controller, i % 2 == 0 ? 15f : 35f);

                Assert.AreEqual(initialChildCount, owner.transform.childCount);
            }
            finally
            {
                Object.DestroyImmediate(owner);
            }
        }

        private GameObject CreateController(out Component controller, out GameObject smell, out GameObject flies)
        {
            GameObject owner = new("PetVisualEffectsControllerTest");
            smell = new GameObject("SmellEffect");
            flies = new GameObject("FliesEffect");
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
            Invoke(controller, "RefreshVisualState", cleanliness);
        }

        private static void AssertTier(Component controller, string expected)
        {
            object tier = controller.GetType()
                .GetProperty("CurrentTier", BindingFlags.Instance | BindingFlags.Public)
                .GetValue(controller);

            Assert.AreEqual(expected, tier.ToString());
        }

        private static float GetFloatProperty(Component controller, string propertyName)
        {
            object value = controller.GetType()
                .GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public)
                .GetValue(controller);

            return (float)value;
        }

        private static void SetPrivateField(Component controller, string fieldName, object value)
        {
            FieldInfo field = controller.GetType()
                .GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);

            Assert.NotNull(field, $"Missing field {fieldName}");
            field.SetValue(controller, value);
        }

        private static void Invoke(Component controller, string methodName, params object[] args)
        {
            Type[] argTypes = Array.ConvertAll(args, arg => arg.GetType());
            MethodInfo method = controller.GetType().GetMethod(methodName, argTypes);

            Assert.NotNull(method, $"Missing method {methodName}");
            method.Invoke(controller, args);
        }
    }
}
#endif
