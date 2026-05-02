using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TamagoStitch
{
    public class UIManager : MonoBehaviour
    {
        [Header("Barres de stats (Image, Fill Horizontal)")]
        [SerializeField] private Image hungerFill;
        [SerializeField] private Image happinessFill;
        [SerializeField] private Image energyFill;
        [SerializeField] private Image cleanlinessFill;

        [Header("Texte d'état")]
        [SerializeField] private TextMeshProUGUI statusLabel;

        [Header("Thought bubble")]
        [SerializeField] private Transform needBubbleTarget;
        [SerializeField] private Vector3   needBubbleWorldOffset = new(0.5f, 0.35f, 0f);
        [SerializeField] private Vector2   needBubbleSize        = new(136f, 106f);
        [SerializeField] private Sprite thoughtBubbleSprite;
        [SerializeField] private Sprite showerBubbleSprite;
        [SerializeField] private Sprite sadBubbleSprite;
        [SerializeField] private Sprite sadBubbleSpriteAlt;
        [SerializeField] private Sprite angryBubbleSprite;
        [SerializeField] private Sprite[] wantedRecipeIcons;

        [Header("Kitchen delivery")]
        [SerializeField] private Sprite[] cakeDeliverySprites;
        [SerializeField] private Vector2 deliveredCakeSize = new(118f, 118f);
        [SerializeField] private Vector2 deliveredCakeTargetOffset = new(0f, 0.1f);
        [SerializeField] private float deliveredCakeDuration = 0.9f;

        [Header("Boutons")]
        [SerializeField] private Button          feedButton;
        [SerializeField] private Button          playButton;
        [SerializeField] private Button          sleepButton;
        [SerializeField] private TextMeshProUGUI sleepButtonLabel;
        [SerializeField] private Button          bathButton;

        [Header("Scene flow")]
        [SerializeField] private string gameRoomSceneName = "GameRoom";
        [SerializeField] private string kitchenSceneName = "KitchenScene";
        [SerializeField] private string showerSceneName  = "ShowerScene";

        private TamagotchiManager _mgr;
        private RectTransform _needBubble;
        private Image _needBubbleImage;
        private Image _needIcon;
        private Renderer _needBubbleRenderer;
        private Camera _mainCamera;
        private bool _pendingCookedFoodConsumed;
        private Coroutine _deliveryRoutine;
        private FluffPetting _fluffFeedback;

        private enum NeedType { Hunger, Energy, Cleanliness, Happiness }

        private void Start()
        {
            _mgr = TamagotchiManager.Instance;

            _mgr.OnStatsChanged.AddListener(UpdateBars);
            _mgr.OnStateChanged.AddListener(UpdateStatus);

            // Nourrir → charge la scène cuisine
            feedButton .onClick.AddListener(EnterKitchenScene);
            playButton .onClick.AddListener(EnterGameRoomScene);
            sleepButton.onClick.AddListener(_mgr.ToggleSleep);
            bathButton .onClick.AddListener(EnterShowerScene);

            EnsureNeedBubble();
            UpdateBars(_mgr.Hunger, _mgr.Happiness, _mgr.Energy, _mgr.Cleanliness);
            UpdateStatus(_mgr.CurrentState);
        }

        private void LateUpdate()
        {
            TryStartPendingCookedFoodDelivery();

            if (_needBubble != null && ShouldHideNeedBubble())
            {
                _needBubble.gameObject.SetActive(false);
                return;
            }

            if (_mgr != null) UpdateNeedBubbleIcon();
            UpdateNeedBubblePosition();
        }

        private void EnterGameRoomScene()
        {
            if (_mgr.IsSleeping || _mgr.IsInAction) return;
            _mgr.SaveGame();
            SceneManager.LoadScene(gameRoomSceneName);
        }

        private void EnterKitchenScene()
        {
            if (_mgr.IsSleeping) return;
            _mgr.SaveGame();
            SceneManager.LoadScene(kitchenSceneName);
        }

        private void EnterShowerScene()
        {
            if (_mgr.IsSleeping) return;
            _mgr.SaveGame();
            SceneManager.LoadScene(showerSceneName);
        }

        // ─────────────────────────────────────────────────────────

        private void UpdateBars(float hunger, float happiness, float energy, float cleanliness)
        {
            if (hungerFill)       hungerFill.fillAmount       = hunger       / 100f;
            if (happinessFill)    happinessFill.fillAmount    = happiness    / 100f;
            if (energyFill)       energyFill.fillAmount       = energy       / 100f;
            if (cleanlinessFill)  cleanlinessFill.fillAmount  = cleanliness  / 100f;
        }

        private void UpdateStatus(TamagotchiManager.StitchState state)
        {
            if (statusLabel)
            {
                statusLabel.text = string.Empty;
                statusLabel.gameObject.SetActive(false);
            }

            UpdateNeedBubbleIcon();

            if (sleepButtonLabel)
                sleepButtonLabel.text = _mgr.IsSleeping ? "Reveiller" : "Dodo";

            bool canAct = !_mgr.IsSleeping;
            if (feedButton)  feedButton.interactable  = canAct;
            if (playButton)  playButton.interactable  = canAct;
            if (bathButton)  bathButton.interactable  = canAct;
        }

        private void EnsureNeedBubble()
        {
            if (_needBubble != null) return;

            Canvas canvas = statusLabel ? statusLabel.canvas : FindFirstObjectByType<Canvas>();
            if (canvas == null) return;

            if (needBubbleTarget == null)
            {
                GameObject fluff = GameObject.Find("Fluff");
                if (fluff != null) needBubbleTarget = fluff.transform;
                else
                {
                    FluffPetting fluffPetting = FindFirstObjectByType<FluffPetting>(FindObjectsInactive.Include);
                    if (fluffPetting != null) needBubbleTarget = fluffPetting.transform;
                }
            }

            if (_fluffFeedback == null)
                _fluffFeedback = FindFirstObjectByType<FluffPetting>(FindObjectsInactive.Include);

            if (needBubbleTarget != null)
                _needBubbleRenderer = needBubbleTarget.GetComponentInChildren<Renderer>();

            _mainCamera = Camera.main;

            var bubbleGO = new GameObject("NeedThoughtBubble", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            bubbleGO.transform.SetParent(canvas.rootCanvas.transform, false);
            bubbleGO.transform.SetAsLastSibling();

            _needBubble = bubbleGO.GetComponent<RectTransform>();
            _needBubble.anchorMin = _needBubble.anchorMax = new Vector2(0.5f, 0.5f);
            _needBubble.pivot = new Vector2(0.5f, 0.5f);
            _needBubble.sizeDelta = GetNeedBubbleSize();

            _needBubbleImage = bubbleGO.GetComponent<Image>();
            _needBubbleImage.sprite = GetDefaultSpeechBubbleSprite();
            _needBubbleImage.color = new Color(1f, 1f, 1f, 0.94f);
            _needBubbleImage.raycastTarget = false;

            var iconGO = new GameObject("Icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            iconGO.transform.SetParent(_needBubble, false);
            RectTransform iconRect = iconGO.GetComponent<RectTransform>();
            iconRect.anchorMin = iconRect.anchorMax = new Vector2(0.5f, 0.55f);
            iconRect.pivot = new Vector2(0.5f, 0.5f);
            iconRect.sizeDelta = new Vector2(74f, 74f);

            _needIcon = iconGO.GetComponent<Image>();
            _needIcon.preserveAspect = true;
            _needIcon.raycastTarget = false;

            _needBubble.gameObject.SetActive(false);
        }

        private void UpdateNeedBubbleIcon()
        {
            EnsureNeedBubble();
            if (_needBubble == null || _needBubbleImage == null || _needIcon == null) return;

            Sprite bubble = GetDefaultSpeechBubbleSprite();
            Sprite icon = null;
            bool showIcon = true;
            NeedType currentNeed = GetCurrentNeed();

            switch (currentNeed)
            {
                case NeedType.Hunger:
                    _mgr.RequestWantedRecipe();
                    bubble = GetSpeechBubbleSprite("SpeechBubbles_Thinking") ?? thoughtBubbleSprite ?? GetDefaultSpeechBubbleSprite();
                    icon = GetWantedRecipeIcon();
                    if (icon == null) icon = KitchenRecipeSprites.Get(_mgr.WantedRecipe) ?? RecipeBubbleSprites.Get(_mgr.WantedRecipe);
                    break;

                case NeedType.Energy:
                    bubble = GetSpeechBubbleSprite("SpeechBubbles_01") ?? GetDefaultSpeechBubbleSprite();
                    icon = NeedBubbleSprites.Sleep;
                    break;

                case NeedType.Cleanliness:
                    bubble = GetShowerBubbleSprite();
                    icon = bubble == GetDefaultSpeechBubbleSprite() ? NeedBubbleSprites.Shower : null;
                    showIcon = icon != null;
                    break;

                case NeedType.Happiness:
                    bubble = GetSadBubbleSprite(_mgr.Happiness);
                    icon = bubble == GetDefaultSpeechBubbleSprite() ? NeedBubbleSprites.Heart : null;
                    showIcon = icon != null;
                    break;
            }

            _needBubbleImage.sprite = bubble;
            _needBubble.sizeDelta = GetNeedBubbleSize();
            _needIcon.sprite = icon;
            _needIcon.color = Color.white;
            _needIcon.gameObject.SetActive(showIcon && icon != null);
            _needBubble.gameObject.SetActive(true);
            _needBubble.SetAsLastSibling();
        }

        private bool ShouldHideNeedBubble()
        {
            if (_deliveryRoutine != null) return true;
            if (_mgr != null && (_mgr.IsSleeping || _mgr.IsInAction)) return true;

            if (_fluffFeedback == null)
                _fluffFeedback = FindFirstObjectByType<FluffPetting>(FindObjectsInactive.Include);

            return _fluffFeedback != null && _fluffFeedback.IsShowingTemporaryFeedback;
        }

        private NeedType GetCurrentNeed()
        {
            float hunger = _mgr.Hunger;
            float energy = _mgr.Energy;
            float cleanliness = _mgr.Cleanliness;
            float happiness = _mgr.Happiness;

            if (hunger <= energy && hunger <= cleanliness && hunger <= happiness) return NeedType.Hunger;
            if (energy <= cleanliness && energy <= happiness) return NeedType.Energy;
            if (cleanliness <= happiness) return NeedType.Cleanliness;
            return NeedType.Happiness;
        }

        private Sprite GetShowerBubbleSprite()
        {
            return GetSpeechBubbleSprite("SpeechBubbles_Shower") ?? showerBubbleSprite ?? GetDefaultSpeechBubbleSprite();
        }

        private Sprite GetSadBubbleSprite(float happiness)
        {
            string spriteName = happiness < 50f ? "SpeechBubbles_Sad_02" : "SpeechBubbles_Sad_01";
            Sprite configured = happiness < 50f ? sadBubbleSpriteAlt : sadBubbleSprite;
            return GetSpeechBubbleSprite(spriteName) ?? configured ?? GetDefaultSpeechBubbleSprite();
        }

        private static Sprite GetDefaultSpeechBubbleSprite()
        {
            return GetSpeechBubbleSprite("SpeechBubbles_Thinking")
                   ?? GetSpeechBubbleSprite("SpeechBubbles_01")
                   ?? GetSpeechBubbleSprite("SpeechBubbles_02");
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

        private Sprite GetWantedRecipeIcon()
        {
            if (_mgr == null) return null;

            _mgr.RequestWantedRecipe();
            if (!_mgr.HasWantedRecipe) return null;

            KitchenRecipe[] recipes = KitchenCatalog.Recipes;
            for (int i = 0; wantedRecipeIcons != null && i < recipes.Length && i < wantedRecipeIcons.Length; i++)
            {
                if (recipes[i].Type == _mgr.WantedRecipe && wantedRecipeIcons != null && i < wantedRecipeIcons.Length && wantedRecipeIcons[i] != null)
                    return wantedRecipeIcons[i];
            }

            return KitchenRecipeSprites.Get(_mgr.WantedRecipe) ?? RecipeBubbleSprites.Get(_mgr.WantedRecipe);
        }

        private void TryStartPendingCookedFoodDelivery()
        {
            if (_pendingCookedFoodConsumed || _deliveryRoutine != null || _mgr == null) return;
            if (!_mgr.HasPendingCookedFood) return;
            if (!_mgr.TryConsumePendingCookedFood(out KitchenCookResult cookedFood, out bool wasWantedRecipe)) return;

            _pendingCookedFoodConsumed = true;
            _deliveryRoutine = StartCoroutine(DeliverCookedFood(cookedFood, wasWantedRecipe));
        }

        private IEnumerator DeliverCookedFood(KitchenCookResult result, bool wasWantedRecipe)
        {
            yield return new WaitForEndOfFrame();

            Sprite cakeSprite = GetCookedFoodSprite(result);
            Camera cam = _mainCamera != null ? _mainCamera : Camera.main;
            Transform target = needBubbleTarget != null ? needBubbleTarget : GameObject.Find("Fluff")?.transform;
            Renderer targetRenderer = target != null ? target.GetComponentInChildren<Renderer>() : null;

            if (cakeSprite == null || cam == null || target == null)
            {
                PlayFoodReaction(result, wasWantedRecipe);
                _deliveryRoutine = null;
                yield break;
            }

            Bounds targetBounds = targetRenderer != null
                ? targetRenderer.bounds
                : new Bounds(target.position, Vector3.one);

            float depth = Mathf.Abs(cam.transform.position.z - targetBounds.center.z);
            Vector3 start = cam.ViewportToWorldPoint(new Vector3(-0.18f, 0.72f, depth));
            Vector3 end = targetBounds.center + new Vector3(deliveredCakeTargetOffset.x, deliveredCakeTargetOffset.y, 0f);
            start.z = end.z - 0.25f;
            end.z -= 0.25f;
            Vector3 control = (start + end) * 0.5f + Vector3.up * Mathf.Max(1.2f, targetBounds.size.y * 0.8f);

            var cakeGO = new GameObject("DeliveredCake");
            var cakeRenderer = cakeGO.AddComponent<SpriteRenderer>();
            cakeRenderer.sprite = cakeSprite;
            cakeRenderer.color = Color.white;
            if (targetRenderer != null)
            {
                cakeRenderer.sortingLayerID = targetRenderer.sortingLayerID;
                cakeRenderer.sortingOrder = targetRenderer.sortingOrder + 90;
            }
            else
            {
                cakeRenderer.sortingOrder = 500;
            }

            float spriteSize = cakeSprite.bounds.size.x > 0f ? Mathf.Max(cakeSprite.bounds.size.x, cakeSprite.bounds.size.y) : 1f;
            float endWorldSize = Mathf.Max(0.35f, targetBounds.size.y * 0.32f);
            float endScale = endWorldSize / spriteSize;
            float startScale = endScale * 5.2f;
            cakeGO.transform.position = start;
            cakeGO.transform.localScale = Vector3.one * startScale;

            float duration = Mathf.Max(0.1f, deliveredCakeDuration);
            float t = 0f;
            while (t < duration && cakeGO != null)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / duration);
                float eased = Mathf.SmoothStep(0f, 1f, p);
                cakeGO.transform.position = QuadraticBezier(start, control, end, eased);
                cakeGO.transform.localScale = Vector3.one * Mathf.Lerp(startScale, endScale, eased);
                cakeGO.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(-35f, 25f, Mathf.Sin(p * Mathf.PI)));
                yield return null;
            }

            if (cakeGO != null) Destroy(cakeGO);
            PlayFoodReaction(result, wasWantedRecipe);
            _deliveryRoutine = null;
        }

        private Sprite GetCookedFoodSprite(KitchenCookResult result)
        {
            Sprite sprite = GetRecipeSprite(result.MatchedRecipe, cakeDeliverySprites);
            if (sprite != null) return sprite;

            sprite = GetRecipeSprite(result.MatchedRecipe, wantedRecipeIcons);
            if (sprite != null) return sprite;

            KitchenRecipe[] recipes = KitchenCatalog.Recipes;
            for (int i = 0; i < recipes.Length; i++)
            {
                if (recipes[i].CakeSpriteName != result.CakeSpriteName) continue;

                if (cakeDeliverySprites != null && i < cakeDeliverySprites.Length && cakeDeliverySprites[i] != null)
                    return cakeDeliverySprites[i];
                if (wantedRecipeIcons != null && i < wantedRecipeIcons.Length && wantedRecipeIcons[i] != null)
                    return wantedRecipeIcons[i];
            }

            return KitchenRecipeSprites.Get(result.MatchedRecipe) ?? RecipeBubbleSprites.Get(result.MatchedRecipe);
        }

        private static Sprite GetRecipeSprite(RecipeType recipeType, Sprite[] sprites)
        {
            if (sprites == null) return null;

            KitchenRecipe[] recipes = KitchenCatalog.Recipes;
            for (int i = 0; i < recipes.Length && i < sprites.Length; i++)
            {
                if (recipes[i].Type == recipeType) return sprites[i];
            }

            return null;
        }

        private static Vector3 QuadraticBezier(Vector3 a, Vector3 b, Vector3 c, float t)
        {
            float u = 1f - t;
            return u * u * a + 2f * u * t * b + t * t * c;
        }

        private static void PlayFoodReaction(KitchenCookResult result, bool wasWantedRecipe)
        {
            FluffPetting fluff = FindFirstObjectByType<FluffPetting>(FindObjectsInactive.Include);
            if (fluff != null) fluff.PlayFoodReaction(result, wasWantedRecipe);
        }

        private void UpdateNeedBubblePosition()
        {
            if (_needBubble == null || !_needBubble.gameObject.activeSelf) return;

            Canvas canvas = _needBubble.GetComponentInParent<Canvas>();
            if (canvas == null) return;

            Vector3 screenPos;
            if (needBubbleTarget != null)
            {
                Camera cam = _mainCamera ? _mainCamera : Camera.main;
                Vector3 bubbleOffset = GetNeedBubbleOffset();
                Vector3 worldPos = needBubbleTarget.position + bubbleOffset;
                if (_needBubbleRenderer != null)
                    worldPos = _needBubbleRenderer.bounds.center + new Vector3(
                        bubbleOffset.x,
                        _needBubbleRenderer.bounds.extents.y + bubbleOffset.y,
                        bubbleOffset.z);

                screenPos = RectTransformUtility.WorldToScreenPoint(cam, worldPos);
            }
            else if (statusLabel != null)
            {
                screenPos = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, statusLabel.rectTransform.position);
            }
            else
            {
                return;
            }

            RectTransform canvasRect = canvas.transform as RectTransform;
            Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            if (canvasRect != null && RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPos, uiCamera, out Vector2 localPoint))
                _needBubble.anchoredPosition = localPoint;
        }

        private Vector3 GetNeedBubbleOffset()
        {
            if (_mgr != null)
            {
                switch (GetCurrentNeed())
                {
                    case NeedType.Hunger:
                        return new Vector3(-Mathf.Max(2.2f, Mathf.Abs(needBubbleWorldOffset.x) * 2.2f), needBubbleWorldOffset.y + 1.45f, needBubbleWorldOffset.z);
                    case NeedType.Energy:
                        return new Vector3(Mathf.Max(1.15f, Mathf.Abs(needBubbleWorldOffset.x)), needBubbleWorldOffset.y + 1.75f, needBubbleWorldOffset.z);
                    case NeedType.Happiness:
                        return new Vector3(Mathf.Max(1.8f, Mathf.Abs(needBubbleWorldOffset.x) * 1.6f), needBubbleWorldOffset.y + 1.25f, needBubbleWorldOffset.z);
                    case NeedType.Cleanliness:
                        return new Vector3(Mathf.Max(1.35f, Mathf.Abs(needBubbleWorldOffset.x) * 1.25f), needBubbleWorldOffset.y + 1.15f, needBubbleWorldOffset.z);
                }
            }

            return new Vector3(
                Mathf.Max(1.15f, Mathf.Abs(needBubbleWorldOffset.x)),
                needBubbleWorldOffset.y + 1.15f,
                needBubbleWorldOffset.z);
        }

        private Vector2 GetNeedBubbleSize()
        {
            return new Vector2(Mathf.Max(136f, needBubbleSize.x), Mathf.Max(106f, needBubbleSize.y));
        }

        private static class RecipeBubbleSprites
        {
            private static readonly Dictionary<RecipeType, Sprite> Cache = new();

            public static Sprite Get(RecipeType recipeType)
            {
                if (Cache.TryGetValue(recipeType, out Sprite sprite)) return sprite;

                Color32 main = recipeType switch
                {
                    RecipeType.Cookies => new Color32(194, 130, 70, 255),
                    RecipeType.Brownie => new Color32(95, 50, 30, 255),
                    RecipeType.GateauFraises => new Color32(255, 120, 150, 255),
                    RecipeType.Macarons => new Color32(130, 210, 245, 255),
                    RecipeType.TarteFruitsRouges => new Color32(210, 50, 85, 255),
                    RecipeType.DonutMiel => new Color32(235, 175, 70, 255),
                    RecipeType.EclairChocolat => new Color32(120, 70, 35, 255),
                    RecipeType.GateauChocolat => new Color32(85, 45, 25, 255),
                    RecipeType.TarteCitron => new Color32(245, 220, 75, 255),
                    RecipeType.QuicheFromage => new Color32(240, 200, 90, 255),
                    RecipeType.TarteTomate => new Color32(220, 75, 50, 255),
                    RecipeType.SoupeLegumes => new Color32(230, 120, 55, 255),
                    _ => new Color32(105, 95, 90, 255)
                };

                Color32 accent = recipeType switch
                {
                    RecipeType.GateauFraises or RecipeType.TarteFruitsRouges => new Color32(255, 230, 235, 255),
                    RecipeType.TarteCitron or RecipeType.QuicheFromage or RecipeType.DonutMiel => new Color32(255, 245, 170, 255),
                    RecipeType.SoupeLegumes or RecipeType.TarteTomate => new Color32(120, 210, 90, 255),
                    _ => new Color32(255, 245, 225, 255)
                };

                sprite = CreateCakeSprite(main, accent);
                Cache[recipeType] = sprite;
                return sprite;
            }

            private static Sprite CreateCakeSprite(Color32 main, Color32 accent)
            {
                const int size = 96;
                var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
                var px = new Color32[size * size];
                for (int i = 0; i < px.Length; i++) px[i] = new Color32(255, 255, 255, 0);

                FillEllipse(px, size, size, 48, 67, 34, 13, new Color32(245, 245, 250, 255));
                FillRect(px, size, size, 25, 36, 46, 27, main);
                FillEllipse(px, size, size, 48, 36, 23, 10, accent);
                FillEllipse(px, size, size, 48, 63, 23, 10, main);
                FillCircle(px, size, size, 37, 31, 4, new Color32(255, 110, 120, 255));
                FillCircle(px, size, size, 58, 30, 4, new Color32(255, 110, 120, 255));
                FillRect(px, size, size, 34, 46, 28, 5, accent);

                tex.SetPixels32(px);
                tex.Apply();
                return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
            }

            private static void FillRect(Color32[] px, int w, int h, int x, int y, int rw, int rh, Color32 c)
            {
                for (int py = y; py < y + rh; py++)
                for (int pxX = x; pxX < x + rw; pxX++)
                    Set(px, w, h, pxX, py, c);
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

            private static void Set(Color32[] px, int w, int h, int x, int y, Color32 c)
            {
                if (x < 0 || x >= w || y < 0 || y >= h) return;
                px[y * w + x] = c;
            }
        }

        private static class NeedBubbleSprites
        {
            private static Sprite _bubble;
            private static Sprite _food;
            private static Sprite _shower;
            private static Sprite _sleep;
            private static Sprite _heart;

            public static Sprite Bubble => _bubble ??= CreateBubbleSprite(128, 96);
            public static Sprite Food   => _food   ??= CreateIconSprite(DrawFood);
            public static Sprite Shower => _shower ??= CreateIconSprite(DrawShower);
            public static Sprite Sleep  => _sleep  ??= CreateIconSprite(DrawSleep);
            public static Sprite Heart  => _heart  ??= CreateIconSprite(DrawHeart);

            private static Sprite CreateBubbleSprite(int width, int height)
            {
                var tex = new Texture2D(width, height, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
                var px = new Color32[width * height];
                Color32 clear = new(255, 255, 255, 0);
                Color32 fill = new(255, 255, 255, 255);

                for (int i = 0; i < px.Length; i++) px[i] = clear;
                FillEllipse(px, width, height, width * 0.5f, height * 0.52f, width * 0.42f, height * 0.34f, fill);
                FillEllipse(px, width, height, width * 0.22f, height * 0.26f, width * 0.09f, height * 0.09f, fill);
                FillEllipse(px, width, height, width * 0.12f, height * 0.12f, width * 0.045f, height * 0.045f, fill);

                tex.SetPixels32(px);
                tex.Apply();
                return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f);
            }

            private static Sprite CreateIconSprite(System.Action<Color32[], int, int> draw)
            {
                const int size = 96;
                var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
                var px = new Color32[size * size];
                for (int i = 0; i < px.Length; i++) px[i] = new Color32(255, 255, 255, 0);
                draw(px, size, size);
                tex.SetPixels32(px);
                tex.Apply();
                return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
            }

            private static void DrawFood(Color32[] px, int w, int h)
            {
                Color32 plate = new(245, 248, 255, 255);
                Color32 rim = new(85, 150, 220, 255);
                Color32 topping = new(255, 120, 110, 255);
                FillEllipse(px, w, h, 48, 52, 34, 20, rim);
                FillEllipse(px, w, h, 48, 52, 27, 14, plate);
                FillEllipse(px, w, h, 48, 52, 14, 10, topping);
                FillCircle(px, w, h, 42, 47, 4, new Color32(255, 220, 90, 255));
                FillCircle(px, w, h, 54, 57, 4, new Color32(120, 200, 120, 255));
            }

            private static void DrawShower(Color32[] px, int w, int h)
            {
                Color32 blue = new(85, 170, 245, 255);
                Color32 dark = new(55, 90, 140, 255);
                FillRect(px, w, h, 30, 22, 10, 38, dark);
                FillEllipse(px, w, h, 50, 28, 20, 11, dark);
                for (int i = 0; i < 5; i++)
                    FillCircle(px, w, h, 31 + i * 9, 55 + (i % 2) * 8, 4, blue);
            }

            private static void DrawSleep(Color32[] px, int w, int h)
            {
                Color32 moon = new(255, 230, 110, 255);
                FillCircle(px, w, h, 46, 46, 28, moon);
                FillCircle(px, w, h, 58, 38, 26, new Color32(255, 255, 255, 0));
                FillCircle(px, w, h, 65, 25, 4, new Color32(120, 160, 255, 255));
                FillCircle(px, w, h, 70, 42, 3, new Color32(120, 160, 255, 255));
            }

            private static void DrawHeart(Color32[] px, int w, int h)
            {
                Color32 pink = new(255, 90, 145, 255);
                FillCircle(px, w, h, 38, 38, 17, pink);
                FillCircle(px, w, h, 58, 38, 17, pink);
                FillDiamond(px, w, h, 48, 56, 26, 28, pink);
            }

            private static void FillRect(Color32[] px, int w, int h, int x, int y, int rw, int rh, Color32 c)
            {
                for (int py = y; py < y + rh; py++)
                for (int pxX = x; pxX < x + rw; pxX++)
                    Set(px, w, h, pxX, py, c);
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

            private static void Set(Color32[] px, int w, int h, int x, int y, Color32 c)
            {
                if (x < 0 || x >= w || y < 0 || y >= h) return;
                px[y * w + x] = c;
            }
        }
    }
}
