using UnityEngine;
using UnityEngine.Events;

namespace TamagoStitch
{
    public class TamagotchiManager : MonoBehaviour
    {
        public static TamagotchiManager Instance { get; private set; }

        [Header("Stats (0–100)")]
        [SerializeField] private float hunger      = 80f;
        [SerializeField] private float happiness   = 80f;
        [SerializeField] private float energy      = 80f;
        [SerializeField] private float cleanliness = 80f;

        [Header("Decay per second")]
        [SerializeField] private float hungerDecayRate      = 2f;
        [SerializeField] private float happinessDecayRate   = 1f;
        [SerializeField] private float energyDecayRate      = 1.5f;
        [SerializeField] private float cleanlinessDecayRate = 0.5f;

        [Header("Action values")]
        [SerializeField] private float feedGain              = 30f;
        [SerializeField] private float goodFoodHappinessGain = 10f;
        [SerializeField] private float badFoodHappinessLoss  = 15f;
        [SerializeField] private float wantedFoodHungerBonus = 12f;
        [SerializeField] private float wantedFoodHappyBonus  = 8f;
        [SerializeField] private float playHappinessGain     = 25f;
        [SerializeField] private float playEnergyCost        = 15f;
        [SerializeField] private float playDirtCost          = 10f;
        [SerializeField] private float sleepEnergyRestoreRate = 5f;

        [Header("Mini-game rewards")]
        [SerializeField] private float miniGameMinHappinessGain = 10f;
        [SerializeField] private float miniGameMaxHappinessGain = 30f;
        [SerializeField] private float miniGameEnergyCost       = 15f;
        [SerializeField] private float miniGameDirtCost         = 10f;

        [Header("Action cooldown (seconds)")]
        [SerializeField] private float actionDuration = 2f;

        [Header("Save")]
        [SerializeField] private float autoSaveInterval = 30f;

        // ── Events ────────────────────────────────────────────────
        public UnityEvent<float, float, float, float> OnStatsChanged = new();
        public UnityEvent<StitchState>                OnStateChanged  = new();
        public UnityEvent<KitchenCookResult>           OnCookedFoodResolved = new();

        public enum StitchState
        {
            Neutral, Happy, Hungry, Sad, Sleepy, Sleeping, Eating, Playing, Dirty, Angry
        }

        // ── Public read-only state ────────────────────────────────
        public float       Hunger      => hunger;
        public float       Happiness   => happiness;
        public float       Energy      => energy;
        public float       Cleanliness => cleanliness;
        public StitchState CurrentState { get; private set; } = StitchState.Neutral;
        public bool        IsSleeping  => _sleeping;
        public bool        IsInAction  => _actionTimer > 0f;
        public bool        HasPendingCookedFood { get; private set; }
        public KitchenCookResult PendingCookedFood { get; private set; }
        public bool        PendingCookedFoodWasWanted { get; private set; }
        public bool        HasWantedRecipe => _hasWantedRecipe;
        public RecipeType  WantedRecipe    => _wantedRecipe;
        public bool         HasWantedMiniGame => _hasWantedMiniGame;
        public MiniGameType WantedMiniGame    => _wantedMiniGame;
        /// <summary>Colère repas : caresses désactivées jusqu'à un plat cuisine réussi (IsGood).</summary>
        public bool BlocksPettingUntilGoodMeal => _blocksPettingUntilGoodMeal;

        // ── Private ───────────────────────────────────────────────
        private bool  _sleeping;
        private float _actionTimer;
        private float _saveTimer;
        private bool _hasWantedRecipe;
        private RecipeType _wantedRecipe = RecipeType.BadDish;
        private bool _hasWantedMiniGame;
        private MiniGameType _wantedMiniGame = MiniGameType.Memory;
        private bool _blocksPettingUntilGoodMeal;

        // ─────────────────────────────────────────────────────────

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else { Destroy(gameObject); return; }

            LoadGame();
        }

