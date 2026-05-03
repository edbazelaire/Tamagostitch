using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace TamagoStitch
{
    /// <summary>
    /// Tap, click or drag over Fluff's body sprite to pet him. The petting clip loops
    /// for as long as the pointer stays held within the body bounds. Bottom half plays
    /// Petting_Body. Upper half splits into cheek zones vs center head (Petting_01 /
    /// Petting_Cheek_L / Petting_Cheek_R — coordinates use Body sprite local bounds so
    /// flip/rotation stay correct). After release, plays one Happy_xx celebration.
    /// </summary>
    public class FluffPetting : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private Animator animator;
        [SerializeField] private Renderer bodyRenderer;
        [SerializeField] private Camera   worldCamera;
        [SerializeField] private PetInteractionFeedback interactionFeedback;

        [Header("Hand cursor")]
        [SerializeField] private Sprite handCursorSprite;
        [SerializeField] private Vector2 handCursorScale = new(0.06f, 0.06f);
        [SerializeField] private Vector2 handCursorWorldOffset = new(0.25f, -0.2f);
        [SerializeField] private int handSortingOrderOffset = 50;
        [SerializeField] private Color handCursorColor = new(1f, 1f, 1f, 0.95f);

        [Header("Animator states")]
        [SerializeField] private string headState       = "Petting_01";
        [SerializeField] private string bodyState       = "Petting_Body";
        [SerializeField] private string leftCheekState  = "Petting_Cheek_L";
        [SerializeField] private string rightCheekState = "Petting_Cheek_R";
        [Tooltip("Variantes d'animation finale tirées au sort à chaque déclenchement.")]
        [SerializeField] private string[] happyStates = { "Happy_01", "Happy_02" };
        [Tooltip("Lecture une fois quand le gâteau de cuisine est mauvais (en même temps que la bulle).")]
        [SerializeField] private string badFoodAngryState = "Angry_01";
        [Tooltip("Pose / loop tenue après la réaction (gâteau mauvais).")]
        [SerializeField] private string annoyedHoldState = "Enervée";
        [Tooltip("Clip une fois pour caca / poisson pourri.")]
        [SerializeField] private string badFoodSpitState = "BadFood_Spit";
        [Tooltip("Carence repas : une fois ce clip joué, retour sur Enervée si toujours bloqué.")]
        [SerializeField] private string refusePettingState = "Refuse_Caress";
        [SerializeField] private string idleAnimatorState = "Idle";
        [SerializeField] private float refusePettingCooldown = 0.85f;

        [Header("Bad food VFX")]
        [SerializeField] private SpriteRenderer headTintSprite;
        [SerializeField] private float spicyTintDuration = 0.85f;
        [SerializeField] private Color spicyHeadTintColor = new Color(1f, 0.55f, 0.55f, 1f);
        [Tooltip("Multiples des extents du body : X = écart latéral fumée, Y = hauteur oreilles.")]
        [SerializeField] private Vector2 earSmokeOffsetExtents = new Vector2(0.42f, 0.62f);
        [Tooltip("Optionnel ; sinon chargement auto depuis Assets/Art/Icons/Shower/Bulles.png (éditeur).")]
        [SerializeField] private Sprite[] showerBubbleSprites;
        [Tooltip("Nombre de grosses bulles savon (effet douche).")]
        [SerializeField] private int soapBigBubbleCount = 5;
        [SerializeField] private float soapFloatLifetime = 5.5f;
        [SerializeField] private Vector2 soapSpawnStaggerRange = new Vector2(0.45f, 0.85f);
        [SerializeField] private Vector2 soapBubbleScaleRange = new Vector2(0.38f, 0.55f);
        [SerializeField] private float soapRiseSpeed = 0.2f;
        [SerializeField] private float soapWobbleAmplitude = 0.16f;
        [SerializeField] private float soapWobbleNoiseSpeed = 0.85f;
        [SerializeField] private float soapSineWobbleFreq = 2.1f;
        [Tooltip("Dispersion initiale à la bouche.")]
        [SerializeField] private float soapBubbleMouthSpread = 0.05f;
        [Tooltip("Dépasse la bouche en unités monde (X suit le flip du personnage).")]
        [SerializeField] private Vector3 spitMouthOffset = new Vector3(0.25f, 0.35f, -0.05f);
        [SerializeField] private int spitParticleCount = 14;

        private Sprite[] _resolvedShowerBubbles = System.Array.Empty<Sprite>();

        [Header("Hitbox (joues)")]
        [Tooltip("Sur le sprite Body : X normalisé 0 = gauche, 1 = droite. Au-dessous = joue gauche.")]
        [SerializeField] private float cheekLeftMaxNormalizedX = 0.4f;
        [Tooltip("Au-dessus de cette valeur X = joue droite.")]
        [SerializeField] private float cheekRightMinNormalizedX = 0.6f;
        [Tooltip("Sur le sprite Body : Y normalisé. En dessous, les caresses en zone haute (au-dessus du centre monde) utilisent Petting_01 (milieu du visage).")]
        [SerializeField] private float cheekBandMinNormalizedY = 0.35f;

        [Header("Bonheur")]
        [SerializeField] private float happinessPerHeadPet        = 1.5f;
        [SerializeField] private float happinessPerBellyPet       = 2.0f;
        [SerializeField] private float happinessPerCheekPet     = 1.5f;
        [SerializeField] private float endAnimationHappinessBonus = 6f;

        [Header("Cadence")]
        [Tooltip("Intervalle entre deux gains de bonheur lorsque l'on maintient le doigt sur Fluff (s).")]
        [SerializeField] private float pettingCooldown   = 0.25f;
        [Tooltip("Réinitialiser le compteur si aucune caresse pendant ce délai (s).")]
        [SerializeField] private float petCountResetAfter = 30f;

        [Header("Cœurs")]
        [SerializeField] private float heartSpawnInterval = 0.45f;
        [SerializeField] private float heartLifetime      = 1.4f;
        [SerializeField] private float heartRiseSpeed     = 1.4f;
        [SerializeField] private Vector2 heartScale       = new(0.55f, 0.55f);
        [SerializeField] private Color heartColor         = new(1f, 0.42f, 0.62f, 0.95f);

        [Header("Speech bubble")]
        [SerializeField] private Sprite speechBubbleHappy01;
        [SerializeField] private Sprite speechBubbleHappy02;
        [SerializeField] private Sprite speechBubbleHappy03;
        [SerializeField] private float speechBubbleLifetime = 2.2f;
        [SerializeField] private Vector2 speechBubbleScale = new(0.7f, 0.7f);
        [SerializeField] private float speechBubbleXOffset = 0.45f;
        [SerializeField] private float speechBubbleYOffset = 0.9f;
        [SerializeField] private int speechBubbleSortingOrderOffset = 60;

        private Transform _handCursor;
        private SpriteRenderer _handCursorRenderer;
        private Coroutine     _handPunch;
        private Coroutine _speechBubbleRoutine;
        private Coroutine _foodReactionRoutine;
        private GameObject _speechBubbleObject;

        private float _lastRefusePetTime = -999f;
        private Coroutine _refusePetRoutine;

        private float _lastPetTime = -999f;
        private int   _petCount;
        private float _nextHeartTime;
        private Vector3 _handCursorBaseScale;

        private static Sprite _sHeartSprite;
        private static Sprite _sHappyFoodBubble;
        private static Sprite _sVeryHappyFoodBubble;
        private static Sprite _sUnhappyFoodBubble;
        private static Sprite _sVeryUnhappyFoodBubble;
        private static Sprite _sReactionDotSprite;

        public bool IsShowingTemporaryFeedback =>
            _speechBubbleRoutine != null ||
            _foodReactionRoutine != null ||
            _refusePetRoutine != null ||
            _petCount > 0 ||
            IsAnyPettingState();

        // ─────────────────────────────────────────────────────────

        private void Awake()
        {
            if (animator == null)    animator    = GetComponentInChildren<Animator>(true);
            if (worldCamera == null) worldCamera = Camera.main;
            if (interactionFeedback == null)
                interactionFeedback = GetComponent<PetInteractionFeedback>()
                                   ?? GetComponentInParent<PetInteractionFeedback>()
                                   ?? GetComponentInChildren<PetInteractionFeedback>(true);
            if (bodyRenderer == null)
            {
                var t = transform.Find("Fluff/Body");
                if (t != null) bodyRenderer = t.GetComponent<Renderer>();
            }

            if (headTintSprite == null)
            {
                Transform face = transform.Find("Fluff/bone_1/bone_2/bone_9");
                if (face != null) headTintSprite = face.GetComponent<SpriteRenderer>();
            }

            if (showerBubbleSprites != null && showerBubbleSprites.Length > 0)
                _resolvedShowerBubbles = showerBubbleSprites;
            else
                _resolvedShowerBubbles = LoadShowerBubblesFromBullesPng();

#if UNITY_EDITOR
            if (handCursorSprite == null)
                handCursorSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Sprites/Other/Hand.png");
#endif
            EnsureHandCursor();
        }

        private static bool CanPetFluffNow()
        {
            TamagotchiManager m = TamagotchiManager.Instance;
            if (m == null) return true;
            return !m.IsSleeping && !m.BlocksPettingUntilGoodMeal;
        }

        private static Sprite[] LoadShowerBubblesFromBullesPng()
        {
#if UNITY_EDITOR
            Object[] assets = UnityEditor.AssetDatabase.LoadAllAssetsAtPath("Assets/Art/Icons/Shower/Bulles.png");
            var list = new List<Sprite>();
            for (int i = 0; i < assets.Length; i++)
            {
                if (assets[i] is Sprite s) list.Add(s);
            }

            list.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
            return list.Count > 0 ? list.ToArray() : System.Array.Empty<Sprite>();
#else
            return System.Array.Empty<Sprite>();
#endif
        }

        private Vector3 GetMouthWorldPosition()
        {
            if (bodyRenderer == null) return transform.position;

            float flip = Mathf.Sign(transform.lossyScale.x);
            Bounds wb = bodyRenderer.bounds;
            Vector3 p = wb.center;
            p.x += spitMouthOffset.x * flip;
            p.y += spitMouthOffset.y;
            p.z += spitMouthOffset.z;
            return p;
        }

        private Sprite PickShowerBubbleSprite(int index)
        {
            if (_resolvedShowerBubbles != null && _resolvedShowerBubbles.Length > 0)
            {
                int n = _resolvedShowerBubbles.Length;
                int j = (index + Random.Range(0, n)) % n;
                return _resolvedShowerBubbles[j];
            }

            return GetReactionDotSprite();
        }

        private void TryTriggerRefusePetting()
        {
            if (animator == null || string.IsNullOrEmpty(refusePettingState)) return;
            if (_refusePetRoutine != null) return;
            if (_foodReactionRoutine != null) return;
            if (Time.time < _lastRefusePetTime + refusePettingCooldown) return;

            _lastRefusePetTime = Time.time;
            _refusePetRoutine = StartCoroutine(RefusePettingSequence());
        }

        private IEnumerator RefusePettingSequence()
        {
            interactionFeedback?.PlayNegativeFeedback();
            EnsurePlaying(refusePettingState, forceRestart: true);
            yield return WaitForAnimatorStateEnd(0, refusePettingState);

            TamagotchiManager m = TamagotchiManager.Instance;
            if (m != null && m.BlocksPettingUntilGoodMeal)
                EnsurePlaying(annoyedHoldState, forceRestart: false);
            else if (!string.IsNullOrEmpty(idleAnimatorState))
                EnsurePlaying(idleAnimatorState, forceRestart: false);

            _refusePetRoutine = null;
        }

        private void Update()
        {
            UpdateHandCursor();

            if (_petCount > 0 && Time.time - _lastPetTime >= petCountResetAfter)
                _petCount = 0;

            bool pointerHeld = IsPointerHeld(out Vector2 screenPos);
            bool pointerOverBody = false;
            Vector3 world = default;

            if (pointerHeld && worldCamera != null && bodyRenderer != null)
            {
                world = ScreenToWorldOnBody(screenPos);
                Bounds bodyBounds = bodyRenderer.bounds;
                pointerOverBody = bodyBounds.Contains(new Vector3(world.x, world.y, bodyBounds.center.z));
            }

            TamagotchiManager mgr = TamagotchiManager.Instance;
            bool mealRefusesPet = mgr != null && mgr.BlocksPettingUntilGoodMeal;
            if (mealRefusesPet && pointerHeld && pointerOverBody)
            {
                bool overUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
                if (!overUi) TryTriggerRefusePetting();
            }

            bool inPetState = IsAnyPettingState();
            bool canInteract = CanPetFluffNow();

            if (inPetState && !canInteract)
            {
                _petCount = 0;
                ClearSpeechBubble();
                inPetState = false;
            }

            if (inPetState && (!pointerHeld || !pointerOverBody))
            {
                FinishPettingSession();
                inPetState = false;
            }

            if (inPetState) TrySpawnHeart();

            // Pet input — works for taps, clicks AND held drags.
            if (!canInteract) return;
            if (worldCamera == null || bodyRenderer == null) return;
            if (Time.time - _lastPetTime < pettingCooldown) return;
            if (!pointerHeld || !pointerOverBody) return;
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

            Bounds  wb    = bodyRenderer.bounds;

            if (world.y < wb.center.y)
            {
                PetBelly();
                return;
            }

            ResolveUpperBodyPet(world);
        }

        private void ResolveUpperBodyPet(Vector3 world)
        {
            if (!TryGetNormalizedOnBody(world, out float nx, out float ny))
            {
                PetHead();
                return;
            }

            if (ny >= cheekBandMinNormalizedY && nx < cheekLeftMaxNormalizedX)
                PetLeftCheek();
            else if (ny >= cheekBandMinNormalizedY && nx > cheekRightMinNormalizedX)
                PetRightCheek();
            else
                PetHead();
        }

        /// <returns>Normalized X/Y in Body sprite local space (0–1 inside localBounds).</returns>
        private bool TryGetNormalizedOnBody(Vector3 world, out float nx, out float ny)
        {
            nx = 0.5f;
            ny = 0.5f;

            if (bodyRenderer is SpriteRenderer sr)
            {
                Vector3 local = sr.transform.InverseTransformPoint(world);
                Bounds lb = sr.localBounds;
                float dx = lb.max.x - lb.min.x;
                float dy = lb.max.y - lb.min.y;
                if (dx <= 1e-6f || dy <= 1e-6f) return false;

                nx = Mathf.InverseLerp(lb.min.x, lb.max.x, local.x);
                ny = Mathf.InverseLerp(lb.min.y, lb.max.y, local.y);
                return true;
            }

            Bounds wb = bodyRenderer.bounds;
            nx = Mathf.InverseLerp(wb.min.x, wb.max.x, world.x);
            ny = Mathf.InverseLerp(wb.min.y, wb.max.y, world.y);
            return wb.Contains(new Vector3(world.x, world.y, wb.center.z));
        }

        private bool IsAnyPettingState()
        {
            return IsCurrentState(headState)
                || IsCurrentState(bodyState)
                || IsCurrentState(leftCheekState)
                || IsCurrentState(rightCheekState);
        }

        // ── Pointer ───────────────────────────────────────────────

        private static bool IsPointerHeld(out Vector2 screenPos)
        {
            screenPos = default;

            var t = Touchscreen.current;
            if (t != null && t.primaryTouch.press.isPressed)
            {
                screenPos = t.primaryTouch.position.ReadValue();
                return true;
            }

            var m = Mouse.current;
            if (m != null && m.leftButton.isPressed)
            {
                screenPos = m.position.ReadValue();
                return true;
            }

            return false;
        }

        private static Vector2? GetCurrentPointerScreen()
        {
            var t = Touchscreen.current;
            if (t != null && t.primaryTouch.press.isPressed)
                return t.primaryTouch.position.ReadValue();

            var m = Mouse.current;
            if (m != null) return m.position.ReadValue();

            return null;
        }

        private Vector3 ScreenToWorldOnBody(Vector2 screenPos)
        {
            float depth = Mathf.Abs(worldCamera.transform.position.z - bodyRenderer.bounds.center.z);
            return worldCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, depth));
        }

        // ── Petting actions ──────────────────────────────────────

        private void PetHead()
        {
            ClearSpeechBubble();
            _lastPetTime = Time.time;
            _petCount++;
            TamagotchiManager.Instance?.AddHappiness(happinessPerHeadPet);
            EnsurePlaying(headState);
            PunchHand();
        }

        private void PetLeftCheek()
        {
            ClearSpeechBubble();
            _lastPetTime = Time.time;
            _petCount++;
            TamagotchiManager.Instance?.AddHappiness(happinessPerCheekPet);
            EnsurePlaying(leftCheekState);
            PunchHand();
        }

        private void PetRightCheek()
        {
            ClearSpeechBubble();
            _lastPetTime = Time.time;
            _petCount++;
            TamagotchiManager.Instance?.AddHappiness(happinessPerCheekPet);
            EnsurePlaying(rightCheekState);
            PunchHand();
        }

        private void PetBelly()
        {
            ClearSpeechBubble();
            _lastPetTime = Time.time;
            _petCount++;
            TamagotchiManager.Instance?.AddHappiness(happinessPerBellyPet);
            EnsurePlaying(bodyState);
            PunchHand();
        }

        private string PickHappyState()
        {
            if (happyStates == null || happyStates.Length == 0) return "Happy_01";
            return happyStates[Random.Range(0, happyStates.Length)];
        }

        private void FinishPettingSession()
        {
            if (_petCount <= 0) return;

            TamagotchiManager.Instance?.AddHappiness(endAnimationHappinessBonus);
            float happiness = TamagotchiManager.Instance != null ? TamagotchiManager.Instance.Happiness : 100f;
            EnsurePlaying(PickHappyState());
            ShowHappySpeechBubble(happiness);
            interactionFeedback?.PlayPositiveFeedback();
            _petCount = 0;
        }

        public void PlayFoodReaction(KitchenCookResult result, bool wasWantedRecipe)
        {
            if (_foodReactionRoutine != null) StopCoroutine(_foodReactionRoutine);
            _foodReactionRoutine = StartCoroutine(FoodReaction(result, wasWantedRecipe));
        }

        private IEnumerator FoodReaction(KitchenCookResult result, bool wasWantedRecipe)
        {
            _petCount = 0;

            if (result.IsGood)
            {
                EnsurePlaying(PickHappyState());
                ShowReactionSpeechBubble(wasWantedRecipe ? GetVeryHappyFoodBubbleSprite() : GetHappyFoodBubbleSprite());
                SpawnFoodHearts(wasWantedRecipe ? 8 : 4);
                interactionFeedback?.PlayStatIncreaseFeedback(wasWantedRecipe ? PetFeedbackStat.Hunger : PetFeedbackStat.Happiness);
                yield return BounceBody(wasWantedRecipe ? 0.65f : 0.4f, wasWantedRecipe ? 0.16f : 0.08f);
            }
            else
            {
                bool isSpecialBadFood = result.BadReaction != KitchenBadFoodReaction.None;
                ShowReactionSpeechBubble(GetAngryFoodBubbleSprite(isSpecialBadFood ? 3 : 2));
                interactionFeedback?.PlayStatDecreaseFeedback(PetFeedbackStat.Happiness);

                string primaryAnimState =
                    result.BadReaction is KitchenBadFoodReaction.Puke or KitchenBadFoodReaction.SoapBubbles
                        ? badFoodSpitState
                        : badFoodAngryState;
                EnsurePlaying(primaryAnimState, forceRestart: true);

                if (isSpecialBadFood)
                    LaunchBadFoodVfx(result.BadReaction);

                StartCoroutine(ShakeBody(isSpecialBadFood ? 0.9f : 0.45f, isSpecialBadFood ? 0.11f : 0.05f));

                yield return WaitForAnimatorStateEnd(0, primaryAnimState);

                EnsurePlaying(annoyedHoldState, forceRestart: true);
            }

            _foodReactionRoutine = null;
        }

        private bool IsCurrentState(string state)
        {
            if (animator == null || string.IsNullOrEmpty(state)) return false;
            return animator.GetCurrentAnimatorStateInfo(0).IsName(state);
        }

        private void EnsurePlaying(string state, bool forceRestart = false)
        {
            if (animator == null || string.IsNullOrEmpty(state)) return;
            if (!animator.gameObject.activeInHierarchy) return;
            if (!forceRestart && IsCurrentState(state)) return;
            animator.Play(state, 0, 0f);
        }

        private IEnumerator WaitForAnimatorStateEnd(int layer, string stateName)
        {
            if (animator == null || string.IsNullOrEmpty(stateName)) yield break;

            yield return null;
            float elapsed = 0f;
            const float maxWait = 12f;

            while (elapsed < maxWait)
            {
                elapsed += Time.deltaTime;

                if (animator.IsInTransition(layer))
                {
                    yield return null;
                    continue;
                }

                AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(layer);
                if (info.IsName(stateName) && info.normalizedTime >= 0.995f)
                    yield break;

                yield return null;
            }
        }

        // ── Hand cursor ──────────────────────────────────────────

        private void EnsureHandCursor()
        {
            if (_handCursor != null) return;

            var go = new GameObject("PettingHand");
            go.transform.SetParent(transform, false);

            _handCursorRenderer = go.AddComponent<SpriteRenderer>();
            _handCursorRenderer.sprite = handCursorSprite;
            _handCursorRenderer.color = handCursorColor;
            ApplySorting(_handCursorRenderer, handSortingOrderOffset);

            _handCursor = go.transform;
            _handCursorBaseScale = new Vector3(handCursorScale.x, handCursorScale.y, 1f);
            _handCursor.localScale = _handCursorBaseScale;
            go.SetActive(false);
        }

        private void UpdateHandCursor()
        {
            if (!CanPetFluffNow())
            {
                if (_handCursor != null && _handCursor.gameObject.activeSelf) _handCursor.gameObject.SetActive(false);
                return;
            }

            if (_handCursor == null) return;

            Vector2? screen = GetCurrentPointerScreen();
            if (screen == null || worldCamera == null || bodyRenderer == null)
            {
                if (_handCursor.gameObject.activeSelf) _handCursor.gameObject.SetActive(false);
                return;
            }

            Vector3 world = ScreenToWorldOnBody(screen.Value);
            Bounds  wb    = bodyRenderer.bounds;
            bool    over  = wb.Contains(new Vector3(world.x, world.y, wb.center.z));

            if (over != _handCursor.gameObject.activeSelf) _handCursor.gameObject.SetActive(over);
            if (!over) return;

            ApplySorting(_handCursorRenderer, handSortingOrderOffset);
            _handCursor.position = new Vector3(
                world.x + handCursorWorldOffset.x,
                world.y + handCursorWorldOffset.y,
                wb.center.z - 0.2f);
        }

        private void PunchHand()
        {
            if (_handCursor == null) return;
            if (_handPunch != null) StopCoroutine(_handPunch);
            _handPunch = StartCoroutine(HandPunch());
        }

        private IEnumerator HandPunch()
        {
            const float duration = 0.18f;
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float p = t / duration;
                float k = 1f + 0.4f * Mathf.Sin(p * Mathf.PI);
                _handCursor.localScale = _handCursorBaseScale * k;
                yield return null;
            }
            _handCursor.localScale = _handCursorBaseScale;
            _handPunch = null;
        }

        // ── Speech bubble ────────────────────────────────────────

        private void ShowHappySpeechBubble(float happiness)
        {
            Sprite sprite = GetHappySpeechBubbleSprite(happiness);
            if (sprite == null || bodyRenderer == null) return;

            ClearSpeechBubble();
            _speechBubbleRoutine = StartCoroutine(ShowSpeechBubble(sprite));
        }

        private void ShowReactionSpeechBubble(Sprite sprite)
        {
            if (sprite == null || bodyRenderer == null) return;

            ClearSpeechBubble();
            _speechBubbleRoutine = StartCoroutine(ShowSpeechBubble(sprite));
        }

        private Sprite GetHappySpeechBubbleSprite(float happiness)
        {
            if (happiness < 40f) return null;
            if (happiness < 60f) return GetSpeechBubbleSprite("SpeechBubbles_Happy_01") ?? speechBubbleHappy01;
            if (happiness < 90f) return GetSpeechBubbleSprite("SpeechBubbles_Happy_02") ?? speechBubbleHappy02;
            return GetSpeechBubbleSprite("SpeechBubbles_Happy_03") ?? speechBubbleHappy03;
        }

        private IEnumerator ShowSpeechBubble(Sprite sprite)
        {
            var go = new GameObject("SpeechBubble");
            _speechBubbleObject = go;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            ApplySorting(sr, speechBubbleSortingOrderOffset);

            Bounds wb = bodyRenderer.bounds;
            float bubbleX = wb.center.x + Mathf.Max(1.65f, speechBubbleXOffset + 1f);
            go.transform.position = new Vector3(
                bubbleX,
                wb.center.y + wb.extents.y + speechBubbleYOffset,
                wb.center.z - 0.25f);
            go.transform.localScale = new Vector3(speechBubbleScale.x, speechBubbleScale.y, 1f);

            float t = 0f;
            Color baseColor = sr.color;
            while (t < speechBubbleLifetime && go != null)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / speechBubbleLifetime);
                float fade = p < 0.75f ? 1f : Mathf.SmoothStep(1f, 0f, (p - 0.75f) / 0.25f);
                sr.color = new Color(baseColor.r, baseColor.g, baseColor.b, baseColor.a * fade);
                yield return null;
            }

            if (go != null) Destroy(go);
            if (_speechBubbleObject == go) _speechBubbleObject = null;
            _speechBubbleRoutine = null;
        }

        private void ClearSpeechBubble()
        {
            if (_speechBubbleRoutine != null)
            {
                StopCoroutine(_speechBubbleRoutine);
                _speechBubbleRoutine = null;
            }

            if (_speechBubbleObject != null)
            {
                Destroy(_speechBubbleObject);
                _speechBubbleObject = null;
            }
        }

        private IEnumerator BounceBody(float duration, float intensity)
        {
            if (bodyRenderer == null) yield break;

            Transform target = bodyRenderer.transform;
            Vector3 baseScale = target.localScale;
            float t = 0f;
            while (t < duration && target != null)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / duration);
                float k = 1f + intensity * Mathf.Sin(p * Mathf.PI * 2f) * (1f - p * 0.35f);
                target.localScale = new Vector3(baseScale.x * k, baseScale.y * (2f - k), baseScale.z);
                yield return null;
            }

            if (target != null) target.localScale = baseScale;
        }

        private IEnumerator ShakeBody(float duration, float intensity)
        {
            if (bodyRenderer == null) yield break;

            Transform target = bodyRenderer.transform;
            Vector3 basePos = target.localPosition;
            float t = 0f;
            while (t < duration && target != null)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / duration);
                float shake = Mathf.Sin(p * Mathf.PI * 18f) * intensity * (1f - p);
                target.localPosition = basePos + new Vector3(shake, 0f, 0f);
                yield return null;
            }

            if (target != null) target.localPosition = basePos;
        }

        private void SpawnFoodHearts(int count)
        {
            for (int i = 0; i < count; i++)
                StartCoroutine(SpawnReactionDot(GetHeartSprite(), heartColor, i, count, 1.2f));
        }

        private void LaunchBadFoodVfx(KitchenBadFoodReaction reaction)
        {
            switch (reaction)
            {
                case KitchenBadFoodReaction.SpicySmoke:
                    StartCoroutine(SpicyReactionRoutine());
                    break;
                case KitchenBadFoodReaction.SoapBubbles:
                    SpawnSoapBubblesVfx();
                    break;
                case KitchenBadFoodReaction.Puke:
                    SpawnSpitSplatterVfx();
                    break;
            }
        }

        private IEnumerator SpicyReactionRoutine()
        {
            StartCoroutine(SpicyHeadTintRoutine());
            for (int burst = 0; burst < 7; burst++)
            {
                StartCoroutine(SpawnEarSmokePuff(-1f, burst * 0.07f));
                StartCoroutine(SpawnEarSmokePuff(1f, burst * 0.07f));
            }

            yield return new WaitForSeconds(spicyTintDuration);
        }

        private IEnumerator SpicyHeadTintRoutine()
        {
            SpriteRenderer sr = headTintSprite != null ? headTintSprite : bodyRenderer as SpriteRenderer;
            if (sr == null) yield break;

            Color baseColor = sr.color;
            float t = 0f;
            const float fadeIn = 0.12f;
            while (t < fadeIn)
            {
                t += Time.deltaTime;
                sr.color = Color.Lerp(baseColor, spicyHeadTintColor, Mathf.Clamp01(t / fadeIn));
                yield return null;
            }

            float held = 0f;
            float holdTarget = Mathf.Max(0.05f, spicyTintDuration - fadeIn - 0.18f);
            while (held < holdTarget)
            {
                held += Time.deltaTime;
                yield return null;
            }

            t = 0f;
            const float fadeOut = 0.18f;
            Color peak = sr.color;
            while (t < fadeOut)
            {
                t += Time.deltaTime;
                sr.color = Color.Lerp(peak, baseColor, Mathf.Clamp01(t / fadeOut));
                yield return null;
            }

            sr.color = baseColor;
        }

        private IEnumerator SpawnEarSmokePuff(float xSign, float delay)
        {
            if (delay > 0f) yield return new WaitForSeconds(delay);
            if (bodyRenderer == null) yield break;

            Bounds wb = bodyRenderer.bounds;
            Vector3 start = wb.center;
            start.x += xSign * wb.extents.x * earSmokeOffsetExtents.x;
            start.y += wb.extents.y * earSmokeOffsetExtents.y;
            start.z = wb.center.z - 0.12f;

            Color smoke = new Color(0.62f, 0.62f, 0.62f, 0.78f);
            var go = new GameObject("EarSmoke");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = GetReactionDotSprite();
            sr.color = smoke;
            ApplySorting(sr, speechBubbleSortingOrderOffset - 8);
            go.transform.position = start;
            go.transform.localScale = Vector3.one * 0.16f;

            const float lifetime = 0.7f;
            float elapsed = 0f;
            while (elapsed < lifetime && go != null)
            {
                elapsed += Time.deltaTime;
                float p = elapsed / lifetime;
                go.transform.position = start + new Vector3(xSign * 0.1f * p, 0.42f * p, 0f);
                go.transform.localScale = Vector3.one * Mathf.Lerp(0.16f, 0.48f, p);
                sr.color = new Color(smoke.r, smoke.g, smoke.b, smoke.a * (1f - p));
                yield return null;
            }

            if (go != null) Destroy(go);
        }

        private void SpawnSoapBubblesVfx()
        {
            int n = Mathf.Clamp(soapBigBubbleCount, 3, 12);
            for (int i = 0; i < n; i++)
                StartCoroutine(SpawnBigFloatingSoapBubble(i));
        }

        private IEnumerator SpawnBigFloatingSoapBubble(int index)
        {
            if (bodyRenderer == null) yield break;

            float stagger = index * Random.Range(soapSpawnStaggerRange.x, soapSpawnStaggerRange.y);
            if (stagger > 0f) yield return new WaitForSeconds(stagger);

            Sprite sprite = PickShowerBubbleSprite(index * 31 + 17);
            if (sprite == null) sprite = GetReactionDotSprite();

            var go = new GameObject("SoapBubbleFloat");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = new Color(0.95f, 0.99f, 1f, 0.9f);
            ApplySorting(sr, speechBubbleSortingOrderOffset - 6);

            float flip = Mathf.Sign(transform.lossyScale.x);
            Vector3 mouth = GetMouthWorldPosition();
            Vector3 start = mouth;
            start.x += Random.Range(-soapBubbleMouthSpread, soapBubbleMouthSpread) * flip;
            start.y += Random.Range(-soapBubbleMouthSpread * 0.4f, soapBubbleMouthSpread * 0.65f);
            start.z = mouth.z - 0.05f;

            float seed = Random.Range(0f, 1000f);
            float baseScale = Random.Range(soapBubbleScaleRange.x, soapBubbleScaleRange.y);

            go.transform.position = start;
            go.transform.localScale = Vector3.one * baseScale;

            float duration = soapFloatLifetime;
            float t = 0f;
            float riseAccum = 0f;

            while (t < duration && go != null)
            {
                t += Time.deltaTime;
                riseAccum += soapRiseSpeed * Time.deltaTime;

                float n1 = Mathf.PerlinNoise(seed + t * soapWobbleNoiseSpeed, seed * 0.1f) - 0.5f;
                float n2 = Mathf.PerlinNoise(seed * 0.2f, seed + t * soapWobbleNoiseSpeed * 0.75f) - 0.5f;
                float s1 = Mathf.Sin(t * soapSineWobbleFreq + seed);
                float s2 = Mathf.Sin(t * soapSineWobbleFreq * 1.63f + seed * 1.27f) * 0.55f;

                Vector3 drift = new Vector3(
                    (n1 * 2f + s1 * 0.6f) * soapWobbleAmplitude * flip,
                    (n2 * 1.35f + s2 * 0.4f) * soapWobbleAmplitude,
                    0f);

                go.transform.position = start + Vector3.up * riseAccum + drift;

                float pulse = 1f + 0.07f * Mathf.Sin(t * 2.65f + seed);
                go.transform.localScale = Vector3.one * baseScale * pulse;

                const float fadeStartRatio = 0.8f;
                float u = t / duration;
                float alpha = u < fadeStartRatio
                    ? 0.9f
                    : Mathf.Lerp(0.9f, 0f, (u - fadeStartRatio) / (1f - fadeStartRatio));
                sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, alpha);

                yield return null;
            }

            if (go != null) Destroy(go);
        }

        private void SpawnSpitSplatterVfx()
        {
            for (int i = 0; i < spitParticleCount; i++)
                StartCoroutine(SpawnSpitParticle(i));
        }

        private IEnumerator SpawnSpitParticle(int index)
        {
            if (bodyRenderer == null) yield break;

            yield return new WaitForSeconds(index * 0.032f);

            float flip = Mathf.Sign(transform.lossyScale.x);
            Vector3 start = GetMouthWorldPosition();
            start.x += Random.Range(-0.05f, 0.05f);
            start.y += Random.Range(-0.05f, 0.05f);

            Color splat = new Color(0.42f, 0.74f, 0.2f, 0.9f);

            var go = new GameObject("SpitSplatter");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = GetReactionDotSprite();
            sr.color = splat;
            ApplySorting(sr, speechBubbleSortingOrderOffset - 7);
            go.transform.position = start;
            go.transform.localScale = Vector3.one * Random.Range(0.08f, 0.14f);

            Vector3 velocity = new Vector3(Random.Range(0.9f, 1.45f) * flip, Random.Range(-0.05f, 0.28f), 0f);
            const float lifetime = 0.55f;
            float t = 0f;
            Vector3 gravity = new Vector3(0f, -1.6f, 0f);

            while (t < lifetime && go != null)
            {
                t += Time.deltaTime;
                velocity += gravity * Time.deltaTime;
                go.transform.position += velocity * Time.deltaTime;
                float p = t / lifetime;
                sr.color = new Color(splat.r, splat.g, splat.b, splat.a * (1f - p));
                yield return null;
            }

            if (go != null) Destroy(go);
        }

        private IEnumerator SpawnReactionDot(Sprite sprite, Color color, int index, int count, float riseMultiplier)
        {
            if (bodyRenderer == null || sprite == null) yield break;

            yield return new WaitForSeconds(index * 0.045f);

            var go = new GameObject("FoodReactionParticle");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = color;
            ApplySorting(sr, speechBubbleSortingOrderOffset - 5);

            Bounds wb = bodyRenderer.bounds;
            float normalized = count <= 1 ? 0.5f : index / (count - 1f);
            float x = Mathf.Lerp(-wb.extents.x * 0.55f, wb.extents.x * 0.55f, normalized) + Random.Range(-0.12f, 0.12f);
            Vector3 start = new(wb.center.x + x, wb.center.y + wb.extents.y * 0.45f + Random.Range(-0.08f, 0.08f), wb.center.z - 0.2f);
            go.transform.position = start;
            go.transform.localScale = Vector3.one * Random.Range(0.12f, 0.2f);

            const float lifetime = 0.9f;
            float t = 0f;
            while (t < lifetime && go != null)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / lifetime);
                Vector3 pos = start;
                pos.y += Mathf.Lerp(0f, 0.75f * riseMultiplier, p);
                pos.x += Mathf.Sin((p + normalized) * Mathf.PI * 2f) * 0.12f;
                go.transform.position = pos;
                go.transform.localScale *= 1f + Time.deltaTime * 0.35f;
                sr.color = new Color(color.r, color.g, color.b, color.a * Mathf.SmoothStep(1f, 0f, p));
                yield return null;
            }

            if (go != null) Destroy(go);
        }

        private void ApplySorting(SpriteRenderer renderer, int orderOffset)
        {
            if (renderer == null || bodyRenderer == null) return;

            renderer.sortingLayerID = bodyRenderer.sortingLayerID;
            renderer.sortingOrder = bodyRenderer.sortingOrder + orderOffset;
        }

        // ── Hearts ───────────────────────────────────────────────

        private void TrySpawnHeart()
        {
            if (Time.time < _nextHeartTime) return;
            _nextHeartTime = Time.time + heartSpawnInterval;
            SpawnHeart();
        }

        private void SpawnHeart()
        {
            if (bodyRenderer == null) return;

            var go = new GameObject("PettingHeart");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite              = GetHeartSprite();
            sr.color               = heartColor;
            sr.sortingLayerID      = bodyRenderer.sortingLayerID;
            sr.sortingOrder        = bodyRenderer.sortingOrder + 10;

            Bounds wb = bodyRenderer.bounds;
            Vector3 pos = wb.center;
            pos.y += wb.extents.y + 0.2f;
            pos.x += Random.Range(-wb.extents.x * 0.4f, wb.extents.x * 0.4f);
            pos.z  = wb.center.z - 0.1f;
            go.transform.position   = pos;
            go.transform.localScale = new Vector3(heartScale.x, heartScale.y, 1f);

            StartCoroutine(AnimateHeart(go, sr, pos));
        }

        private IEnumerator AnimateHeart(GameObject go, SpriteRenderer sr, Vector3 startPos)
        {
            float t = 0f;
            float wobble = Random.Range(-0.4f, 0.4f);
            Color baseColor = sr.color;
            while (t < heartLifetime && go != null)
            {
                t += Time.deltaTime;
                float p = t / heartLifetime;

                Vector3 pos = startPos;
                pos.y += heartRiseSpeed * t;
                pos.x += wobble * Mathf.Sin(p * Mathf.PI * 2f);
                go.transform.position = pos;

                float s = 1f + 0.12f * Mathf.Sin(p * Mathf.PI * 3f);
                go.transform.localScale = new Vector3(heartScale.x * s, heartScale.y * s, 1f);

                Color c = baseColor;
                c.a = baseColor.a * Mathf.SmoothStep(1f, 0f, p);
                sr.color = c;

                yield return null;
            }
            if (go != null) Destroy(go);
        }

        // ── Procedural sprites ───────────────────────────────────

        private static Sprite GetHeartSprite()
        {
            if (_sHeartSprite != null) return _sHeartSprite;
            _sHeartSprite = CreateHeartSprite(96);
            return _sHeartSprite;
        }

        private static Sprite GetHappyFoodBubbleSprite()
        {
            return _sHappyFoodBubble ??= GetSpeechBubbleSprite("SpeechBubbles_Happy_02");
        }

        private static Sprite GetVeryHappyFoodBubbleSprite()
        {
            return _sVeryHappyFoodBubble ??= GetSpeechBubbleSprite("SpeechBubbles_Happy_03");
        }

        private static Sprite GetUnhappyFoodBubbleSprite()
        {
            return _sUnhappyFoodBubble ??= GetSpeechBubbleSprite("SpeechBubbles_Angry_01");
        }

        private static Sprite GetVeryUnhappyFoodBubbleSprite()
        {
            return _sVeryUnhappyFoodBubble ??= GetSpeechBubbleSprite("SpeechBubbles_Angry_03");
        }

        private static Sprite GetAngryFoodBubbleSprite(int angerLevel)
        {
            string spriteName = $"SpeechBubbles_Angry_{Mathf.Clamp(angerLevel, 1, 3):00}";
#if UNITY_EDITOR
            Object[] assets = UnityEditor.AssetDatabase.LoadAllAssetsAtPath("Assets/Art/Icons/SpeechBubbles.png");
            for (int i = 0; i < assets.Length; i++)
            {
                if (assets[i] is Sprite sprite && sprite.name == spriteName)
                    return sprite;
            }
#endif
            return angerLevel >= 3 ? GetVeryUnhappyFoodBubbleSprite() : GetUnhappyFoodBubbleSprite();
        }

        private static Sprite GetSpeechBubbleSprite(string spriteName)
        {
#if UNITY_EDITOR
            Object[] assets = UnityEditor.AssetDatabase.LoadAllAssetsAtPath("Assets/Art/Icons/SpeechBubbles.png");
            for (int i = 0; i < assets.Length; i++)
            {
                if (assets[i] is Sprite sprite && sprite.name == spriteName)
                    return sprite;
            }
#endif
            return null;
        }

        private static Sprite GetReactionDotSprite()
        {
            return _sReactionDotSprite ??= CreateCircleSprite(64);
        }

        private static Sprite CreateFoodBubbleSprite(Color32 accent, bool happy, bool intense)
        {
            const int width = 128;
            const int height = 96;
            var tex = new Texture2D(width, height, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
            var px = new Color32[width * height];
            for (int i = 0; i < px.Length; i++) px[i] = new Color32(255, 255, 255, 0);

            Color32 white = new(255, 255, 255, 255);
            FillEllipse(px, width, height, 64, 50, 48, 32, white);
            FillEllipse(px, width, height, 34, 26, 11, 10, white);
            FillEllipse(px, width, height, 22, 14, 6, 5, white);

            if (happy)
            {
                FillCircle(px, width, height, 50, 47, intense ? 11 : 9, accent);
                FillCircle(px, width, height, 78, 47, intense ? 11 : 9, accent);
                FillDiamond(px, width, height, 64, 62, intense ? 24 : 20, intense ? 24 : 20, accent);
                if (intense)
                {
                    FillCircle(px, width, height, 92, 30, 5, new Color32(255, 230, 80, 255));
                    FillDiamond(px, width, height, 39, 31, 7, 7, new Color32(255, 230, 80, 255));
                }
            }
            else
            {
                FillCircle(px, width, height, 47, 42, intense ? 6 : 5, accent);
                FillCircle(px, width, height, 81, 42, intense ? 6 : 5, accent);
                DrawLine(px, width, height, 49, 65, 79, 65, accent, intense ? 5 : 4);

                if (intense)
                {
                    DrawLine(px, width, height, 38, 30, 55, 36, accent, 4);
                    DrawLine(px, width, height, 90, 30, 73, 36, accent, 4);
                    FillCircle(px, width, height, 94, 57, 5, accent);
                }
            }

            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f);
        }

        private static Sprite CreateCircleSprite(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
            var px = new Color32[size * size];
            for (int i = 0; i < px.Length; i++) px[i] = new Color32(255, 255, 255, 0);
            FillCircle(px, size, size, size * 0.5f, size * 0.5f, size * 0.42f, new Color32(255, 255, 255, 255));
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        private static Sprite CreateHeartSprite(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                // Map pixel to (-1.4, 1.4) on x and (1.2, -1.6) on y for a nicely framed heart.
                float nx = ((x + 0.5f) / size * 2f - 1f) * 1.4f;
                float ny = (1f - (y + 0.5f) / size * 2f) * 1.4f - 0.2f;
                // Standard heart curve: (x^2 + y^2 - 1)^3 - x^2 * y^3 ≤ 0.
                float a = nx * nx + ny * ny - 1f;
                float h = a * a * a - nx * nx * ny * ny * ny;
                float aa;
                if (h <= 0f) aa = 1f;
                else if (h < 0.08f) aa = 1f - h / 0.08f;
                else aa = 0f;
                px[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(aa * 255f));
            }
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        private static void FillCircle(Color32[] px, int w, int h, float cx, float cy, float r, Color32 c)
        {
            FillEllipse(px, w, h, cx, cy, r, r, c);
        }

        private static void FillEllipse(Color32[] px, int w, int h, float cx, float cy, float rx, float ry, Color32 c)
        {
            for (int y = Mathf.Max(0, Mathf.FloorToInt(cy - ry)); y <= Mathf.Min(h - 1, Mathf.CeilToInt(cy + ry)); y++)
            for (int x = Mathf.Max(0, Mathf.FloorToInt(cx - rx)); x <= Mathf.Min(w - 1, Mathf.CeilToInt(cx + rx)); x++)
            {
                float nx = (x + 0.5f - cx) / rx;
                float ny = (y + 0.5f - cy) / ry;
                if (nx * nx + ny * ny <= 1f) Set(px, w, h, x, y, c);
            }
        }

        private static void FillDiamond(Color32[] px, int w, int h, float cx, float cy, float rw, float rh, Color32 c)
        {
            for (int y = Mathf.Max(0, Mathf.FloorToInt(cy - rh)); y <= Mathf.Min(h - 1, Mathf.CeilToInt(cy + rh)); y++)
            for (int x = Mathf.Max(0, Mathf.FloorToInt(cx - rw)); x <= Mathf.Min(w - 1, Mathf.CeilToInt(cx + rw)); x++)
            {
                float nx = Mathf.Abs(x + 0.5f - cx) / rw;
                float ny = Mathf.Abs(y + 0.5f - cy) / rh;
                if (nx + ny <= 1f) Set(px, w, h, x, y, c);
            }
        }

        private static void DrawLine(Color32[] px, int w, int h, int x0, int y0, int x1, int y1, Color32 c, int thickness)
        {
            int dx = Mathf.Abs(x1 - x0);
            int dy = Mathf.Abs(y1 - y0);
            int sx = x0 < x1 ? 1 : -1;
            int sy = y0 < y1 ? 1 : -1;
            int err = dx - dy;

            while (true)
            {
                for (int y = -thickness; y <= thickness; y++)
                for (int x = -thickness; x <= thickness; x++)
                    if (x * x + y * y <= thickness * thickness) Set(px, w, h, x0 + x, y0 + y, c);

                if (x0 == x1 && y0 == y1) break;
                int e2 = err * 2;
                if (e2 > -dy) { err -= dy; x0 += sx; }
                if (e2 < dx) { err += dx; y0 += sy; }
            }
        }

        private static void Set(Color32[] px, int w, int h, int x, int y, Color32 c)
        {
            if (x < 0 || x >= w || y < 0 || y >= h) return;
            px[y * w + x] = c;
        }

        // ── Editor gizmos ────────────────────────────────────────

        private void OnDrawGizmosSelected()
        {
            if (bodyRenderer == null) return;
            Bounds b = bodyRenderer.bounds;

            Vector3 headCenter = new(b.center.x, b.center.y + b.extents.y * 0.5f, b.center.z);
            Vector3 bellyCenter = new(b.center.x, b.center.y - b.extents.y * 0.5f, b.center.z);
            Vector3 halfSize = new(b.size.x, b.extents.y, 0.01f);

            Gizmos.color = new Color(1f, 0.9f, 0.2f, 0.7f);
            Gizmos.DrawWireCube(headCenter, halfSize);
            Gizmos.color = new Color(0.2f, 0.9f, 1f, 0.7f);
            Gizmos.DrawWireCube(bellyCenter, halfSize);

            if (bodyRenderer is not SpriteRenderer sr) return;

            Bounds lb = sr.localBounds;
            float yCheekBand = Mathf.Lerp(lb.min.y, lb.max.y, cheekBandMinNormalizedY);
            float xL = Mathf.Lerp(lb.min.x, lb.max.x, cheekLeftMaxNormalizedX);
            float xR = Mathf.Lerp(lb.min.x, lb.max.x, cheekRightMinNormalizedX);

            Gizmos.color = new Color(1f, 0.45f, 0.55f, 0.55f);
            DrawBodyLocalRect(sr, lb.min.x, yCheekBand, xL, lb.max.y);
            Gizmos.color = new Color(0.45f, 0.75f, 1f, 0.55f);
            DrawBodyLocalRect(sr, xR, yCheekBand, lb.max.x, lb.max.y);
        }

        private static void DrawBodyLocalRect(SpriteRenderer sr, float minX, float minY, float maxX, float maxY)
        {
            Vector3 a = sr.transform.TransformPoint(new Vector3(minX, minY, 0f));
            Vector3 b = sr.transform.TransformPoint(new Vector3(maxX, minY, 0f));
            Vector3 c = sr.transform.TransformPoint(new Vector3(maxX, maxY, 0f));
            Vector3 d = sr.transform.TransformPoint(new Vector3(minX, maxY, 0f));
            Gizmos.DrawLine(a, b);
            Gizmos.DrawLine(b, c);
            Gizmos.DrawLine(c, d);
            Gizmos.DrawLine(d, a);
        }
    }
}
