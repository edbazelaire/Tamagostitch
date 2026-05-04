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

        private static readonly Color MathBgColor    = new(0.20f, 0.36f, 0.58f);
        private static readonly Color MemoryBgColor  = new(0.14f, 0.22f, 0.40f);
        private static readonly Color SimonBgColor   = new(0.11f, 0.12f, 0.24f);
        private static readonly Color GuitarBgColor  = new(0.10f, 0.10f, 0.17f);
        private static readonly Color PuzzleBgColor  = new(0.31f, 0.20f, 0.42f);
        private static readonly Color WhiteText      = new(0.96f, 0.97f, 1f);
        private static readonly Color ButtonNormal   = new(0.95f, 0.82f, 0.42f);
        private static readonly Color ButtonPressed  = new(0.82f, 0.62f, 0.24f);
        private static readonly Color ButtonText     = new(0.12f, 0.12f, 0.18f);
        private static readonly Color CardShadow     = new(0.03f, 0.03f, 0.07f, 0.36f);
        private static readonly Color CardStroke     = new(1f, 1f, 1f, 0.34f);
        private static readonly Color HeaderFill     = new(0.08f, 0.09f, 0.15f, 0.42f);
        private static readonly Color PlaySurface    = new(1f, 0.96f, 0.86f, 0.12f);
        private static readonly Color[] GameCardColors =
        {
            new(0.98f, 0.63f, 0.54f),
            new(0.54f, 0.74f, 0.98f),
            new(0.66f, 0.86f, 0.56f),
            new(0.78f, 0.62f, 0.94f),
            new(0.96f, 0.78f, 0.40f)
        };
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
        private PuzzleMiniGame _puzzleMiniGame;
        private Canvas         _frontCanvas;
        private Button         _backButton;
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
            bool playing = RefreshBackButtonVisibility();

            TamagotchiManager mgr = TamagotchiManager.Instance;
            if (!playing && mgr != null && !mgr.HasWantedMiniGame)
                mgr.RequestWantedMiniGame();

            if (_wantBubble != null)
            {
                bool shouldShow = !playing && mgr != null && mgr.HasWantedMiniGame;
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
                || (_guitarMiniGame != null && _guitarMiniGame.IsPlaying)
                || (_puzzleMiniGame != null && _puzzleMiniGame.IsPlaying);
        }

        private void ResolveSceneRefs()
        {
            if (canvas == null) canvas = FindAnyObjectByType<Canvas>();
            if (canvas == null)
            {
                ValidateResolvedReferences();
                return;
            }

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
            if (gamesContainer == null)
            {
                ValidateResolvedReferences();
                return;
            }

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

            ValidateResolvedReferences();
        }

        private void ValidateResolvedReferences()
        {
            if (canvas == null)
                Debug.LogWarning($"{nameof(GameRoomController)} needs a Canvas in the GameRoom scene.", this);
            if (gamesContainer == null)
                Debug.LogWarning($"{nameof(GameRoomController)} needs a Games container in the GameRoom scene.", this);
            if (background == null)
                Debug.LogWarning($"{nameof(GameRoomController)} could not resolve the Background image.", this);
            if (memoryButton == null || calculButton == null || simonButton == null || puzzleButton == null || guitarButton == null)
                Debug.LogWarning($"{nameof(GameRoomController)} could not resolve every GameRoom launch button.", this);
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
            StylePanelBackdrop(memoryPanel, new Color(0.30f, 0.42f, 0.72f), MemoryBgColor, new Color(0.08f, 0.13f, 0.26f), GameCardColors[0]);
            BuildMemoryPanel(memoryPanel.transform,
                out TextMeshProUGUI memoryTitle,
                out TextMeshProUGUI attemptsLabel,
                out Button memoryQuit,
                out RectTransform memoryGrid);
            memoryPanel.SetActive(false);

            GameObject mathPanel = CreatePanel("MathPanel", canvas.transform, MathBgColor);
            StylePanelBackdrop(mathPanel, new Color(0.26f, 0.50f, 0.72f), MathBgColor, new Color(0.12f, 0.24f, 0.42f), GameCardColors[1]);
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
            StylePanelBackdrop(simonPanel, new Color(0.21f, 0.18f, 0.34f), SimonBgColor, new Color(0.07f, 0.07f, 0.15f), GameCardColors[2]);
            BuildSimonPanel(simonPanel.transform,
                out TextMeshProUGUI simonTitle,
                out TextMeshProUGUI simonScore,
                out Button simonQuit,
                out Button[] simonPads);
            simonPanel.SetActive(false);

            GameObject guitarPanel = CreatePanel("GuitarPanel", canvas.transform, GuitarBgColor);
            StylePanelBackdrop(guitarPanel, new Color(0.24f, 0.18f, 0.30f), GuitarBgColor, new Color(0.05f, 0.05f, 0.11f), GameCardColors[4]);
            BuildGuitarPanel(guitarPanel.transform,
                out TextMeshProUGUI guitarTitle,
                out TextMeshProUGUI guitarScore,
                out Button guitarQuit,
                out RectTransform guitarTrack,
                out RectTransform guitarHitZone,
                out Image guitarHitZoneImage,
                out Button[] guitarLanes);
            guitarPanel.SetActive(false);

            GameObject puzzlePanel = CreatePanel("PuzzlePanel", canvas.transform, PuzzleBgColor);
            StylePanelBackdrop(puzzlePanel, new Color(0.44f, 0.30f, 0.56f), PuzzleBgColor, new Color(0.20f, 0.12f, 0.30f), GameCardColors[3]);
            BuildPuzzlePanel(puzzlePanel.transform,
                out TextMeshProUGUI puzzleTitle,
                out TextMeshProUGUI puzzleMoves,
                out Button puzzleQuit,
                out RectTransform puzzleGrid);
            puzzlePanel.SetActive(false);

            _memoryMiniGame = gameObject.AddComponent<MemoryMiniGame>();
            _mathMiniGame   = gameObject.AddComponent<MathMiniGame>();
            _simonMiniGame  = gameObject.AddComponent<SimonMiniGame>();
            _guitarMiniGame = gameObject.AddComponent<GuitarMiniGame>();
            _puzzleMiniGame = gameObject.AddComponent<PuzzleMiniGame>();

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

            _puzzleMiniGame.Configure(
                menuRoot,
                null,
                null,
                null,
                puzzlePanel,
                puzzlePanel.GetComponent<Image>(),
                puzzleTitle,
                puzzleMoves,
                puzzleQuit,
                puzzleGrid);

            BuildBackButton();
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
                puzzleButton.onClick.AddListener(LaunchPuzzle);
            }
            if (guitarButton != null)
            {
                guitarButton.onClick.RemoveAllListeners();
                guitarButton.onClick.AddListener(LaunchGuitar);
            }
        }

        private void LaunchMemory()
        {
            if (!CanLaunchSelectedMiniGame() || _memoryMiniGame == null) return;
            ConsumeWantedIfMatches(MiniGameType.Memory);
            _memoryMiniGame.EnterPlay();
            RefreshBackButtonVisibility();
        }

        private void LaunchMath()
        {
            if (!CanLaunchSelectedMiniGame() || _mathMiniGame == null) return;
            ConsumeWantedIfMatches(MiniGameType.Math);
            _mathMiniGame.EnterPlay();
            RefreshBackButtonVisibility();
        }

        private void LaunchSimon()
        {
            if (!CanLaunchSelectedMiniGame() || _simonMiniGame == null) return;
            ConsumeWantedIfMatches(MiniGameType.Simon);
            _simonMiniGame.EnterPlay();
            RefreshBackButtonVisibility();
        }

        private void LaunchGuitar()
        {
            if (!CanLaunchSelectedMiniGame() || _guitarMiniGame == null) return;
            ConsumeWantedIfMatches(MiniGameType.Guitar);
            _guitarMiniGame.EnterPlay();
            RefreshBackButtonVisibility();
        }

        private void LaunchPuzzle()
        {
            if (!CanLaunchSelectedMiniGame() || _puzzleMiniGame == null) return;
            ConsumeWantedIfMatches(MiniGameType.Puzzle);
            _puzzleMiniGame.EnterPlay();
            RefreshBackButtonVisibility();
        }

        private bool CanLaunchSelectedMiniGame()
        {
            return !IsAnyMiniGamePlaying() && CanLaunchMiniGame();
        }

        private static bool ConsumeWantedIfMatches(MiniGameType played)
        {
            TamagotchiManager mgr = TamagotchiManager.Instance;
            return ConsumeWantedIfMatches(mgr, played);
        }

        private static bool ConsumeWantedIfMatches(TamagotchiManager mgr, MiniGameType played)
        {
            if (mgr == null || !mgr.HasWantedMiniGame) return false;
            if (mgr.WantedMiniGame != played) return false;

            mgr.ClearWantedMiniGame();
            return true;
        }

        private bool RefreshBackButtonVisibility()
        {
            bool playing = IsAnyMiniGamePlaying();
            bool shouldShow = !playing;
            if (_backButton != null && _backButton.gameObject.activeSelf != shouldShow)
                _backButton.gameObject.SetActive(shouldShow);
            return playing;
        }

        private void BuildBackButton()
        {
            _backButton = CreateButton("BackButton", canvas.transform, "Accueil");
            RectTransform rt = _backButton.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot     = new Vector2(0f, 1f);
            rt.sizeDelta = new Vector2(160f, 72f);
            rt.anchoredPosition = new Vector2(24f, -24f);

            LayoutElement le = _backButton.GetComponent<LayoutElement>();
            if (le != null) le.ignoreLayout = true;

            _backButton.onClick.AddListener(ReturnToMainScene);
            _backButton.gameObject.SetActive(false);
        }

        private void BuildMemoryPanel(Transform parent, out TextMeshProUGUI title, out TextMeshProUGUI attempts,
            out Button quit, out RectTransform grid)
        {
            CreateTopBar(parent, "MemoryTopBar", GameCardColors[0]);
            CreatePlaySurface(parent, "MemoryPlaySurface", new Vector2(0.5f, 0.48f), new Vector2(860f, 650f), new Color(0.04f, 0.07f, 0.16f, 0.30f));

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

        private void BuildPuzzlePanel(Transform parent, out TextMeshProUGUI title, out TextMeshProUGUI moves,
            out Button quit, out RectTransform grid)
        {
            CreateTopBar(parent, "PuzzleTopBar", GameCardColors[3]);
            CreatePlaySurface(parent, "PuzzlePlaySurface", new Vector2(0.5f, 0.42f), new Vector2(760f, 760f), new Color(0.08f, 0.04f, 0.12f, 0.28f));

            title = CreateText("PuzzleTitle", parent, "Remets dans l'ordre !", 40, FontStyles.Bold, TextAlignmentOptions.Center);
            SetRect(title.rectTransform, new Vector2(0.10f, 0.86f), new Vector2(0.90f, 0.97f), Vector2.zero, Vector2.zero);

            moves = CreateText("PuzzleMoves", parent, "Coups : 0", 30, FontStyles.Bold, TextAlignmentOptions.Left);
            SetRect(moves.rectTransform, new Vector2(0.06f, 0.84f), new Vector2(0.30f, 0.94f), Vector2.zero, Vector2.zero);

            quit = CreateButton("PuzzleQuitButton", parent, "Retour");
            SetRect(quit.GetComponent<RectTransform>(), new Vector2(0.79f, 0.85f), new Vector2(0.94f, 0.94f), Vector2.zero, Vector2.zero);

            GameObject gridGO = new("PuzzleGrid", typeof(RectTransform));
            gridGO.transform.SetParent(parent, false);
            grid = gridGO.GetComponent<RectTransform>();
            SetRect(grid, new Vector2(0.5f, 0.42f), new Vector2(0.5f, 0.42f), new Vector2(0.5f, 0.5f), new Vector2(660f, 660f));

            GridLayoutGroup gridLayout = gridGO.AddComponent<GridLayoutGroup>();
            gridLayout.cellSize = new Vector2(200f, 200f);
            gridLayout.spacing = new Vector2(14f, 14f);
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = 3;
            gridLayout.childAlignment = TextAnchor.MiddleCenter;
        }

        private void BuildMathPanel(Transform parent, out TextMeshProUGUI question, out TextMeshProUGUI score,
            out TextMeshProUGUI feedback, out Button quit, out RectTransform dropZone, out Image dropZoneImage,
            out RectTransform answersContent)
        {
            CreateTopBar(parent, "MathTopBar", GameCardColors[1]);
            CreatePlaySurface(parent, "MathEquationBoard", new Vector2(0.5f, 0.55f), new Vector2(800f, 420f), new Color(1f, 0.96f, 0.84f, 0.16f));
            CreatePlaySurface(parent, "MathAnswerTray", new Vector2(0.5f, 0.13f), new Vector2(720f, 160f), new Color(0.04f, 0.08f, 0.16f, 0.26f));

            question = CreateText("QuestionLabel", parent, "", 36, FontStyles.Bold, TextAlignmentOptions.Center);
            SetRect(question.rectTransform, new Vector2(0.20f, 0.72f), new Vector2(0.80f, 0.82f), Vector2.zero, Vector2.zero);

            score = CreateText("ScoreLabel", parent, "0 / 5", 32, FontStyles.Bold, TextAlignmentOptions.Left);
            SetRect(score.rectTransform, new Vector2(0.06f, 0.84f), new Vector2(0.30f, 0.94f), Vector2.zero, Vector2.zero);

            feedback = CreateText("FeedbackLabel", parent, "", 32, FontStyles.Bold, TextAlignmentOptions.Center);
            SetRect(feedback.rectTransform, new Vector2(0.30f, 0.75f), new Vector2(0.70f, 0.88f), Vector2.zero, Vector2.zero);

            quit = CreateButton("MathQuitButton", parent, "Retour");
            SetRect(quit.GetComponent<RectTransform>(), new Vector2(0.79f, 0.85f), new Vector2(0.94f, 0.94f), Vector2.zero, Vector2.zero);

            dropZoneImage = CreateImage("DropZone", parent, new Color(0.98f, 0.86f, 0.46f, 0.92f));
            dropZone = dropZoneImage.rectTransform;
            UiShapeFactory.ApplyRounded(dropZoneImage, 12);
            UiShapeFactory.AddShadow(dropZone.gameObject, new Color(0f, 0f, 0f, 0.20f), new Vector2(0f, -5f));
            UiShapeFactory.AddOutline(dropZone.gameObject, new Color(1f, 1f, 1f, 0.34f), new Vector2(2f, -2f));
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
            CreateTopBar(parent, "GuitarTopBar", GameCardColors[4]);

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
            UiShapeFactory.ApplyBackdrop(trackImg, new Color(0.18f, 0.13f, 0.28f), new Color(0.08f, 0.08f, 0.16f), new Color(0.03f, 0.03f, 0.08f), GameCardColors[4]);
            trackImg.color = new Color(1f, 1f, 1f, 0.92f);
            UiShapeFactory.AddShadow(trackGO, new Color(0f, 0f, 0f, 0.22f), new Vector2(0f, -8f));
            trackImg.raycastTarget = false;

            Color[] laneGlowColors =
            {
                new(0.90f, 0.32f, 0.32f, 0.12f),
                new(0.95f, 0.82f, 0.30f, 0.12f),
                new(0.40f, 0.85f, 0.50f, 0.12f)
            };
            for (int i = 0; i < 3; i++)
            {
                Image glow = CreateImage($"LaneGlow_{i}", trackArea, laneGlowColors[i]);
                glow.raycastTarget = false;
                SetRect(glow.rectTransform, new Vector2(i / 3f, 0f), new Vector2((i + 1f) / 3f, 1f), new Vector2(0.5f, 0.5f), Vector2.zero);
            }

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
            hitZone.sizeDelta = new Vector2(720f, 140f);
            hitZone.anchoredPosition = new Vector2(0f, 100f);
            hitZoneImage = hzGO.GetComponent<Image>();
            hitZoneImage.color = new Color(1f, 1f, 1f, 0.18f);
            hitZoneImage.raycastTarget = false;
            UiShapeFactory.ApplyRounded(hitZoneImage, 14);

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
                UiShapeFactory.ApplyRounded(img, 14);
                UiShapeFactory.AddShadow(laneGO, new Color(0f, 0f, 0f, 0.25f), new Vector2(0f, -5f));
                CreateInlineHighlight(laneGO.transform, "LaneHighlight", new Color(1f, 1f, 1f, 0.18f), new Vector2(0.10f, 0.62f), new Vector2(0.90f, 0.90f));
                Button btn = laneGO.GetComponent<Button>();
                btn.targetGraphic = img;
                ColorBlock cb = btn.colors;
                cb.normalColor = Color.white;
                cb.highlightedColor = Color.white;
                cb.pressedColor = Color.white;
                cb.selectedColor = Color.white;
                cb.disabledColor = new Color(1f, 1f, 1f, 0.5f);
                btn.colors = cb;
                TextMeshProUGUI label = CreateText("LaneLabel", laneGO.transform, (i + 1).ToString(), 40f, FontStyles.Bold, TextAlignmentOptions.Center);
                label.color = new Color(0.11f, 0.11f, 0.16f, 0.72f);
                Stretch(label.rectTransform);
                lanes[i] = btn;
            }
        }

        private void BuildSimonPanel(Transform parent, out TextMeshProUGUI title, out TextMeshProUGUI score,
            out Button quit, out Button[] pads)
        {
            CreateTopBar(parent, "SimonTopBar", GameCardColors[2]);
            CreatePlaySurface(parent, "SimonPlaySurface", new Vector2(0.5f, 0.42f), new Vector2(760f, 760f), new Color(1f, 1f, 1f, 0.08f));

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
                UiShapeFactory.ApplyRounded(img, 16);
                UiShapeFactory.AddShadow(padGO, new Color(0f, 0f, 0f, 0.24f), new Vector2(0f, -6f));
                CreateInlineHighlight(padGO.transform, "PadHighlight", new Color(1f, 1f, 1f, 0.16f), new Vector2(0.10f, 0.62f), new Vector2(0.90f, 0.92f));

                Button btn = padGO.GetComponent<Button>();
                btn.targetGraphic = img;
                ColorBlock cb = btn.colors;
                cb.normalColor = Color.white;
                cb.highlightedColor = Color.white;
                cb.pressedColor = Color.white;
                cb.selectedColor = Color.white;
                cb.disabledColor = new Color(1f, 1f, 1f, 0.5f);
                btn.colors = cb;

                TextMeshProUGUI label = CreateText("PadLabel", padGO.transform, (i + 1).ToString(), 54f, FontStyles.Bold, TextAlignmentOptions.Center);
                label.color = new Color(0.08f, 0.08f, 0.14f, 0.34f);
                Stretch(label.rectTransform);

                pads[i] = btn;
            }
        }

        private void BuildWantBubble()
        {
            GameObject go = new("WantThoughtBubble", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(canvas.transform, false);

            // Sub-canvas independant pour passer devant Fluff (sortingLayer=Character, order > 50).
            Canvas bubbleCanvas = go.AddComponent<Canvas>();
            bubbleCanvas.overrideSorting = true;
            bubbleCanvas.sortingLayerName = "Character";
            bubbleCanvas.sortingOrder = 51;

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

        private static void StylePanelBackdrop(GameObject panel, Color top, Color middle, Color bottom, Color accent)
        {
            if (panel == null) return;
            Image image = panel.GetComponent<Image>();
            if (image == null) return;

            UiShapeFactory.ApplyBackdrop(image, top, middle, bottom, accent);
            image.raycastTarget = true;
        }

        private static Image CreateTopBar(Transform parent, string name, Color accent)
        {
            Image topBar = CreateImage(name, parent, HeaderFill);
            UiShapeFactory.ApplyRounded(topBar, 18);
            topBar.color = HeaderFill;
            topBar.raycastTarget = false;
            SetRect(topBar.rectTransform, new Vector2(0.03f, 0.83f), new Vector2(0.97f, 0.975f), new Vector2(0.5f, 0.5f), Vector2.zero);

            Image stripe = CreateImage($"{name}Accent", topBar.transform, accent);
            stripe.raycastTarget = false;
            UiShapeFactory.ApplyRounded(stripe, 10);
            SetRect(stripe.rectTransform, new Vector2(0.04f, 0.02f), new Vector2(0.96f, 0.065f), new Vector2(0.5f, 0.5f), Vector2.zero);
            return topBar;
        }

        private static Image CreatePlaySurface(Transform parent, string name, Vector2 anchor, Vector2 size, Color fill)
        {
            Image surface = CreateImage(name, parent, fill);
            surface.raycastTarget = false;
            UiShapeFactory.ApplyRounded(surface, 20);
            UiShapeFactory.AddShadow(surface.gameObject, new Color(0f, 0f, 0f, 0.18f), new Vector2(0f, -8f));
            UiShapeFactory.AddOutline(surface.gameObject, new Color(1f, 1f, 1f, 0.12f), new Vector2(2f, -2f));
            SetRect(surface.rectTransform, anchor, anchor, new Vector2(0.5f, 0.5f), size);
            return surface;
        }

        private static Image CreateInlineHighlight(Transform parent, string name, Color color, Vector2 anchorMin, Vector2 anchorMax)
        {
            Image highlight = CreateImage(name, parent, color);
            highlight.raycastTarget = false;
            UiShapeFactory.ApplyRounded(highlight, 16);
            SetRect(highlight.rectTransform, anchorMin, anchorMax, new Vector2(0.5f, 0.5f), Vector2.zero);
            return highlight;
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
            UiShapeFactory.AddShadow(go, new Color(0f, 0f, 0f, 0.16f), new Vector2(0f, -2f));
            return label;
        }

        private static Button CreateButton(string name, Transform parent, string text)
        {
            GameObject go = new(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);

            Image image = go.GetComponent<Image>();
            image.color = ButtonNormal;
            UiShapeFactory.ApplyRounded(image, 12);
            UiShapeFactory.AddShadow(go, CardShadow, new Vector2(0f, -6f));
            UiShapeFactory.AddOutline(go, CardStroke, new Vector2(2f, -2f));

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