        private void Update()
        {
            // During a timed action (eating / playing animation window)
            if (_actionTimer > 0f)
            {
                _actionTimer -= Time.deltaTime;
                if (_actionTimer <= 0f) RefreshState();
                return;
            }

            if (_sleeping)
            {
                energy = Mathf.Min(100f, energy + sleepEnergyRestoreRate * Time.deltaTime);
                if (energy >= 100f) WakeUp();
            }
            else
            {
                hunger      = Mathf.Max(0f, hunger      - hungerDecayRate      * Time.deltaTime);
                happiness   = Mathf.Max(0f, happiness   - happinessDecayRate   * Time.deltaTime);
                energy      = Mathf.Max(0f, energy      - energyDecayRate      * Time.deltaTime);
                cleanliness = Mathf.Max(0f, cleanliness - cleanlinessDecayRate * Time.deltaTime);
            }

            RefreshState();
            OnStatsChanged.Invoke(hunger, happiness, energy, cleanliness);

            // Auto-save periodique
            _saveTimer += Time.deltaTime;
            if (_saveTimer >= autoSaveInterval)
            {
                _saveTimer = 0f;
                SaveGame();
            }
        }

        // ── Actions ───────────────────────────────────────────────

        public void Feed()
        {
            if (_sleeping || _actionTimer > 0f) return;
            hunger = Mathf.Min(100f, hunger + feedGain);
            TriggerAction(StitchState.Eating);
        }

        public void ApplyCookedFood(KitchenCookResult result)
        {
            if (_sleeping) return;

            PendingCookedFood = result;
            HasPendingCookedFood = true;
            bool wasWantedRecipe = result.IsGood && _hasWantedRecipe && result.MatchedRecipe == _wantedRecipe;
            PendingCookedFoodWasWanted = wasWantedRecipe;
            OnCookedFoodResolved.Invoke(result);

            if (result.IsGood)
            {
                _blocksPettingUntilGoodMeal = false;

                float quality = Mathf.Clamp01(result.Quality01);
                hunger = Mathf.Min(100f, hunger + feedGain * quality);
                happiness = Mathf.Min(100f, happiness + goodFoodHappinessGain * quality);

                if (wasWantedRecipe)
                {
                    hunger = Mathf.Min(100f, hunger + wantedFoodHungerBonus);
                    happiness = Mathf.Min(100f, happiness + wantedFoodHappyBonus);
                    _hasWantedRecipe = false;
                }

                TriggerAction(StitchState.Eating);
            }
            else
            {
                _blocksPettingUntilGoodMeal = true;
                happiness = Mathf.Max(0f, happiness - badFoodHappinessLoss);
                TriggerAction(StitchState.Angry);
            }

            OnStatsChanged.Invoke(hunger, happiness, energy, cleanliness);
            SaveGame();
        }

        public bool TryConsumePendingCookedFood(out KitchenCookResult result)
        {
            return TryConsumePendingCookedFood(out result, out _);
        }

        public bool TryConsumePendingCookedFood(out KitchenCookResult result, out bool wasWantedRecipe)
        {
            result = PendingCookedFood;
            wasWantedRecipe = PendingCookedFoodWasWanted;
            if (!HasPendingCookedFood) return false;

            HasPendingCookedFood = false;
            PendingCookedFoodWasWanted = false;
            return true;
        }

        public void Play()
        {
            if (_sleeping || _actionTimer > 0f || energy < 10f) return;
            happiness   = Mathf.Min(100f, happiness + playHappinessGain);
            energy      = Mathf.Max(0f,   energy    - playEnergyCost);
            cleanliness = Mathf.Max(0f,   cleanliness - playDirtCost);
            TriggerAction(StitchState.Playing);
        }

        public void CompleteMiniGame(float quality01)
        {
            if (_sleeping) return;

            float quality = Mathf.Clamp01(quality01);
            happiness   = Mathf.Min(100f, happiness + Mathf.Lerp(miniGameMinHappinessGain, miniGameMaxHappinessGain, quality));
            energy      = Mathf.Max(0f,   energy - miniGameEnergyCost);
            cleanliness = Mathf.Max(0f,   cleanliness - miniGameDirtCost);

            TriggerAction(StitchState.Playing);
            OnStatsChanged.Invoke(hunger, happiness, energy, cleanliness);
            SaveGame();
        }

        public void ToggleSleep()
        {
            if (_sleeping) WakeUp();
            else
            {
                _sleeping    = true;
                _actionTimer = 0f;
                SetState(StitchState.Sleeping);
            }
        }

        /// <summary>Appelé par BathMiniGame pour remonter la propreté.</summary>
        public void AddCleanliness(float amount)
        {
            cleanliness = Mathf.Clamp(cleanliness + amount, 0f, 100f);
            OnStatsChanged.Invoke(hunger, happiness, energy, cleanliness);
        }

