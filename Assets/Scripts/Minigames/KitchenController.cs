using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TamagoStitch
{
    public class KitchenController : MonoBehaviour
    {
        private enum Phase { Cooking, Stirring, Decorating, Done }

        // ── Ingredient / Recipe data ────────────────────────────────

        private static readonly KitchenIngredientInfo[] Ingredients = KitchenCatalog.Ingredients;
        private static readonly KitchenRecipe[] Recipes = KitchenCatalog.Recipes;
        private static readonly KitchenDecorationInfo[] Decorations = KitchenCatalog.Decorations;

        // ── Scene references (resolved in Start) ────────────────────

        private Camera           _cam;
        private GameObject       _bol;
        private SpriteRenderer   _bolSR;
        private Button           _bolButton;
        private Sprite           _originalBolSprite;

        private readonly List<Button>         _ingredientButtons   = new();
        private readonly List<SpriteRenderer> _ingredientSRs       = new();
        private readonly List<Color>          _ingredientOrigColor = new();
        private readonly List<Vector3>        _ingredientOrigScale = new();
        private Vector3                       _bolOrigScale        = Vector3.one;
        private Vector3                       _bolOrigPosition     = Vector3.zero;
        private string                        _bolOrigSortingLayer = "Default";
        private int                           _bolOrigSortingOrder;

        private Button           _recipeBookButton;
        private Button           _readyButton;
        private Button           _giveButton;
        private TextMeshProUGUI  _instructionLabel;

        private GameObject       _bookPanel;
        private Button           _bookBackgroundButton;
        private Button           _bookCloseButton;
        private TextMeshProUGUI  _bookRecipeName;
        private Image            _bookCakeImage;
        private RectTransform    _bookStepsContent;
        private Button           _prevPageButton;
        private Button           _nextPageButton;

        private Canvas        _uiCanvas;
        private RectTransform _canvasRT;
        private RectTransform _decoPanel;     // built lazily for decoration phase

        // ── Sprite library ──────────────────────────────────────────

        private readonly Dictionary<string, Sprite> _sceneSprites = new();
        private Sprite _circleSprite;

        // ── Runtime state ───────────────────────────────────────────

        private Phase _phase;
        private int   _viewedRecipeIdx;
        private int   _selectedIngredient = -1;
        private int   _selectedDecoration = -1;

        private readonly Dictionary<Ingredient, int> _addedTotal = new();
        private readonly List<Ingredient> _ingredientSequence = new();
        private KitchenCookResult _cookResult;
        private bool _hasCookResult;

        private float   _stirProgress;
        private Vector2 _lastPointerPos;
        private float   _stirTotalDist;
        private bool    _isStirring;
        private float   _bowlAngle;

        private GameObject              _whiskGO;
        private readonly List<GameObject> _stepRows       = new();
        private readonly List<GameObject> _decoButtons    = new();
        private readonly List<Image>      _decoBtnImages  = new();
        private readonly List<GameObject> _decoOnCake     = new();

        private const float StirDuration       = 3.5f;
        private const float StirDistPerSecond  = 300f;

        private static readonly Color SelectedTint = new(1f, 1f, 0.55f);
        private static readonly Color SelectedBorder = new(1f, 1f, 0f);

        // ─────────────────────────────────────────────────────────────

        private void Start()
        {
            _cam          = Camera.main;
            _circleSprite = CreateCircle();
            CollectSceneSprites();
            ResolveSceneRefs();
            HookButtonEvents();
            BeginCooking();
        }

        private void Update()
        {
            if (_phase == Phase.Stirring)
                UpdateStirring();
        }

        // ── Scene wiring ────────────────────────────────────────────

        private void CollectSceneSprites()
        {
            // Scan every SpriteRenderer in the loaded scene, including inactive ones (CakeSprites
            // is held inactive on purpose). Indexing by lowercased GameObject name.
            var scene = gameObject.scene;
            foreach (var root in scene.GetRootGameObjects())
            {
                var srs = root.GetComponentsInChildren<SpriteRenderer>(includeInactive: true);
                foreach (var sr in srs)
                {
                    if (sr == null || sr.sprite == null) continue;
                    var key = sr.gameObject.name.ToLower();
                    // Don't overwrite if multiple GameObjects share a name — first wins
                    if (!_sceneSprites.ContainsKey(key))
                        _sceneSprites[key] = sr.sprite;
                }
            }
        }

        private void ResolveSceneRefs()
        {
            // Bol
            _bol       = GameObject.Find("Bol");
            _bolSR     = _bol.GetComponent<SpriteRenderer>();
            _bolButton = _bol.GetComponent<Button>();
            _originalBolSprite = _bolSR.sprite;
            _bolOrigScale       = _bol.transform.localScale;
            _bolOrigPosition    = _bol.transform.position;
            _bolOrigSortingLayer = _bolSR.sortingLayerName;
            _bolOrigSortingOrder = _bolSR.sortingOrder;

            // Ingredient buttons (one per Ingredients child, ordered by Ingredients[] above)
            var ingRoot = GameObject.Find("Ingredients");
            for (int i = 0; i < Ingredients.Length; i++)
            {
                var child = ingRoot.transform.Find(Ingredients[i].SpriteName);
                Button   btn = child != null ? child.GetComponent<Button>() : null;
                SpriteRenderer sr = child != null ? child.GetComponent<SpriteRenderer>() : null;
                _ingredientButtons.Add(btn);
                _ingredientSRs    .Add(sr);
                _ingredientOrigColor.Add(sr != null ? sr.color : Color.white);
                _ingredientOrigScale.Add(child != null ? child.localScale : Vector3.one);
            }

            // UI Overlay
            var overlayGO = GameObject.Find("UIOverlay");
            _uiCanvas = overlayGO.GetComponent<Canvas>();
            _canvasRT = overlayGO.GetComponent<RectTransform>();

            _recipeBookButton = overlayGO.transform.Find("RecipeBookButton").GetComponent<Button>();
            _readyButton      = overlayGO.transform.Find("ReadyButton")     .GetComponent<Button>();
            _giveButton       = overlayGO.transform.Find("GiveButton")      .GetComponent<Button>();
            _instructionLabel = overlayGO.transform.Find("InstructionLabel").GetComponent<TextMeshProUGUI>();

            _bookPanel        = overlayGO.transform.Find("BookPanel").gameObject;
            Transform bookSection = _bookPanel.transform.Find("BookSection") ?? _bookPanel.transform;
            Transform selectionSection = _bookPanel.transform.Find("SelectionSection") ?? _bookPanel.transform;
            Transform bookBackground = _bookPanel.transform.Find("BookBackground") ?? _bookPanel.transform.Find("BookBackgorund");

            _bookCloseButton  = _bookPanel.transform.Find("BookCloseButton")?.GetComponent<Button>();
            _bookRecipeName   = bookSection.Find("LeftPage/RecipeName").GetComponent<TextMeshProUGUI>();
            _bookCakeImage    = bookSection.Find("LeftPage/CakeImage").GetComponent<Image>();
            _bookStepsContent = bookSection.Find("RightPage/StepsContent").GetComponent<RectTransform>();
            _prevPageButton   = selectionSection.Find("PrevPageButton").GetComponent<Button>();
            _nextPageButton   = selectionSection.Find("NextPageButton").GetComponent<Button>();
            ConfigureBookBackdrop(bookBackground);
        }

        private void ConfigureBookBackdrop(Transform bookBackground)
        {
            if (bookBackground == null) return;

            var image = bookBackground.GetComponent<Image>() ?? bookBackground.gameObject.AddComponent<Image>();
            image.raycastTarget = true;

            _bookBackgroundButton = bookBackground.GetComponent<Button>() ?? bookBackground.gameObject.AddComponent<Button>();
            _bookBackgroundButton.transition = Selectable.Transition.None;
        }

        private void HookButtonEvents()
        {
            for (int i = 0; i < _ingredientButtons.Count; i++)
            {
                int idx = i;
                var btn = _ingredientButtons[i];
                if (btn == null) continue;
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() => OnIngredientClick(idx));
            }

            _bolButton.onClick.RemoveAllListeners();
            _bolButton.onClick.AddListener(OnBolClick);

            _recipeBookButton.onClick.RemoveAllListeners();
            _recipeBookButton.onClick.AddListener(ToggleBook);

            _readyButton.onClick.RemoveAllListeners();
            _readyButton.onClick.AddListener(OnReadyClick);

            _giveButton.onClick.RemoveAllListeners();
            _giveButton.onClick.AddListener(OnGiveToFluff);

            if (_bookCloseButton != null)
            {
                _bookCloseButton.onClick.RemoveAllListeners();
                _bookCloseButton.onClick.AddListener(() => _bookPanel.SetActive(false));
            }

            if (_bookBackgroundButton != null)
            {
                _bookBackgroundButton.onClick.RemoveAllListeners();
                _bookBackgroundButton.onClick.AddListener(() => _bookPanel.SetActive(false));
            }

            _prevPageButton.onClick.RemoveAllListeners();
            _prevPageButton.onClick.AddListener(() => FlipPage(-1));

            _nextPageButton.onClick.RemoveAllListeners();
            _nextPageButton.onClick.AddListener(() => FlipPage(+1));

        }

        // ── Sprite lookups ──────────────────────────────────────────

        private Sprite GetIngredientSprite(int index)
        {
            if (index < 0 || index >= Ingredients.Length) return _circleSprite;
            return _sceneSprites.GetValueOrDefault(Ingredients[index].SpriteName.ToLower(), _circleSprite);
        }

        private Sprite GetCakeSprite(string cakeName)
        {
            if (!string.IsNullOrEmpty(cakeName)
                && _sceneSprites.TryGetValue(cakeName.ToLowerInvariant(), out Sprite sprite))
                return sprite;

            return KitchenRecipeSprites.GetByCakeSpriteName(cakeName) ?? _circleSprite;
        }

        private Sprite GetDecoSprite(int index)
        {
            if (index < 0 || index >= Decorations.Length) return _circleSprite;
            return _sceneSprites.GetValueOrDefault(Decorations[index].SpriteName.ToLower(), _circleSprite);
        }

        private Sprite FindWhiskSprite()
        {
            foreach (var kv in _sceneSprites)
                if (kv.Key.StartsWith("fouet")) return kv.Value;
            return null;
        }

        // ── Cooking start ───────────────────────────────────────────

        private void BeginCooking()
        {
            _phase              = Phase.Cooking;
            _viewedRecipeIdx    = 0;
            _selectedIngredient = -1;
            _selectedDecoration = -1;
            _addedTotal.Clear();
            _ingredientSequence.Clear();
            _hasCookResult = false;
            _stirProgress = 0f;
            _isStirring   = false;
            _bowlAngle    = 0f;

            // Bowl reset to its scene-defined transform
            _bolSR.sprite           = _originalBolSprite;
            _bolSR.color            = Color.white;
            _bolSR.sortingLayerName = _bolOrigSortingLayer;
            _bolSR.sortingOrder     = _bolOrigSortingOrder;
            _bol.transform.localRotation = Quaternion.identity;
            _bol.transform.localScale    = _bolOrigScale;
            _bol.transform.position      = _bolOrigPosition;

            SetIngredientsActive(true);
            ClearDecorations();
            ClearStepRows();
            ShowWhisk(false);

            _readyButton.gameObject.SetActive(true);
            _giveButton .gameObject.SetActive(false);
            _instructionLabel.gameObject.SetActive(false);
            _bookPanel.SetActive(false);

            _prevPageButton    .gameObject.SetActive(true);
            _nextPageButton    .gameObject.SetActive(true);

            RefreshBookPage();
        }

        // ══════════════════════════════════════════════════════════
        //  PHASE 1 : COOKING — selection + bowl click
        // ══════════════════════════════════════════════════════════

        private void OnIngredientClick(int idx)
        {
            if (_phase != Phase.Cooking) return;
            _selectedIngredient = idx;
            UpdateIngredientHighlight();
        }

        private void UpdateIngredientHighlight()
        {
            for (int i = 0; i < _ingredientSRs.Count; i++)
            {
                var sr = _ingredientSRs[i];
                if (sr == null) continue;
                if (i == _selectedIngredient)
                {
                    sr.color = SelectedTint;
                    sr.transform.localScale = _ingredientOrigScale[i] * 1.2f;
                }
                else
                {
                    sr.color = _ingredientOrigColor[i];
                    sr.transform.localScale = _ingredientOrigScale[i];
                }
            }
        }

        private void OnBolClick()
        {
            if (_phase == Phase.Cooking)    AddIngredientToBowl();
            else if (_phase == Phase.Decorating) PlaceDecorationOnCake();
        }

        private void AddIngredientToBowl()
        {
            if (_selectedIngredient < 0 || _selectedIngredient >= Ingredients.Length) return;

            int idx = _selectedIngredient;
            Ingredient ingredient = Ingredients[idx].Id;
            if (!_addedTotal.ContainsKey(ingredient)) _addedTotal[ingredient] = 0;
            _addedTotal[ingredient]++;
            _ingredientSequence.Add(ingredient);

            StartCoroutine(AnimateDropWorld(idx));
            RefreshBookPage();
        }

        private void HideInstruction() => _instructionLabel.gameObject.SetActive(false);

        private KitchenCookResult EvaluateCookResult()
        {
            KitchenRecipe closestRecipe = FindClosestRecipe(out float quality);
            bool hasSugar = false;
            bool hasSalt = false;
            bool hasBad = false;
            KitchenBadFoodReaction reaction = KitchenBadFoodReaction.None;

            for (int i = 0; i < _ingredientSequence.Count; i++)
            {
                KitchenIngredientInfo ingredient = KitchenCatalog.GetIngredient(_ingredientSequence[i]);
                switch (ingredient.Category)
                {
                    case KitchenIngredientCategory.Sugar:
                        hasSugar = true;
                        break;
                    case KitchenIngredientCategory.Salt:
                        hasSalt = true;
                        break;
                    case KitchenIngredientCategory.Bad:
                        hasBad = true;
                        if (reaction == KitchenBadFoodReaction.None)
                            reaction = ingredient.BadReaction;
                        break;
                }
            }

            bool isGood = !hasBad && !(hasSugar && hasSalt);
            float finalQuality = isGood ? quality : 0f;

            return new KitchenCookResult(
                isGood,
                finalQuality,
                isGood ? closestRecipe.Type : RecipeType.BadDish,
                isGood ? closestRecipe.Name : "Bad dish",
                closestRecipe.CakeSpriteName,
                reaction,
                new Dictionary<Ingredient, int>(_addedTotal));
        }

        private KitchenRecipe FindClosestRecipe(out float quality)
        {
            KitchenRecipe bestRecipe = Recipes[0];
            float bestQuality = -1f;

            for (int i = 0; i < Recipes.Length; i++)
            {
                float recipeQuality = ScoreRecipeMatch(Recipes[i]);
                if (recipeQuality > bestQuality)
                {
                    bestQuality = recipeQuality;
                    bestRecipe = Recipes[i];
                }
            }

            quality = Mathf.Clamp01(bestQuality);
            return bestRecipe;
        }

        private float ScoreRecipeMatch(KitchenRecipe recipe)
        {
            Dictionary<Ingredient, int> expected = KitchenCatalog.RecipeToCounts(recipe);
            int expectedTotal = 0;
            int usedTotal = 0;
            int distance = 0;

            foreach (var pair in expected)
            {
                int used = _addedTotal.GetValueOrDefault(pair.Key, 0);
                expectedTotal += pair.Value;
                distance += Mathf.Abs(pair.Value - used);
            }

            foreach (var pair in _addedTotal)
            {
                usedTotal += pair.Value;
                if (!expected.ContainsKey(pair.Key))
                    distance += pair.Value;
            }

            int denominator = Mathf.Max(1, expectedTotal + usedTotal);
            return 1f - (float)distance / denominator;
        }

        // ── Recipe Book ─────────────────────────────────────────────

        private void ToggleBook() => _bookPanel.SetActive(!_bookPanel.activeSelf);

        private void FlipPage(int dir)
        {
            _viewedRecipeIdx = (_viewedRecipeIdx + dir + Recipes.Length) % Recipes.Length;
            RefreshBookPage();
        }

        private void RefreshBookPage()
        {
            var recipe = Recipes[_viewedRecipeIdx];
            _bookRecipeName.text = recipe.Name;
            _bookCakeImage.sprite = GetCakeSprite(recipe.CakeSpriteName);

            // Steps list
            ClearStepRows();
            for (int i = 0; i < recipe.Steps.Length; i++)
            {
                var step = recipe.Steps[i];
                string ingName = KitchenCatalog.GetIngredient(step.Ingredient).DisplayName;
                int added = _addedTotal.GetValueOrDefault(step.Ingredient, 0);
                bool done = added >= step.Amount;

                var rowGO = new GameObject($"Step_{i}");
                rowGO.transform.SetParent(_bookStepsContent, false);
                var hlg = rowGO.AddComponent<HorizontalLayoutGroup>();
                hlg.spacing = 4f; hlg.childAlignment = TextAnchor.MiddleLeft;
                hlg.childControlWidth = true; hlg.childControlHeight = true;
                hlg.childForceExpandWidth = false; hlg.childForceExpandHeight = false;
                var rowLE = rowGO.AddComponent<LayoutElement>(); rowLE.preferredHeight = 28f;

                var iconGO = new GameObject("Icon"); iconGO.transform.SetParent(rowGO.transform, false);
                iconGO.AddComponent<RectTransform>();
                var iconImg = iconGO.AddComponent<Image>();
                iconImg.sprite        = GetIngredientSprite(KitchenCatalog.GetIngredientIndex(step.Ingredient));
                iconImg.color         = done ? new Color(1, 1, 1, 0.4f) : Color.white;
                iconImg.preserveAspect = true;
                iconImg.raycastTarget  = false;
                var iconLE = iconGO.AddComponent<LayoutElement>();
                iconLE.preferredWidth = iconLE.minWidth = 24f;
                iconLE.preferredHeight = iconLE.minHeight = 24f;

                var textGO = new GameObject("Text"); textGO.transform.SetParent(rowGO.transform, false);
                textGO.AddComponent<RectTransform>();
                var tmp = textGO.AddComponent<TextMeshProUGUI>();
                tmp.fontSize = 14f; tmp.raycastTarget = false;
                tmp.richText = true; tmp.enableWordWrapping = false;
                tmp.alignment = TextAlignmentOptions.MidlineLeft;
                tmp.color = new Color(0.20f, 0.10f, 0.05f);
                var textLE = textGO.AddComponent<LayoutElement>();
                textLE.preferredWidth = 140f; textLE.preferredHeight = 24f;

                if (done)            tmp.text = $"<s>{step.Amount}x {ingName}</s>";
                else if (added > 0)  tmp.text = $"{step.Amount}x {ingName} ({added}/{step.Amount})";
                else                 tmp.text = $"{step.Amount}x {ingName}";

                _stepRows.Add(rowGO);
            }
        }

        // ══════════════════════════════════════════════════════════
        //  PHASE 1→2 : READY → STIRRING
        // ══════════════════════════════════════════════════════════

        private void OnReadyClick()
        {
            if (_phase != Phase.Cooking) return;
            if (_ingredientSequence.Count == 0) return;

            _phase         = Phase.Stirring;
            _stirProgress  = 0f;
            _stirTotalDist = 0f;
            _isStirring    = false;
            _bowlAngle     = 0f;
            _selectedIngredient = -1;
            UpdateIngredientHighlight();

            SetIngredientsActive(false);
            _readyButton.gameObject.SetActive(false);
            _bookPanel.SetActive(false);
            _recipeBookButton.gameObject.SetActive(false);

            ShowWhisk(true);
            _instructionLabel.gameObject.SetActive(false);
        }

        // ══════════════════════════════════════════════════════════
        //  PHASE 2 : STIRRING
        // ══════════════════════════════════════════════════════════

        private void UpdateStirring()
        {
            var pointer = UnityEngine.InputSystem.Pointer.current;
            if (pointer == null) return;

            Vector2 curPos = pointer.position.ReadValue();

            // Whisk follows the cursor in world space, regardless of press state.
            if (_whiskGO != null && _cam != null)
            {
                float depth = Mathf.Abs(_cam.transform.position.z - _bol.transform.position.z);
                Vector3 world = _cam.ScreenToWorldPoint(new Vector3(curPos.x, curPos.y, depth));
                world.z = _bol.transform.position.z - 0.05f;
                _whiskGO.transform.position = world;
            }

            bool pressing = pointer.press.isPressed;
            if (pressing)
            {
                if (!_isStirring) { _isStirring = true; _lastPointerPos = curPos; return; }

                float dist     = Vector2.Distance(curPos, _lastPointerPos);
                _stirTotalDist += dist;
                _lastPointerPos = curPos;

                _stirProgress = Mathf.Clamp01(_stirTotalDist / (StirDistPerSecond * StirDuration));
                _bowlAngle += dist * 0.8f;
                if (_whiskGO != null)
                    _whiskGO.transform.localRotation =
                        Quaternion.Euler(0f, 0f, -25f + Mathf.Sin(_bowlAngle * 0.05f) * 15f);
            }
            else { _isStirring = false; }

            if (_stirProgress >= 1f) StartCoroutine(RevealCake());
        }

        private IEnumerator RevealCake()
        {
            _phase = Phase.Done; // guard
            ShowWhisk(false);
            _bol.transform.localRotation = Quaternion.identity;

            _cookResult = EvaluateCookResult();
            _hasCookResult = true;

            _bolSR.sprite = GetCakeSprite(_cookResult.CakeSpriteName);
            _bolSR.color  = Color.Lerp(new Color(0.65f, 0.75f, 0.45f), Color.white, _cookResult.Quality01);
            _bolSR.sortingLayerName = "Tools";
            _bolSR.sortingOrder     = 50;

            // Float the cake to above-mid-screen and scale it up so it can be decorated
            Vector3 startPos   = _bol.transform.position;
            Vector3 raisedPos  = _cam.ViewportToWorldPoint(
                new Vector3(0.5f, 0.65f, Mathf.Abs(_cam.transform.position.z - _bolOrigPosition.z)));
            raisedPos.z        = _bolOrigPosition.z;
            const float raisedScale = 3.0f;

            float t = 0f;
            while (t < 0.5f)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / 0.5f);
                _bol.transform.position   = Vector3.Lerp(startPos, raisedPos, k);
                _bol.transform.localScale = _bolOrigScale * Mathf.Lerp(1f, raisedScale, k);
                yield return null;
            }
            _bol.transform.position   = raisedPos;
            _bol.transform.localScale = _bolOrigScale * raisedScale;

            // Punch animation around the raised scale
            float p = 0f;
            while (p < 0.6f)
            {
                p += Time.deltaTime;
                _bol.transform.localScale = _bolOrigScale * raisedScale * (1f + 0.15f * Mathf.Sin(p / 0.6f * Mathf.PI));
                yield return null;
            }
            _bol.transform.localScale = _bolOrigScale * raisedScale;

            yield return new WaitForSeconds(0.6f);
            EnterDecoratingPhase();
        }

        // ══════════════════════════════════════════════════════════
        //  PHASE 3 : DECORATING
        // ══════════════════════════════════════════════════════════

        private void EnterDecoratingPhase()
        {
            _phase              = Phase.Decorating;
            _selectedDecoration = -1;
            _instructionLabel.gameObject.SetActive(false);

            // RevealCake already moved + scaled the bowl; nothing more here.

            BuildDecorationPanel();
            _giveButton.gameObject.SetActive(true);
        }

        private void BuildDecorationPanel()
        {
            if (_decoPanel != null) Destroy(_decoPanel.gameObject);
            _decoButtons.Clear();
            _decoBtnImages.Clear();

            var panelGO = new GameObject("DecoPanel");
            panelGO.transform.SetParent(_canvasRT, false);
            _decoPanel = panelGO.AddComponent<RectTransform>();
            _decoPanel.anchorMin = new Vector2(0, 0); _decoPanel.anchorMax = new Vector2(1, 0);
            _decoPanel.pivot     = new Vector2(0.5f, 0);
            _decoPanel.offsetMin = new Vector2(10, 10);
            _decoPanel.offsetMax = new Vector2(-10, 165);

            var bg = panelGO.AddComponent<Image>();
            bg.color = new Color(0f, 0f, 0f, 0.35f);
            bg.raycastTarget = true;

            // ScrollRect → Viewport (mask) → Content (Grid + ContentSizeFitter)
            var scroll = panelGO.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical   = true;
            scroll.movementType = ScrollRect.MovementType.Elastic;

            var viewportGO = new GameObject("Viewport");
            viewportGO.transform.SetParent(panelGO.transform, false);
            var viewportRT = viewportGO.AddComponent<RectTransform>();
            viewportRT.anchorMin = Vector2.zero; viewportRT.anchorMax = Vector2.one;
            viewportRT.offsetMin = new Vector2(4, 4); viewportRT.offsetMax = new Vector2(-4, -4);
            var viewportImg = viewportGO.AddComponent<Image>();
            viewportImg.color = new Color(0, 0, 0, 1f);
            viewportImg.raycastTarget = false;
            viewportGO.AddComponent<Mask>().showMaskGraphic = false;

            var contentGO = new GameObject("Content");
            contentGO.transform.SetParent(viewportGO.transform, false);
            var contentRT = contentGO.AddComponent<RectTransform>();
            contentRT.anchorMin = new Vector2(0, 1); contentRT.anchorMax = new Vector2(1, 1);
            contentRT.pivot     = new Vector2(0.5f, 1);
            contentRT.sizeDelta = new Vector2(0, 0);
            var grid = contentGO.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(60, 60);
            grid.spacing  = new Vector2(6, 6);
            grid.padding  = new RectOffset(6, 6, 6, 6);
            grid.constraint = GridLayoutGroup.Constraint.Flexible;
            var fitter = contentGO.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scroll.viewport = viewportRT;
            scroll.content  = contentRT;

            for (int i = 0; i < Decorations.Length; i++)
            {
                int idx = i;
                var btnGO = new GameObject($"Deco_{Decorations[i].DisplayName}_{i}");
                btnGO.transform.SetParent(contentGO.transform, false);
                var img = btnGO.AddComponent<Image>();
                img.sprite        = GetDecoSprite(idx);
                img.color         = Color.white;
                img.preserveAspect = true;
                var btn = btnGO.AddComponent<Button>();
                btn.onClick.AddListener(() => SelectDecoration(idx));
                _decoButtons.Add(btnGO);
                _decoBtnImages.Add(img);
            }
        }

        private void SelectDecoration(int idx)
        {
            _selectedDecoration = idx;
            for (int i = 0; i < _decoBtnImages.Count; i++)
            {
                if (_decoBtnImages[i] == null) continue;
                var outline = _decoBtnImages[i].GetComponent<Outline>()
                              ?? (i == idx ? _decoBtnImages[i].gameObject.AddComponent<Outline>() : null);
                if (i == idx && outline != null)
                {
                    outline.effectColor    = SelectedBorder;
                    outline.effectDistance = new Vector2(3, 3);
                    outline.enabled        = true;
                    _decoBtnImages[i].rectTransform.localScale = Vector3.one * 1.15f;
                }
                else
                {
                    if (outline != null) outline.enabled = false;
                    _decoBtnImages[i].rectTransform.localScale = Vector3.one;
                }
            }
        }

        private void PlaceDecorationOnCake()
        {
            if (_selectedDecoration < 0 || _selectedDecoration >= Decorations.Length) return;

            var pointer = UnityEngine.InputSystem.Pointer.current;
            if (pointer == null) return;

            // World-space placement: convert pointer to world point, parent to bowl
            Vector3 screen = pointer.position.ReadValue();
            Vector3 world  = _cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, _cam.transform.position.z * -1f));
            world.z = _bol.transform.position.z;

            var decoGO = new GameObject("Deco");
            decoGO.transform.SetParent(_bol.transform, true);
            decoGO.transform.position = world;
            decoGO.transform.localScale = Vector3.one * 0.25f;

            var sr = decoGO.AddComponent<SpriteRenderer>();
            sr.sprite = GetDecoSprite(_selectedDecoration);
            sr.color  = Color.white;
            sr.sortingLayerName = "Tools";
            sr.sortingOrder     = 60;

            // Loose clamp so the decoration can be placed anywhere on/around the cake.
            const float maxLocalRadius = 1.2f;
            Vector3 local = decoGO.transform.localPosition;
            if (local.magnitude > maxLocalRadius) local = local.normalized * maxLocalRadius;
            local.z = 0f;
            decoGO.transform.localPosition = local;

            // Collider + drag handler so the user can re-grab and move the decoration
            var col = decoGO.AddComponent<BoxCollider2D>();
            if (sr.sprite != null) col.size = sr.sprite.bounds.size;
            var dragger = decoGO.AddComponent<DecoDragger>();
            dragger.cakeTransform  = _bol.transform;
            dragger.maxLocalRadius = maxLocalRadius;
            dragger.cam            = _cam;

            StartCoroutine(AnimateDecoPopWorld(decoGO.transform));
            _decoOnCake.Add(decoGO);
        }

        // ══════════════════════════════════════════════════════════
        //  PHASE 4 : GIVE TO FLUFF
        // ══════════════════════════════════════════════════════════

        private void OnGiveToFluff()
        {
            if (_phase != Phase.Decorating) return;
            _phase = Phase.Done;

            if (!_hasCookResult)
            {
                _cookResult = EvaluateCookResult();
                _hasCookResult = true;
            }
            TamagotchiManager.Instance?.ApplyCookedFood(_cookResult);

            _giveButton.gameObject.SetActive(false);
            if (_decoPanel != null) _decoPanel.gameObject.SetActive(false);

            _instructionLabel.gameObject.SetActive(false);

            Invoke(nameof(ExitKitchen), 0.4f);
        }

        // ── Exit ────────────────────────────────────────────────────

        private void ExitKitchen()
        {
            CancelInvoke();
            SceneManager.LoadScene("MainScene");
        }

        // ── Animations & helpers ────────────────────────────────────

        private IEnumerator AnimateDropWorld(int ingredientIndex)
        {
            if (_ingredientSRs[ingredientIndex] == null) yield break;

            var srcTr = _ingredientSRs[ingredientIndex].transform;
            var go = new GameObject("Drop");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = GetIngredientSprite(ingredientIndex);
            sr.sortingOrder = _bolSR.sortingOrder + 5;
            go.transform.position = srcTr.position;
            go.transform.localScale = srcTr.localScale;

            Vector3 start = srcTr.position;
            Vector3 end   = _bol.transform.position;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * 2.5f;
                float e = t * t;
                go.transform.position   = Vector3.Lerp(start, end, e);
                go.transform.localScale = Vector3.one * Mathf.Lerp(srcTr.localScale.x, 0.3f, e);
                sr.color = new Color(1f, 1f, 1f, Mathf.Lerp(1f, 0.3f, e));
                yield return null;
            }
            Destroy(go);
        }

        private IEnumerator AnimateDecoPopWorld(Transform tr)
        {
            float t = 0f;
            Vector3 baseScale = tr.localScale;
            while (t < 0.3f)
            {
                t += Time.deltaTime;
                float s = t < 0.2f ? Mathf.Lerp(0f, 1.3f, t / 0.2f) : Mathf.Lerp(1.3f, 1f, (t - 0.2f) / 0.1f);
                tr.localScale = baseScale * s;
                yield return null;
            }
            tr.localScale = baseScale;
        }

        private void ShowWhisk(bool show)
        {
            if (show)
            {
                if (_whiskGO == null && _bol != null)
                {
                    _whiskGO = new GameObject("Whisk");
                    _whiskGO.transform.SetParent(_bol.transform, false);
                    var sr = _whiskGO.AddComponent<SpriteRenderer>();
                    sr.sprite = FindWhiskSprite() ?? _circleSprite;
                    sr.sortingOrder = _bolSR.sortingOrder + 10;
                    _whiskGO.transform.localPosition = new Vector3(0.4f, 0.4f, 0f);
                    _whiskGO.transform.localScale    = Vector3.one * 0.6f;
                    _whiskGO.transform.localRotation = Quaternion.Euler(0f, 0f, -25f);
                }
                if (_whiskGO != null) _whiskGO.SetActive(true);
            }
            else
            {
                if (_whiskGO != null) { Destroy(_whiskGO); _whiskGO = null; }
            }
        }

        private void SetIngredientsActive(bool active)
        {
            foreach (var sr in _ingredientSRs)
                if (sr != null) sr.gameObject.SetActive(active);
        }

        private void ClearStepRows()
        {
            foreach (var go in _stepRows) if (go != null) Destroy(go);
            _stepRows.Clear();
        }

        private void ClearDecorations()
        {
            foreach (var go in _decoOnCake) if (go != null) Destroy(go);
            _decoOnCake.Clear();
        }

        private static Sprite CreateCircle()
        {
            const int size = 64;
            var tex    = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var center = new Vector2(size / 2f, size / 2f);
            float r    = size / 2f - 2f;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                tex.SetPixel(x, y, Vector2.Distance(new Vector2(x, y), center) <= r ? Color.white : Color.clear);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }
    }
}
