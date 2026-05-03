using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TamagoStitch
{
    public class GameRoomController : MonoBehaviour
    {
        [SerializeField] private string mainSceneName = "MainScene";

        [Header("Scene refs (auto-found by name if empty)")]
        [SerializeField] private Canvas canvas;
        [SerializeField] private Image background;
        [SerializeField] private RectTransform gamesContainer;
        [SerializeField] private Button simonButton;
        [SerializeField] private Button calculButton;
        [SerializeField] private Button memoryButton;
        [SerializeField] private Button puzzleButton;
        [SerializeField] private Button guitarButton;

        [Header("Want bubble (auto-found if empty)")]
        [SerializeField] private Transform fluffTarget;
        [SerializeField] private Vector3 wantBubbleWorldOffset = new(1.1f, 1.4f, 0f);

        private static readonly Color MathBgColor    = new(0.20f, 0.35f, 0.55f);
        private static readonly Color MemoryBgColor  = new(0.15f, 0.25f, 0.45f);
        private static readonly Color SimonBgColor   = new(0.10f, 0.12f, 0.22f);
        private static readonly Color GuitarBgColor  = new(0.10f, 0.10f, 0.16f);
        private static readonly Color WhiteText      = new(0.96f, 0.97f, 1f);
        private static readonly Color ButtonNormal   = new(0.95f, 0.82f, 0.42f);
        private static readonly Color ButtonPressed  = new(0.82f, 0.62f, 0.24f);
        private static readonly Color ButtonText     = new(0.12f, 0.12f, 0.18f);
        private static readonly Color OverlayBg      = new(0.12f, 0.12f, 0.18f, 0.92f);

        private static readonly Color[] SimonPadIdle =
        {
            new(0.85f, 0.30f, 0.30f),
            new(0.95f, 0.85f, 0.30f),
            new(0.40f, 0.85f, 0.45f),
            new(0.35f, 0.65f, 0.95f)
        };

        private MemoryMiniGame _memoryMiniGame;
        private MathMiniGame   _mathMiniGame;
        private SimonMiniGame  _simonMiniGame;
        private GuitarMiniGame _guitarMiniGame;
        private Canvas         _frontCanvas;
        private Button         _backButton;
        private GameObject     _comingSoonOverlay;
        private TextMeshProUGUI _comingSoonLabel;
        private RectTransform  _wantBubble;
        private Image          _wantBubbleImage;
        private Image          _wantBubbleIcon;
        private Camera         _mainCamera;

        private void Start()
        {
            EnsureManager();
            EnsureEventSystem();
            ResolveSceneRefs();
            BuildPanels();
            WireButtons();

            if (TamagotchiManager.Instance != null)
                TamagotchiManager.Instance.RequestWantedMiniGame();
        }

        private void Update()
        {
            bool playing = IsAnyMiniGamePlaying();

            if (_backButton != null && _backButton.gameObject.activeSelf == playing)
                _backButton.gameObject.SetActive(!playing);

            TamagotchiManager mgr = TamagotchiManager.Instance;
            if (!playing && mgr != null && !mgr.HasWantedMiniGame)
                mgr.RequestWantedMiniGame();

            if (_wantBubble != null)
            {
                bool overlayHidden = _comingSoonOverlay == null || !_comingSoonOverlay.activeSelf;
                bool shouldShow = !playing && overlayHidden && mgr != null && mgr.HasWantedMiniGame;
                if (_wantBubble.gameObject.activeSelf != shouldShow)
                    _wantBubble.gameObject.SetActive(shouldShow);
                if (shouldShow) UpdateWantBubble();
            }
        }

        private bool IsAnyMiniGamePlaying()
        {
            return (_memoryMiniGame != null && _memoryMiniGame.IsPlaying)
                || (_mathMiniGame   != null && _mathMiniGame.IsPlaying)
                || (_simonMiniGame  != null && _simonMiniGame.IsPlaying)
                || (_guitarMiniGame != null && _guitarMiniGame.IsPlaying);
        }

        private void ResolveSceneRefs()
        {
            if (canvas == null) canvas = FindAnyObjectByType<Canvas>();
            if (canvas == null) return;

            if (background == null)
            {
                Transform bg = canvas.transform.Find("Background");
                if (bg != null) background = bg.GetComponent<Image>();
            }
            if (gamesContainer == null)
            {
                Transform g = canvas.transform.Find("Games");
                if (g != null) gamesContainer = g as RectTransform;
            }
            if (gamesContainer == null) return;

            if (simonButton == null)  simonButton  = FindButton("Simon");
            if (calculButton == null) calculButton = FindButton("Calcul");
            if (memoryButton == null) memoryButton = FindButton("Memory");
            if (puzzleButton == null) puzzleButton = FindButton("Puzzle");
            if (guitarButton == null) guitarButton = FindButton("Guitar");

            if (fluffTarget == null)
            {
                GameObject fluff = GameObject.Find("Fluff");
                if (fluff != null) fluffTarget = fluff.transform;
            }
            _mainCamera = Camera.main;
        }

        private Button FindButton(string n)
        {
            Transform t = gamesContainer.Find(n);
            return t != null ? t.GetComponent<Button>() : null;
        }

        private void BuildPanels()
        {
            if (canvas == null) return;

            GameObject memoryPanel = CreatePanel("MemoryPanel", canvas.transform, MemoryBgColor);
            BuildMemoryPanel(memoryPanel.transform,
                out TextMeshProUGUI memoryTitle,
                out TextMeshProUGUI attemptsLabel,
                out Button memoryQuit,
                out RectTransform memoryGrid);
            memoryPanel.SetActive(false);

            GameObject mathPanel = CreatePanel("MathPanel", canvas.transform, MathBgColor);
            BuildMathPanel(mathPanel.transform,
                out TextMeshProUGUI questionLabel,
                out TextMeshProUGUI scoreLabel,
                out TextMeshProUGUI feedbackLabel,
                out Button mathQuit,
                out RectTransform dropZone,
                out Image dropZoneImage,
                out RectTransform answersContent);
            mathPanel.SetActive(false);

            GameObject simonPanel = CreatePanel("SimonPanel", canvas.transform, SimonBgColor);
            BuildSimonPanel(simonPanel.transform,
                out TextMeshProUGUI simonTitle,
                out TextMeshProUGUI simonScore,
                out Button simonQuit,
                out Button[] simonPads);
            simonPanel.SetActive(false);

            GameObject guitarPanel = CreatePanel("GuitarPanel", canvas.transform, GuitarBgColor);
            BuildGuitarPanel(guitarPanel.transform,
                out TextMeshProUGUI guitarTitle,
                out TextMeshProUGUI guitarScore,
                out Button guitarQuit,
                out RectTransform guitarTrack,
                out RectTransform guitarHitZone,
                out Image guitarHitZoneImage,
                out Button[] guitarLanes);
            guitarPanel.SetActive(false);

            _memoryMiniGame = gameObject.AddComponent<MemoryMiniGame>();
            _mathMiniGame   = gameObject.AddComponent<MathMiniGame>();
            _simonMiniGame  = gameObject.AddComponent<SimonMiniGame>();
            _guitarMiniGame = gameObject.AddComponent<GuitarMiniGame>();

            GameObject menuRoot = gamesContainer != null ? gamesContainer.gameObject : null;

            _memoryMiniGame.Configure(
                menuRoot,
                null,
                null,
                null,
                memoryPanel,
                memoryPanel.GetComponent<Image>(),
                memoryTitle,
                attemptsLabel,
                memoryQuit,
                memoryGrid);

            _mathMiniGame.Configure(
                menuRoot,
                null,
                null,
                null,
                mathPanel,
                mathPanel.GetComponent<Image>(),
                questionLabel,
                scoreLabel,
                feedbackLabel,
                mathQuit,
                dropZone,
                dropZoneImage,
                answersContent,
                canvas.GetComponent<RectTransform>());

            _simonMiniGame.Configure(
                menuRoot,
                null,
                null,
                null,
                simonPanel,
                simonPanel.GetComponent<Image>(),
                simonTitle,
                simonScore,
                simonQuit,
                simonPads);

            _guitarMiniGame.Configure(
                menuRoot,
                null,
                null,
                null,
                guitarPanel,
                guitarPanel.GetComponent<Image>(),
                guitarTitle,
                guitarScore,
                guitarQuit,
                guitarTrack,
                guitarHitZone,
                guitarHitZoneImage,
                guitarLanes);

            BuildBackButton();
            BuildComingSoonOverlay();
            BuildWantBubble();
        }

        private void WireButtons()
        {
            if (memoryButton != null)
            {
                memoryButton.onClick.RemoveAllListeners();
                memoryButton.onClick.AddListener(LaunchMemory);
            }
            if (calculButton != null)
            {
                calculButton.onClick.RemoveAllListeners();
                calculButton.onClick.AddListener(LaunchMath);
            }
            if (simonButton != null)
            {
                simonButton.onClick.RemoveAllListeners();
                simonButton.onClick.AddListener(LaunchSimon);
            }
            if (puzzleButton != null)
            {
                puzzleButton.onClick.RemoveAllListeners();
                puzzleButton.onClick.AddListener(() => ShowComingSoon("Puzzle"));
            }
            if (guitarButton != null)
            {
                guitarButton.onClick.RemoveAllListeners();
                guitarButton.onClick.AddListener(LaunchGuitar);
            }
        }

        private void LaunchMemory()
        {
            if (!CanLaunchMiniGame()) return;
            ConsumeWantedIfMatches(MiniGameType.Memory);
            _memoryMiniGame.EnterPlay();
        }

        private void LaunchMath()
        {
            if (!CanLaunchMiniGame()) return;
            ConsumeWantedIfMatches(MiniGameType.Math);
            _mathMiniGame.EnterPlay();
        }

        private void LaunchSimon()
        {
            if (!CanLaunchMiniGame()) return;
            ConsumeWantedIfMatches(MiniGameType.Simon);
            _simonMiniGame.EnterPlay();
        }

        private void LaunchGuitar()
        {
            if (!CanLaunchMiniGame()) return;
            ConsumeWantedIfMatches(MiniGameType.Guitar);
            _guitarMiniGame.EnterPlay();
        }

        private static void ConsumeWantedIfMatches(MiniGameType played)
        {
            TamagotchiManager mgr = TamagotchiManager.Instance;
            if (mgr == null || !mgr.HasWantedMiniGame) return;
            if (mgr.WantedMiniGame == played) mgr.ClearWantedMiniGame();
        }

        private void BuildBackButton()
        {
            _backButton = CreateButton("BackButton", canvas.transform, "Retour");
            RectTransform rt = _backButton.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot     = new Vector2(0f, 1f);
            rt.sizeDelta = new Vector2(180f, 80f);
            rt.anchoredPosition = new Vector2(24f, -24f);

            LayoutElement le = _backButton.GetComponent<LayoutElement>();
            if (le != null) le.ignoreLayout = true;

            _backButton.onClick.AddListener(ReturnToMainScene);
        }

        private void BuildComingSoonOverlay()
        {
            _comingSoonOverlay = new GameObject("ComingSoonOverlay", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            _comingSoonOverlay.transform.SetParent(canvas.transform, false);
            RectTransform rt = (RectTransform)_comingSoonOverlay.transform;
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot     = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(620f, 220f);
            rt.anchoredPosition = Vector2.zero;

            Image bg = _comingSoonOverlay.GetComponent<Image>();
            bg.color = OverlayBg;
            bg.raycastTarget = true;

            _comingSoonLabel = CreateText("Label", _comingSoonOverlay.transform, "", 48, FontStyles.Bold, TextAlignmentOptions.Center);
            Stretch(_comingSoonLabel.rectTransform);

            _comingSoonOverlay.SetActive(false);
        }

        private void ShowComingSoon(string gameName)
        {
            if (!CanLaunchMiniGame()) return;
            if (_comingSoonOverlay == null || _comingSoonLabel == null) return;

            _comingSoonLabel.text = $"{gameName}\nbientot !";
            _comingSoonOverlay.SetActive(true);
            _comingSoonOverlay.transform.SetAsLastSibling();
            CancelInvoke(nameof(HideComingSoon));
            Invoke(nameof(HideComingSoon), 1.4f);
        }

        private void HideComingSoon()
        {
            if (_comingSoonOverlay != null) _comingSoonOverlay.SetActive(false);
        }

        private void BuildMemoryPanel(Transform parent, out TextMeshProUGUI title, out TextMeshProUGUI attempts,
            out Button quit, out RectTransform grid)
        {
            title = CreateText("MemoryTitle", parent, "Memory !", 52, FontStyles.Bold, TextAlignmentOptions.Center);
            SetRect(title.rectTransform, new Vector2(0.18f, 0.86f), new Vector2(0.82f, 0.97f), Vector2.zero, Vector2.zero);

            attempts = CreateText("AttemptsLabel", parent, "Essais : 0", 30, FontStyles.Bold, TextAlignmentOptions.Left);
            SetRect(attempts.rectTransform, new Vector2(0.06f, 0.84f), new Vector2(0.30f, 0.94f), Vector2.zero, Vector2.zero);

            quit = CreateButton("MemoryQuitButton", parent, "Retour");
            SetRect(quit.GetComponent<RectTransform>(), new Vector2(0.79f, 0.85f), new Vector2(0.94f, 0.94f), Vector2.zero, Vector2.zero);

            GameObject gridGO = new("MemoryGrid", typeof(RectTransform));
            gridGO.transform.SetParent(parent, false);
            grid = gridGO.GetComponent<RectTransform>();
            SetRect(grid, new Vector2(0.5f, 0.48f), new Vector2(0.5f, 0.48f), new Vector2(0.5f, 0.5f), new Vector2(780f, 560f));

            GridLayoutGroup gridLayout = gridGO.AddComponent<GridLayoutGroup>();
            gridLayout.cellSize = new Vector2(160f, 160f);
            gridLayout.spacing = new Vector2(24f, 24f);
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = 4;
            gridLayout.childAlignment = TextAnchor.MiddleCenter;
        }

        private void BuildMathPanel(Transform parent, out TextMeshProUGUI question, out TextMeshProUGUI score,
            out TextMeshProUGUI feedback, out Button quit, out RectTransform dropZone, out Image dropZoneImage,
            out RectTransform answersContent)
        {
            question = CreateText("QuestionLabel", parent, "", 36, FontStyles.Bold, TextAlignmentOptions.Center);
            SetRect(question.rectTransform, new Vector2(0.20f, 0.72f), new Vector2(0.80f, 0.82f), Vector2.zero, Vector2.zero);

            score = CreateText("ScoreLabel", parent, "0 / 5", 32, FontStyles.Bold, TextAlignmentOptions.Left);
            SetRect(score.rectTransform, new Vector2(0.06f, 0.84f), new Vector2(0.30f, 0.94f), Vector2.zero, Vector2.zero);

            feedback = CreateText("FeedbackLabel", parent, "", 32, FontStyles.Bold, TextAlignmentOptions.Center);
            SetRect(feedback.rectTransform, new Vector2(0.30f, 0.75f), new Vector2(0.70f, 0.88f), Vector2.zero, Vector2.zero);

            quit = CreateButton("MathQuitButton", parent, "Retour");
            SetRect(quit.GetComponent<RectTransform>(), new Vector2(0.79f, 0.85f), new Vector2(0.94f, 0.94f), Vector2.zero, Vector2.zero);

            dropZoneImage = CreateImage("DropZone", parent, new Color(0.30f, 0.30f, 0.40f, 0.6f));
            dropZone = dropZoneImage.rectTransform;
            SetRect(dropZone, new Vector2(0.5f, 0.50f), new Vector2(0.5f, 0.50f), new Vector2(0.5f, 0.5f), new Vector2(85f, 85f));

            GameObject answersGO = new("AnswersContent", typeof(RectTransform));
            answersGO.transform.SetParent(parent, false);
            answersContent = answersGO.GetComponent<RectTransform>();
            SetRect(answersContent, new Vector2(0.5f, 0.13f), new Vector2(0.5f, 0.13f), new Vector2(0.5f, 0.5f), new Vector2(640f, 120f));

            HorizontalLayoutGroup answersLayout = answersGO.AddComponent<HorizontalLayoutGroup>();
            answersLayout.spacing = 24f;
            answersLayout.childAlignment = TextAnchor.MiddleCenter;
            answersLayout.childControlWidth = true;
            answersLayout.childControlHeight = true;
            answersLayout.childForceExpandWidth = false;
            answersLayout.childForceExpandHeight = false;
        }

        private void BuildGuitarPanel(Transform parent,
            out TextMeshProUGUI title,
            out TextMeshProUGUI score,
            out Button quit,
            out RectTransform trackArea,
            out RectTransform hitZone,
            out Image hitZoneImage,
            out Button[] lanes)
        {
            title = CreateText("GuitarTitle", parent, "", 36, FontStyles.Bold, TextAlignmentOptions.Center);
            SetRect(title.rectTransform, new Vector2(0.10f, 0.86f), new Vector2(0.90f, 0.96f), Vector2.zero, Vector2.zero);

            score = CreateText("GuitarScore", parent, "0 / 0", 32, FontStyles.Bold, TextAlignmentOptions.Left);
            SetRect(score.rectTransform, new Vector2(0.06f, 0.84f), new Vector2(0.30f, 0.94f), Vector2.zero, Vector2.zero);

            quit = CreateButton("GuitarQuitButton", parent, "Retour");
            SetRect(quit.GetComponent<RectTransform>(), new Vector2(0.79f, 0.85f), new Vector2(0.94f, 0.94f), Vector2.zero, Vector2.zero);

            // Track area: 3 lanes vertical, notes scroll down
            GameObject trackGO = new("GuitarTrack", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            trackGO.transform.SetParent(parent, false);
            trackArea = (RectTransform)trackGO.transform;
            SetRect(trackArea, new Vector2(0.5f, 0.50f), new Vector2(0.5f, 0.50f), new Vector2(0.5f, 0.5f), new Vector2(720f, 1020f));
            Image trackImg = trackGO.GetComponent<Image>();
            trackImg.color = new Color(0f, 0f, 0f, 0.35f);
            trackImg.raycastTarget = false;

            // Lane separators (visual)
            for (int i = 1; i < 3; i++)
            {
                GameObject sep = new($"LaneSep_{i}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                sep.transform.SetParent(trackArea, false);
                RectTransform srt = (RectTransform)sep.transform;
                srt.anchorMin = new Vector2((float)i / 3f, 0f);
                srt.anchorMax = new Vector2((float)i / 3f, 1f);
                srt.pivot = new Vector2(0.5f, 0.5f);
                srt.sizeDelta = new Vector2(2f, 0f);
                srt.anchoredPosition = Vector2.zero;
                Image sepImg = sep.GetComponent<Image>();
                sepImg.color = new Color(1f, 1f, 1f, 0.10f);
                sepImg.raycastTarget = false;
            }

            // Hit zone band near bottom of the track
            GameObject hzGO = new("HitZone", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            hzGO.transform.SetParent(trackArea, false);
            hitZone = (RectTransform)hzGO.transform;
            hitZone.anchorMin = hitZone.anchorMax = new Vector2(0.5f, 0f);
            hitZone.pivot = new Vector2(0.5f, 0.5f);
            hitZone.sizeDelta = new Vector2(720f, 100f);
            hitZone.anchoredPosition = new Vector2(0f, 95f);
            hitZoneImage = hzGO.GetComponent<Image>();
            hitZoneImage.color = new Color(1f, 1f, 1f, 0.18f);
            hitZoneImage.raycastTarget = false;

            // Lane buttons row, below the track
            GameObject lanesGO = new("LaneButtons", typeof(RectTransform));
            lanesGO.transform.SetParent(parent, false);
            RectTransform lanesRT = (RectTransform)lanesGO.transform;
            SetRect(lanesRT, new Vector2(0.5f, 0.06f), new Vector2(0.5f, 0.06f), new Vector2(0.5f, 0.5f), new Vector2(720f, 180f));

            HorizontalLayoutGroup layout = lanesGO.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 12f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = true;

            Color[] laneColors = {
                new(0.90f, 0.32f, 0.32f),
                new(0.95f, 0.82f, 0.30f),
                new(0.40f, 0.85f, 0.50f)
            };
            lanes = new Button[3];
            for (int i = 0; i < 3; i++)
            {
                GameObject laneGO = new($"Lane_{i}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                laneGO.transform.SetParent(lanesGO.transform, false);
                Image img = laneGO.GetComponent<Image>();
                img.color = laneColors[i];
                Button btn = laneGO.GetComponent<Button>();
                btn.targetGraphic = img;
                ColorBlock cb = btn.colors;
                cb.normalColor = Color.white;
                cb.highlightedColor = Color.white;
                cb.pressedColor = Color.white;
                cb.selectedColor = Color.white;
                cb.disabledColor = new Color(1f, 1f, 1f, 0.5f);
                btn.colors = cb;
                lanes[i] = btn;
            }
        }

        private void BuildSimonPanel(Transform parent, out TextMeshProUGUI title, out TextMeshProUGUI score,
            out Button quit, out Button[] pads)
        {
            title = CreateText("SimonTitle", parent, "Repete la sequence !", 40, FontStyles.Bold, TextAlignmentOptions.Center);
            SetRect(title.rectTransform, new Vector2(0.10f, 0.78f), new Vector2(0.90f, 0.92f), Vector2.zero, Vector2.zero);

            score = CreateText("SimonScore", parent, "0 / 0", 32, FontStyles.Bold, TextAlignmentOptions.Left);
            SetRect(score.rectTransform, new Vector2(0.06f, 0.84f), new Vector2(0.30f, 0.94f), Vector2.zero, Vector2.zero);

            quit = CreateButton("SimonQuitButton", parent, "Retour");
            SetRect(quit.GetComponent<RectTransform>(), new Vector2(0.79f, 0.85f), new Vector2(0.94f, 0.94f), Vector2.zero, Vector2.zero);

            GameObject grid = new("SimonPads", typeof(RectTransform));
            grid.transform.SetParent(parent, false);
            RectTransform gridRT = grid.GetComponent<RectTransform>();
            SetRect(gridRT, new Vector2(0.5f, 0.42f), new Vector2(0.5f, 0.42f), new Vector2(0.5f, 0.5f), new Vector2(680f, 680f));

            GridLayoutGroup gridLayout = grid.AddComponent<GridLayoutGroup>();
            gridLayout.cellSize = new Vector2(310f, 310f);
            gridLayout.spacing = new Vector2(28f, 28f);
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = 2;
            gridLayout.childAlignment = TextAnchor.MiddleCenter;

            pads = new Button[4];
            for (int i = 0; i < 4; i++)
            {
                GameObject padGO = new($"Pad_{i}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                padGO.transform.SetParent(grid.transform, false);

                Image img = padGO.GetComponent<Image>();
                img.color = SimonPadIdle[i];

                Button btn = padGO.GetComponent<Button>();
                btn.targetGraphic = img;
                ColorBlock cb = btn.colors;
                cb.normalColor = Color.white;
                cb.highlightedColor = Color.white;
                cb.pressedColor = Color.white;
                cb.selectedColor = Color.white;
                cb.disabledColor = new Color(1f, 1f, 1f, 0.5f);
                btn.colors = cb;

                pads[i] = btn;
            }
        }

        private void BuildWantBubble()
        {
            GameObject go = new("WantThoughtBubble", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(canvas.transform, false);

            _wantBubble = (RectTransform)go.transform;
            _wantBubble.anchorMin = _wantBubble.anchorMax = new Vector2(0.5f, 0.5f);
            _wantBubble.pivot = new Vector2(0.5f, 0.5f);
            _wantBubble.sizeDelta = new Vector2(170f, 130f);

            _wantBubbleImage = go.GetComponent<Image>();
            _wantBubbleImage.sprite = GetSpeechBubbleSprite();
            _wantBubbleImage.color = new Color(1f, 1f, 1f, 0.95f);
            _wantBubbleImage.raycastTarget = false;
            if (_wantBubbleImage.sprite == null)
                _wantBubbleImage.color = new Color(1f, 1f, 1f, 0.92f);

            GameObject iconGO = new("Icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            iconGO.transform.SetParent(_wantBubble, false);
            RectTransform iconRT = (RectTransform)iconGO.transform;
            iconRT.anchorMin = iconRT.anchorMax = new Vector2(0.5f, 0.55f);
            iconRT.pivot = new Vector2(0.5f, 0.5f);
            iconRT.sizeDelta = new Vector2(96f, 96f);

            _wantBubbleIcon = iconGO.GetComponent<Image>();
            _wantBubbleIcon.preserveAspect = true;
            _wantBubbleIcon.raycastTarget = false;

            _wantBubble.gameObject.SetActive(false);
        }

        private void UpdateWantBubble()
        {
            TamagotchiManager mgr = TamagotchiManager.Instance;
            if (mgr == null || _wantBubble == null) return;

            Sprite icon = GetMiniGameIcon(mgr.WantedMiniGame);
            if (icon != null && _wantBubbleIcon != null)
            {
                _wantBubbleIcon.sprite = icon;
                _wantBubbleIcon.gameObject.SetActive(true);
            }
            else if (_wantBubbleIcon != null)
            {
                _wantBubbleIcon.gameObject.SetActive(false);
            }

            _wantBubble.SetAsLastSibling();
            PositionWantBubble();
        }

        private void PositionWantBubble()
        {
            if (_wantBubble == null || canvas == null || fluffTarget == null) return;

            Camera cam = _mainCamera != null ? _mainCamera : Camera.main;
            if (cam == null) return;

            Vector3 worldPos = fluffTarget.position + wantBubbleWorldOffset;
            Renderer r = fluffTarget.GetComponentInChildren<Renderer>();
            if (r != null)
                worldPos = r.bounds.center + new Vector3(wantBubbleWorldOffset.x, r.bounds.extents.y + wantBubbleWorldOffset.y, wantBubbleWorldOffset.z);

            Vector2 screenPos = RectTransformUtility.WorldToScreenPoint(cam, worldPos);
            RectTransform canvasRT = canvas.transform as RectTransform;
            Camera uiCam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            if (canvasRT != null && RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRT, screenPos, uiCam, out Vector2 local))
                _wantBubble.anchoredPosition = local;
        }

        private Sprite GetMiniGameIcon(MiniGameType type)
        {
            Button src = type switch
            {
                MiniGameType.Memory => memoryButton,
                MiniGameType.Math   => calculButton,
                MiniGameType.Simon  => simonButton,
                MiniGameType.Puzzle => puzzleButton,
                MiniGameType.Guitar => guitarButton,
                _ => null
            };
            if (src == null) return null;
            Image img = src.GetComponent<Image>();
            return img != null ? img.sprite : null;
        }

        private static Sprite GetSpeechBubbleSprite()
        {
#if UNITY_EDITOR
            Object[] assets = UnityEditor.AssetDatabase.LoadAllAssetsAtPath("Assets/Art/Icons/SpeechBubbles.png");
            for (int i = 0; i < assets.Length; i++)
            {
                if (assets[i] is Sprite sprite && sprite.name == "SpeechBubbles_Thinking")
                    return sprite;
            }
#endif
            return null;
        }

        private void ReturnToMainScene()
        {
            if (TamagotchiManager.Instance != null)
                TamagotchiManager.Instance.SaveGame();

            SceneManager.LoadScene(mainSceneName);
        }

        private static bool CanLaunchMiniGame()
        {
            TamagotchiManager manager = TamagotchiManager.Instance;
            return manager == null || (!manager.IsSleeping && !manager.IsInAction);
        }

        private static void EnsureManager()
        {
            if (TamagotchiManager.Instance != null) return;
            new GameObject("GameManager").AddComponent<TamagotchiManager>();
        }

        private static void EnsureEventSystem()
        {
            if (EventSystem.current != null) return;
            GameObject eventSystem = new("EventSystem", typeof(EventSystem));
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        private static GameObject CreatePanel(string name, Transform parent, Color bgColor)
        {
            Image image = CreateImage(name, parent, bgColor);
            image.raycastTarget = true;
            return image.gameObject;
        }

        private static Image CreateImage(string name, Transform parent, Color color)
        {
            GameObject go = new(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            Image image = go.GetComponent<Image>();
            image.color = color;
            Stretch(image.rectTransform);
            return image;
        }

        private static TextMeshProUGUI CreateText(string name, Transform parent, string text, float fontSize,
            FontStyles fontStyle, TextAlignmentOptions alignment)
        {
            GameObject go = new(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            TextMeshProUGUI label = go.GetComponent<TextMeshProUGUI>();
            label.text = text;
            label.fontSize = fontSize;
            label.fontStyle = fontStyle;
            label.color = WhiteText;
            label.alignment = alignment;
            label.raycastTarget = false;
            label.enableWordWrapping = false;
            return label;
        }

        private static Button CreateButton(string name, Transform parent, string text)
        {
            GameObject go = new(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);

            Image image = go.GetComponent<Image>();
            image.color = ButtonNormal;

            Button button = go.GetComponent<Button>();
            button.targetGraphic = image;
            ColorBlock colors = button.colors;
            colors.normalColor      = ButtonNormal;
            colors.highlightedColor = new Color(1f, 0.9f, 0.52f);
            colors.pressedColor     = ButtonPressed;
            colors.selectedColor    = ButtonNormal;
            colors.disabledColor    = new Color(0.55f, 0.55f, 0.55f, 0.8f);
            button.colors = colors;

            LayoutElement layout = go.GetComponent<LayoutElement>();
            layout.preferredHeight = 92f;
            layout.preferredWidth  = 420f;

            TextMeshProUGUI label = CreateText("Label", go.transform, text, 34, FontStyles.Bold, TextAlignmentOptions.Center);
            label.color = ButtonText;
            Stretch(label.rectTransform);

            return button;
        }

        private static void Stretch(RectTransform rect)
        {
            SetRect(rect, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero);
        }

        private static void SetRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 sizeDelta)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = sizeDelta;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            if (anchorMin == anchorMax)
                rect.sizeDelta = sizeDelta;
        }
    }
}
