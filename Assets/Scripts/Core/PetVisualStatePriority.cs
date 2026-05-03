namespace TamagoStitch
{
    public static class PetVisualStatePriority
    {
        public const float CriticalNeedThreshold = 20f;
        public const float DirtyThreshold = 30f;
        public const float VeryDirtyThreshold = 20f;
        public const float HappyThreshold = 60f;

        public static TamagotchiManager.StitchState Resolve(
            float hunger,
            float happiness,
            float energy,
            float cleanliness,
            bool isSleeping)
        {
            if (isSleeping)
                return TamagotchiManager.StitchState.Sleeping;

            if (cleanliness < VeryDirtyThreshold)
                return TamagotchiManager.StitchState.Dirty;

            if (hunger < CriticalNeedThreshold)
                return TamagotchiManager.StitchState.Hungry;

            if (energy < CriticalNeedThreshold)
                return TamagotchiManager.StitchState.Sleepy;

            if (cleanliness < DirtyThreshold)
                return TamagotchiManager.StitchState.Dirty;

            if (happiness < CriticalNeedThreshold)
                return TamagotchiManager.StitchState.Sad;

            if (hunger > HappyThreshold && happiness > HappyThreshold && energy > HappyThreshold)
                return TamagotchiManager.StitchState.Happy;

            return TamagotchiManager.StitchState.Neutral;
        }
    }
}
