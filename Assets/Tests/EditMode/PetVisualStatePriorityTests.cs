#if UNITY_EDITOR
using System;
using System.Reflection;
using NUnit.Framework;

namespace Tamagostitch.Tests.EditMode
{
    public class PetVisualStatePriorityTests
    {
        private Type PriorityType => Type.GetType("TamagoStitch.PetVisualStatePriority, Assembly-CSharp", true);

        [Test]
        public void SleepingWinsOverAllNeeds()
        {
            AssertState("Sleeping", Resolve(0f, 0f, 0f, 0f, true));
        }

        [Test]
        public void VeryDirtyWinsOverHungryAndTired()
        {
            AssertState("Dirty", Resolve(0f, 100f, 0f, 10f, false));
        }

        [Test]
        public void HungerWinsOverRegularDirtyAndSad()
        {
            AssertState("Hungry", Resolve(10f, 10f, 100f, 25f, false));
        }

        [Test]
        public void TiredWinsOverRegularDirtyAndSad()
        {
            AssertState("Sleepy", Resolve(80f, 10f, 10f, 25f, false));
        }

        [Test]
        public void RegularDirtyWinsOverSad()
        {
            AssertState("Dirty", Resolve(80f, 10f, 80f, 25f, false));
        }

        [Test]
        public void HappyRequiresCoreNeedsAboveHappyThreshold()
        {
            AssertState("Happy", Resolve(80f, 80f, 80f, 80f, false));
            AssertState("Neutral", Resolve(80f, 80f, 60f, 80f, false));
        }

        private object Resolve(float hunger, float happiness, float energy, float cleanliness, bool isSleeping)
        {
            MethodInfo method = PriorityType.GetMethod(
                "Resolve",
                new[] { typeof(float), typeof(float), typeof(float), typeof(float), typeof(bool) });

            Assert.NotNull(method);
            return method.Invoke(null, new object[] { hunger, happiness, energy, cleanliness, isSleeping });
        }

        private static void AssertState(string expected, object state)
        {
            Assert.NotNull(state);
            Assert.AreEqual(expected, state.ToString());
        }
    }
}
#endif
