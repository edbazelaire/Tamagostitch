using UnityEngine;

namespace TamagoStitch
{
    /// <summary>
    /// Centralizes persistent pet visual effects driven by stat/state changes.
    /// Temporary reactions such as petting and food feedback stay owned by their
    /// existing interaction components.
    /// </summary>
    public class PetVisualEffectsController : MonoBehaviour
    {
        public enum CleanlinessTier
        {
            Clean,
            LightDirty,
            Dirty,
            VeryDirty
        }

        [Header("Effect References")]
        [SerializeField] private DirtOverlay dirtOverlay;
        [SerializeField] private GameObject smellEffectRoot;
        [SerializeField] private GameObject fliesEffectRoot;
        [SerializeField] private Sprite[] lightDirtSprites;
        [SerializeField] private Sprite[] heavyDirtSprites;

        [Header("Runtime Binding")]
        [SerializeField] private bool autoSubscribeToManager = true;

        [Header("Cleanliness Thresholds")]
        [SerializeField, Range(0f, 100f)] private float lightDirtyThreshold = 70f;
        [SerializeField, Range(0f, 100f)] private float dirtyThreshold = 40f;
        [SerializeField, Range(0f, 100f)] private float veryDirtyThreshold = 20f;
        [SerializeField, Min(0f)] private float dirtRefreshThreshold = 3f;
        [SerializeField] private bool refreshDirtOverlay = true;

        private TamagotchiManager _manager;
        private bool _subscribed;
        private float _lastAppliedDirtLevel = float.NaN;
        private CleanlinessTier? _lastDirtSpriteTier;

        public CleanlinessTier CurrentTier { get; private set; } = CleanlinessTier.Clean;
        public float CurrentDirtLevel { get; private set; }
        public bool SmellEffectActive => smellEffectRoot != null && smellEffectRoot.activeSelf;
        public bool FliesEffectActive => fliesEffectRoot != null && fliesEffectRoot.activeSelf;

        private void Reset()
        {
            dirtOverlay = GetComponentInChildren<DirtOverlay>(true);
        }

        private void Awake()
        {
            if (dirtOverlay == null)
                dirtOverlay = GetComponentInChildren<DirtOverlay>(true);
        }

        private void OnEnable()
        {
            TrySubscribeToManager();
        }

        private void Start()
        {
            TrySubscribeToManager();
            RefreshVisualState();
        }

        private void OnDisable()
        {
            UnsubscribeFromManager();
        }

        private void OnValidate()
        {
            lightDirtyThreshold = Mathf.Clamp(lightDirtyThreshold, 0f, 100f);
            dirtyThreshold = Mathf.Clamp(dirtyThreshold, 0f, lightDirtyThreshold);
            veryDirtyThreshold = Mathf.Clamp(veryDirtyThreshold, 0f, dirtyThreshold);
            dirtRefreshThreshold = Mathf.Max(0f, dirtRefreshThreshold);
        }

        public void RefreshVisualState()
        {
            if (TamagotchiManager.Instance != null)
            {
                RefreshVisualState(TamagotchiManager.Instance.Cleanliness);
                return;
            }

            RefreshVisualState(100f);
        }

        public void RefreshVisualState(float cleanliness)
        {
            cleanliness = Mathf.Clamp(cleanliness, 0f, 100f);
            CurrentTier = EvaluateCleanlinessTier(cleanliness);
            ApplyDirtSpritesForTier(CurrentTier);

            float dirtLevel = 100f - cleanliness;
            bool shouldRefreshDirt = float.IsNaN(_lastAppliedDirtLevel)
                || Mathf.Abs(dirtLevel - _lastAppliedDirtLevel) >= dirtRefreshThreshold
                || (dirtLevel <= 0f && _lastAppliedDirtLevel > 0f);

            if (shouldRefreshDirt)
                SetDirtLevel(dirtLevel);
            else
                CurrentDirtLevel = dirtLevel;

            SetSmellEffectActive(CurrentTier == CleanlinessTier.Dirty || CurrentTier == CleanlinessTier.VeryDirty);
            SetFliesActive(CurrentTier == CleanlinessTier.VeryDirty);
        }

        public void SetDirtLevel(float value)
        {
            CurrentDirtLevel = Mathf.Clamp(value, 0f, 100f);
            _lastAppliedDirtLevel = CurrentDirtLevel;

            if (refreshDirtOverlay && dirtOverlay != null && dirtOverlay.isActiveAndEnabled)
                dirtOverlay.GenerateSpots(CurrentDirtLevel);
        }

        public void SetSmellEffectActive(bool active)
        {
            SetEffectRootActive(smellEffectRoot, active);
        }

        public void SetFliesActive(bool active)
        {
            SetEffectRootActive(fliesEffectRoot, active);
        }

        public CleanlinessTier EvaluateCleanlinessTier(float cleanliness)
        {
            cleanliness = Mathf.Clamp(cleanliness, 0f, 100f);

            if (cleanliness < veryDirtyThreshold)
                return CleanlinessTier.VeryDirty;
            if (cleanliness < dirtyThreshold)
                return CleanlinessTier.Dirty;
            if (cleanliness < lightDirtyThreshold)
                return CleanlinessTier.LightDirty;

            return CleanlinessTier.Clean;
        }

        private void TrySubscribeToManager()
        {
            if (!autoSubscribeToManager || _subscribed)
                return;

            _manager = TamagotchiManager.Instance;
            if (_manager == null)
                return;

            _manager.OnStatsChanged.AddListener(HandleStatsChanged);
            _subscribed = true;
        }

        private void UnsubscribeFromManager()
        {
            if (!_subscribed || _manager == null)
                return;

            _manager.OnStatsChanged.RemoveListener(HandleStatsChanged);
            _subscribed = false;
            _manager = null;
        }

        private void HandleStatsChanged(float hunger, float happiness, float energy, float cleanliness)
        {
            RefreshVisualState(cleanliness);
        }

        private void ApplyDirtSpritesForTier(CleanlinessTier tier)
        {
            if (dirtOverlay == null || _lastDirtSpriteTier == tier)
                return;

            Sprite[] sprites = tier switch
            {
                CleanlinessTier.Dirty or CleanlinessTier.VeryDirty when HasSprites(heavyDirtSprites) => heavyDirtSprites,
                CleanlinessTier.LightDirty when HasSprites(lightDirtSprites) => lightDirtSprites,
                _ when HasSprites(lightDirtSprites) => lightDirtSprites,
                _ => null
            };

            if (sprites != null)
                dirtOverlay.SetDirtSprites(sprites);

            _lastDirtSpriteTier = tier;
        }

        private static void SetEffectRootActive(GameObject root, bool active)
        {
            if (root == null || root.activeSelf == active)
                return;

            root.SetActive(active);
        }

        private static bool HasSprites(Sprite[] sprites)
        {
            if (sprites == null || sprites.Length == 0)
                return false;

            for (int i = 0; i < sprites.Length; i++)
            {
                if (sprites[i] != null)
                    return true;
            }

            return false;
        }
    }
}