        /// <summary>Appelé par FluffPetting pour augmenter le bonheur en caressant Fluff.</summary>
        public void AddHappiness(float amount)
        {
            if (_sleeping) return;
            happiness = Mathf.Clamp(happiness + amount, 0f, 100f);
            OnStatsChanged.Invoke(hunger, happiness, energy, cleanliness);
        }

        public void SetCleanliness(float value)
        {
            cleanliness = Mathf.Clamp(value, 0f, 100f);
            OnStatsChanged.Invoke(hunger, happiness, energy, cleanliness);
        }

        public void EnsureWantedRecipeIfHungry()
        {
            if (hunger < 20f) EnsureWantedRecipe();
        }

        public void RequestWantedRecipe()
        {
            EnsureWantedRecipe();
        }

        public void RequestWantedMiniGame()
        {
            EnsureWantedMiniGame();
        }

        public void ClearWantedMiniGame()
        {
            _hasWantedMiniGame = false;
        }

        // ── Save / Load ──────────────────────────────────────────

        public void SaveGame()
        {
            var data = new SaveData
            {
                hunger      = hunger,
                happiness   = happiness,
                energy      = energy,
                cleanliness = cleanliness,
                isSleeping  = _sleeping,
                blocksPettingUntilGoodMeal = _blocksPettingUntilGoodMeal
            };
            SaveManager.Save(data);
        }

        private void LoadGame()
        {
            var data = SaveManager.Load();
            if (data == null) return;

            hunger      = data.hunger;
            happiness   = data.happiness;
            energy      = data.energy;
            cleanliness = data.cleanliness;
            _sleeping   = data.isSleeping;
            _blocksPettingUntilGoodMeal = data.blocksPettingUntilGoodMeal;

            // Décroissance hors ligne (plafonné à 1 h)
            double offlineSeconds = SaveManager.GetOfflineSeconds(data);
            if (offlineSeconds > 0)
            {
                float t = Mathf.Min((float)offlineSeconds, 3600f);

                if (_sleeping)
                {
                    energy = Mathf.Min(100f, energy + sleepEnergyRestoreRate * t);
                }
                else
                {
                    hunger      = Mathf.Max(0f, hunger      - hungerDecayRate      * t);
                    happiness   = Mathf.Max(0f, happiness   - happinessDecayRate   * t);
                    energy      = Mathf.Max(0f, energy      - energyDecayRate      * t);
                    cleanliness = Mathf.Max(0f, cleanliness - cleanlinessDecayRate * t);
                }
            }
        }

        private void OnApplicationQuit()                    => SaveGame();
        private void OnApplicationPause(bool paused) { if (paused) SaveGame(); }

        // ── Internals ─────────────────────────────────────────────

        private void TriggerAction(StitchState actionState)
        {
            SetState(actionState);
            _actionTimer = actionDuration;
        }

        private void RefreshState()
        {
            if (_sleeping)                                       { SetState(StitchState.Sleeping); return; }
            if (hunger    < 20f)                                 { EnsureWantedRecipe(); SetState(StitchState.Hungry); return; }
            if (energy    < 20f)                                 { SetState(StitchState.Sleepy);   return; }
            if (cleanliness < 30f)                               { SetState(StitchState.Dirty);    return; }
            if (happiness < 20f)                                 { SetState(StitchState.Sad);      return; }
            if (hunger > 60f && happiness > 60f && energy > 60f) { SetState(StitchState.Happy);    return; }
            SetState(StitchState.Neutral);
        }

        private void SetState(StitchState state)
        {
            if (CurrentState == state) return;
            CurrentState = state;
            OnStateChanged.Invoke(state);
        }

        private void EnsureWantedMiniGame()
        {
            if (_hasWantedMiniGame) return;

            System.Array values = System.Enum.GetValues(typeof(MiniGameType));
            _wantedMiniGame = (MiniGameType)values.GetValue(Random.Range(0, values.Length));
            _hasWantedMiniGame = true;
        }

        private void EnsureWantedRecipe()
        {
            if (_hasWantedRecipe) return;

            KitchenRecipe[] recipes = KitchenCatalog.Recipes;
            if (recipes == null || recipes.Length == 0) return;

            _wantedRecipe = recipes[Random.Range(0, recipes.Length)].Type;
            _hasWantedRecipe = true;
        }

        private void WakeUp()
        {
            _sleeping = false;
            RefreshState();
        }
    }
}
