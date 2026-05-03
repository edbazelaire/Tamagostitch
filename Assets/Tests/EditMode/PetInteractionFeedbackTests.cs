#if UNITY_EDITOR
using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Tamagostitch.Tests.EditMode
{
    public class PetInteractionFeedbackTests
    {
        private Type FeedbackType => Type.GetType("TamagoStitch.PetInteractionFeedback, Assembly-CSharp", true);
        private Type StatType => Type.GetType("TamagoStitch.PetFeedbackStat, Assembly-CSharp", true);

        [Test]
        public void PublicFeedbackMethodsExist()
        {
            Type type = FeedbackType;

            Assert.NotNull(type.GetMethod("PlayPositiveFeedback", Type.EmptyTypes));
            Assert.NotNull(type.GetMethod("PlayNegativeFeedback", Type.EmptyTypes));
            Assert.NotNull(type.GetMethod("PlayStatIncreaseFeedback", new[] { StatType }));
            Assert.NotNull(type.GetMethod("PlayStatDecreaseFeedback", new[] { StatType }));
            Assert.NotNull(type.GetMethod("ClearTransientEffects", Type.EmptyTypes));
        }

        [Test]
        public void FeedbackMethodsCanBeCalledRepeatedlyWithoutRunawayEffects()
        {
            GameObject owner = new("PetInteractionFeedbackTest");
            Component feedback = owner.AddComponent(FeedbackType);

            try
            {
                object cleanliness = Enum.Parse(StatType, "Cleanliness");
                object happiness = Enum.Parse(StatType, "Happiness");

                for (int i = 0; i < 8; i++)
                {
                    Invoke(feedback, "PlayPositiveFeedback");
                    Invoke(feedback, "PlayNegativeFeedback");
                    Invoke(feedback, "PlayStatIncreaseFeedback", cleanliness);
                    Invoke(feedback, "PlayStatDecreaseFeedback", happiness);
                }

                int activeCount = GetIntProperty(feedback, "ActiveEffectCount");
                int maxCount = GetIntProperty(feedback, "MaxTransientEffects");
                Assert.Greater(activeCount, 0);
                Assert.LessOrEqual(activeCount, maxCount);

                Invoke(feedback, "ClearTransientEffects");
                Assert.AreEqual(0, GetIntProperty(feedback, "ActiveEffectCount"));
            }
            finally
            {
                Object.DestroyImmediate(owner);
            }
        }

        private static int GetIntProperty(Component component, string propertyName)
        {
            return (int)component.GetType()
                .GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public)
                .GetValue(component);
        }

        private static void Invoke(Component component, string methodName, params object[] args)
        {
            Type[] argTypes = Array.ConvertAll(args, arg => arg.GetType());
            MethodInfo method = component.GetType().GetMethod(methodName, argTypes);

            Assert.NotNull(method, $"Missing method {methodName}");
            method.Invoke(component, args);
        }
    }
}
#endif
