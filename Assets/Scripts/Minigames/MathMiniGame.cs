using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace TamagoStitch
{
    /// <summary>
    /// Mini-jeu Calcul : additions et soustractions simples.
    /// Un chiffre manquant dans l'opération, 4 cartes-réponses en bas.
    /// Glisser la bonne carte dans le trou.
    /// </summary>
    public class MathMiniGame : MonoBehaviour
    {
        [Header("UI principale (masquée pendant le jeu)")]
        [SerializeField] private GameObject statsPanel;
        [SerializeField] private GameObject actionPanel;
        [SerializeField] private GameObject statusLabel;
        [SerializeField] private GameObject stitchGO;

        [Header("UI Calcul")]
        [SerializeField] private GameObject       mathPanel;
        [SerializeField] private Image             background;
        [SerializeField] private TextMeshProUGUI   questionLabel;
        [SerializeField] private TextMeshProUGUI   scoreLabel;
        [SerializeField] private TextMeshProUGUI   feedbackLabel;
        [SerializeField] private Button            quitButton;
        [SerializeField] private RectTransform     dropZone;
        [SerializeField] private Image             dropZoneImage;
        [SerializeField] private RectTransform     answersContent;
        [SerializeField] private RectTransform     canvasRect;

        // ── Constantes ──────────────────────────────────────────

        private const int TotalRounds    = 5;
        private const int AnswerCount    = 4;

        private static readonly Color MathBgColor     = new(0.18f, 0.47f, 0.68f);
        private static readonly Color TopBarColor     = new(0.12f, 0.34f, 0.50f, 0.96f);
        private static readonly Color BoardFrameColor = new(0.98f, 0.93f, 0.72f, 0.98f);
        private static readonly Color BoardInnerColor = new(0.22f, 0.56f, 0.47f, 0.98f);
        private static readonly Color AnswerTrayColor = new(0.10f, 0.29f, 0.46f, 0.94f);
        private static readonly Color CardColor       = new(1.00f, 0.94f, 0.74f);
        private static readonly Color CardCorrect     = new(0.28f, 0.78f, 0.45f);
        private static readonly Color CardWrong       = new(0.93f, 0.42f, 0.38f);
        private static readonly Color DropZoneNormal  = new(1.00f, 0.84f, 0.36f, 0.98f);

        // ── State ────────────────────────────────────────────────

        public bool IsPlaying { get; private set; }

        private int _round;
        private int _score;
        private int _correctAnswer;
        private int _missingPos;
        private bool _waitingForNext;
        private bool _completionAwarded;
        private float _scaleFactor = 1f;

        private Color  _originalBgColor;
        private Sprite _roundedSprite;
        private RectTransform _equationBoard;
        private RectTransform _answerTray;
        private Image _feedbackBadge;

        private readonly List<GameObject> _answerCards = new();
        private readonly List<GameObject> _equationParts = new();

        // ─────────────────────────────────────────────────────────

        private void Awake()
        {
            _roundedSprite = CreateRoundedRect();
        }

        public void Configure(
            GameObject statsPanel,
            GameObject actionPanel,
            GameObject statusLabel,
            GameObject stitchGO,
            GameObject mathPanel,
            Image background,
            TextMeshProUGUI questionLabel,
            TextMeshProUGUI scoreLabel,
            TextMeshProUGUI feedbackLabel,
            Button quitButton,
            RectTransform dropZone,
            Image dropZoneImage,
            RectTransform answersContent,
            RectTransform canvasRect)
        {
            this.statsPanel = statsPanel;
            this.actionPanel = actionPanel;
            this.statusLabel = statusLabel;
            this.stitchGO = stitchGO;
            this.mathPanel = mathPanel;
            this.background = background;
            this.questionLabel = questionLabel;
            this.scoreLabel = scoreLabel;
            this.feedbackLabel = feedbackLabel;
            this.quitButton = quitButton;
            this.dropZone = dropZone;
            this.dropZoneImage = dropZoneImage != null ? dropZoneImage : dropZone != null ? dropZone.GetComponent<Image>() : null;
            this.answersContent = answersContent;
            this.canvasRect = canvasRect;
        }

        // ── Entrée / Sortie ─────────────────────────────────────

        public void EnterPlay()
        {
            var mgr = TamagotchiManager.Instance;
            if (mgr == null || mgr.IsSleeping || mgr.IsInAction) return;
            if (!HasRequiredUI()) return;

            IsPlaying = true;

            if (stitchGO == null)
            {
                var s = GameObject.Find("Fluff");
                if (s != null) stitchGO = s;
            }
            if (canvasRect == null)
            {
                var c = Object.FindAnyObjectByType<Canvas>();
                if (c) canvasRect = c.GetComponent<RectTransform>();
            }

            // Récupérer le scale factor du CanvasScaler
            var scaler = canvasRect != null ? canvasRect.GetComponent<CanvasScaler>() : null;
            var canvas = canvasRect != null ? canvasRect.GetComponent<Canvas>() : null;
            _scaleFactor = canvas != null ? canvas.scaleFactor : 1f;

            _originalBgColor = background.color;
            background.color = background.sprite != null ? Color.white : MathBgColor;

            if (statsPanel)  statsPanel.SetActive(false);
            if (actionPanel) actionPanel.SetActive(false);
            if (statusLabel) statusLabel.SetActive(false);
            if (stitchGO) stitchGO.SetActive(false);
            mathPanel.SetActive(true);
            PrepareFinalChrome();

            quitButton.onClick.RemoveAllListeners();
            quitButton.onClick.AddListener(ExitPlay);

            _round = 0;
            _score = 0;
            _waitingForNext = false;
            _completionAwarded = false;
            UpdateScoreLabel();

            if (feedbackLabel)
            {
                feedbackLabel.text = "Glisse la bonne tuile dans la case magique";
                feedbackLabel.fontSize = 28f;
                feedbackLabel.color = new Color(0.16f, 0.28f, 0.38f);
            }
            if (_feedbackBadge) _feedbackBadge.color = new Color(1f, 0.96f, 0.82f, 0.95f);
            if (questionLabel) questionLabel.gameObject.SetActive(false);

            GenerateRound();
        }

        public void ExitPlay()
        {
            if (!IsPlaying) return;
            IsPlaying = false;

            if (background) background.color = _originalBgColor;
            if (statsPanel)  statsPanel.SetActive(true);
            if (actionPanel) actionPanel.SetActive(true);
            if (statusLabel) statusLabel.SetActive(true);
            if (stitchGO) stitchGO.SetActive(true);
            if (mathPanel) mathPanel.SetActive(false);

            ClearAnswerCards();
            ClearEquation();
            CancelInvoke();
            StopAllCoroutines();
        }

        // ── Génération d'un problème ────────────────────────────

        private void GenerateRound()
        {
            if (mathPanel == null || answersContent == null || dropZone == null) return;

            if (_round >= TotalRounds)
            {
                FinishGame();
                return;
            }

            _waitingForNext = false;
            ClearAnswerCards();
            ClearEquation();

            if (feedbackLabel)
            {
                feedbackLabel.text = "Glisse la bonne tuile dans la case magique";
                feedbackLabel.fontSize = 28f;
                feedbackLabel.color = new Color(0.16f, 0.28f, 0.38f);
            }
            if (_feedbackBadge) _feedbackBadge.color = new Color(1f, 0.96f, 0.82f, 0.95f);

            bool isAddition = Random.value > 0.4f;

            int a, b, result;
            if (isAddition)
            {
                a = Random.Range(1, 10);
                b = Random.Range(1, 10);
                result = a + b;
            }
            else
            {
                a = Random.Range(4, 15);
                b = Random.Range(1, a);
                result = a - b;
            }

            _missingPos = Random.Range(0, 3);
            _correctAnswer = _missingPos switch { 0 => a, 1 => b, _ => result };

            string op = isAddition ? "+" : "−";
            string[] parts = {
                _missingPos == 0 ? "" : a.ToString(),
                op,
                _missingPos == 1 ? "" : b.ToString(),
                "=",
                _missingPos == 2 ? "" : result.ToString()
            };
            int missingPartIdx = _missingPos switch { 0 => 0, 1 => 2, _ => 4 };

            BuildEquation(parts, missingPartIdx);

            if (dropZoneImage)
            {
                dropZoneImage.color = DropZoneNormal;
                UiShapeFactory.ApplyRounded(dropZoneImage, 16);
            }

            // Générer 4 réponses (dont la bonne)
            var answers = new HashSet<int> { _correctAnswer };
            while (answers.Count < AnswerCount)
            {
                int offset = Random.Range(-3, 4);
                if (offset == 0) offset = Random.value > 0.5f ? 1 : -1;
                int wrong = _correctAnswer + offset;
                if (wrong >= 0 && wrong <= 20)
                    answers.Add(wrong);
            }

            var shuffled = new List<int>(answers);
            for (int i = shuffled.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (shuffled[i], shuffled[j]) = (shuffled[j], shuffled[i]);
            }

            for (int i = 0; i < shuffled.Count; i++)
                CreateAnswerCard(shuffled[i]);
        }

        // ── Équation visuelle ───────────────────────────────────

        private void BuildEquation(string[] parts, int missingPartIdx)
        {
            Transform boardParent = _equationBoard != null ? _equationBoard : mathPanel.transform;

            var boardGO = new GameObject("EquationInnerBoard", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            boardGO.transform.SetParent(boardParent, false);
            var boardImg = boardGO.GetComponent<Image>();
            boardImg.sprite = _roundedSprite;
            boardImg.color = BoardInnerColor;
            UiShapeFactory.ApplyRounded(boardImg, 22);
            UiShapeFactory.AddOutline(boardGO, new Color(1f, 1f, 1f, 0.20f), new Vector2(3f, -3f));
            var boardRT = boardGO.GetComponent<RectTransform>();
            boardRT.anchorMin = new Vector2(0.05f, 0.08f);
            boardRT.anchorMax = new Vector2(0.95f, 0.92f);
            boardRT.offsetMin = Vector2.zero;
            boardRT.offsetMax = Vector2.zero;
            _equationParts.Add(boardGO);

            var eqGO = new GameObject("EquationRow", typeof(RectTransform));
            eqGO.transform.SetParent(boardGO.transform, false);
            var eqRT = eqGO.GetComponent<RectTransform>();
            eqRT.anchorMin = new Vector2(0.04f, 0.28f);
            eqRT.anchorMax = new Vector2(0.96f, 0.78f);
            eqRT.offsetMin = Vector2.zero;
            eqRT.offsetMax = Vector2.zero;

            var hlg = eqGO.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing          = 8f;
            hlg.childAlignment   = TextAnchor.MiddleCenter;
            hlg.childForceExpandWidth  = false;
            hlg.childForceExpandHeight = false;

            _equationParts.Add(eqGO);

            RectTransform dropSlotRT = null;

            // Tailles : nombres = large, opérateurs = étroit, zone cible = fixe
            for (int i = 0; i < parts.Length; i++)
            {
                bool isOperator = (i == 1 || i == 3); // +/- et =
                bool isMissing  = (i == missingPartIdx);

                if (isMissing)
                {
                    var phGO = new GameObject("DropSlot", typeof(RectTransform), typeof(CanvasRenderer));
                    phGO.transform.SetParent(eqGO.transform, false);
                    var phImg = phGO.AddComponent<Image>();
                    phImg.color = Color.clear;
                    phImg.raycastTarget = false;
                    dropSlotRT = phGO.GetComponent<RectTransform>();

                    var phLE = phGO.AddComponent<LayoutElement>();
                    phLE.preferredWidth = 108f;
                    phLE.minWidth       = 108f;
                    phLE.preferredHeight = 108f;
                    phLE.minHeight       = 108f;

                    _equationParts.Add(phGO);
                }
                else
                {
                    var partGO = new GameObject($"Part_{i}", typeof(RectTransform), typeof(CanvasRenderer));
                    partGO.transform.SetParent(eqGO.transform, false);
                    var tmp = partGO.AddComponent<TextMeshProUGUI>();
                    tmp.text          = parts[i];
                    tmp.fontSize      = 68f;
                    tmp.color         = new Color(1f, 0.98f, 0.89f);
                    tmp.alignment     = TextAlignmentOptions.Center;
                    tmp.fontStyle     = FontStyles.Bold;
                    tmp.raycastTarget = false;

                    var le = partGO.AddComponent<LayoutElement>();
                    if (isOperator)
                    {
                        le.preferredWidth = 58f;
                        le.minWidth       = 58f;
                        le.preferredHeight = 120f;
                    }
                    else
                    {
                        le.preferredWidth = 92f;
                        le.minWidth       = 72f;
                        le.flexibleWidth  = 1f;
                        le.preferredHeight = 120f;
                    }

                    _equationParts.Add(partGO);
                }
            }

            if (dropSlotRT != null)
                StartCoroutine(PositionDropZone(dropSlotRT));
        }

        private IEnumerator PositionDropZone(RectTransform dropSlot)
        {
            yield return null;
            yield return null; // 2 frames pour layout

            if (dropZone == null || dropSlot == null) yield break;

            // Utiliser la position world — fonctionne quel que soit le scale
            dropZone.position = dropSlot.position;
            dropZone.sizeDelta = new Vector2(112f, 112f);
        }

        private void ClearEquation()
        {
            foreach (var go in _equationParts)
                if (go != null) DestroyGenerated(go);
            _equationParts.Clear();
        }

        // ── Cartes-réponses ─────────────────────────────────────

        private void CreateAnswerCard(int value)
        {
            var cardGO = new GameObject($"Answer_{value}", typeof(RectTransform), typeof(CanvasRenderer));
            cardGO.transform.SetParent(answersContent, false);

            var img = cardGO.AddComponent<Image>();
            img.sprite = _roundedSprite;
            img.color  = CardColor;
            UiShapeFactory.ApplyRounded(img, 18);
            UiShapeFactory.AddShadow(cardGO, new Color(0f, 0f, 0f, 0.24f), new Vector2(0f, -7f));

            GameObject shineGO = new("AnswerShine", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            shineGO.transform.SetParent(cardGO.transform, false);
            Image shine = shineGO.GetComponent<Image>();
            shine.color = new Color(1f, 1f, 1f, 0.28f);
            shine.raycastTarget = false;
            UiShapeFactory.ApplyRounded(shine, 14);
            RectTransform shineRT = shine.rectTransform;
            shineRT.anchorMin = new Vector2(0.12f, 0.62f);
            shineRT.anchorMax = new Vector2(0.88f, 0.90f);
            shineRT.offsetMin = Vector2.zero;
            shineRT.offsetMax = Vector2.zero;

            Button button = cardGO.AddComponent<Button>();
            button.targetGraphic = img;
            button.onClick.AddListener(() => SubmitAnswer(value, cardGO));

            var layout = cardGO.AddComponent<LayoutElement>();
            layout.preferredWidth = 124f;
            layout.preferredHeight = 124f;

            var labelGO = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer));
            labelGO.transform.SetParent(cardGO.transform, false);
            var tmp = labelGO.AddComponent<TextMeshProUGUI>();
            tmp.text          = value.ToString();
            tmp.fontSize      = 46f;
            tmp.color         = new Color(0.10f, 0.12f, 0.23f);
            tmp.alignment     = TextAlignmentOptions.Center;
            tmp.fontStyle     = FontStyles.Bold;
            tmp.raycastTarget = false;
            var tmpRT = tmp.rectTransform;
            tmpRT.anchorMin = Vector2.zero;
            tmpRT.anchorMax = Vector2.one;
            tmpRT.offsetMin = Vector2.zero;
            tmpRT.offsetMax = Vector2.zero;

            var dragger = cardGO.AddComponent<MathCardDragger>();
            dragger.Init(this, value, dropZone);

            _answerCards.Add(cardGO);
        }

        private void ClearAnswerCards()
        {
            foreach (var go in _answerCards)
                if (go != null) DestroyGenerated(go);
            _answerCards.Clear();
        }

        private static void DestroyGenerated(GameObject go)
        {
            if (Application.isPlaying) UnityEngine.Object.Destroy(go);
            else UnityEngine.Object.DestroyImmediate(go);
        }

        // ── Drop réponse ────────────────────────────────────────

        public void OnAnswerDropped(int value, GameObject cardGO)
        {
            SubmitAnswer(value, cardGO);
        }

        private void SubmitAnswer(int value, GameObject cardGO)
        {
            if (!IsPlaying) return;
            if (_waitingForNext) return;
            _waitingForNext = true;
            SetAnswerCardsInteractable(false);

            bool correct = value == _correctAnswer;
            var img = cardGO != null ? cardGO.GetComponent<Image>() : null;

            if (correct)
            {
                _score++;
                if (img) img.color = CardCorrect;
                if (feedbackLabel)
                {
                    feedbackLabel.color = CardCorrect;
                    feedbackLabel.text = "Bravo !  +1 etoile";
                }
                if (_feedbackBadge) _feedbackBadge.color = new Color(0.84f, 1f, 0.80f, 0.96f);
            }
            else
            {
                if (img) img.color = CardWrong;
                HighlightCorrectAnswer();
                if (feedbackLabel)
                {
                    feedbackLabel.color = CardWrong;
                    feedbackLabel.text = $"Presque ! C'etait {_correctAnswer}";
                }
                if (_feedbackBadge) _feedbackBadge.color = new Color(1f, 0.84f, 0.80f, 0.96f);
            }

            UpdateScoreLabel();
            _round++;
            StartCoroutine(NextRoundDelay());
        }

        private IEnumerator NextRoundDelay()
        {
            yield return new WaitForSeconds(1.5f);
            GenerateRound();
        }

        private void UpdateScoreLabel()
        {
            if (scoreLabel) scoreLabel.text = $"{_score} / {TotalRounds}";
        }

        // ── Fin de partie ───────────────────────────────────────

        private void FinishGame()
        {
            if (!TryReserveCompletionAward()) return;

            ClearAnswerCards();
            ClearEquation();

            float quality = CalculateQuality(_score);
            var mgr = TamagotchiManager.Instance;
            if (mgr != null) mgr.CompleteMiniGame(quality);

            string msg = quality switch
            {
                >= 0.8f => $"Super !\n{_score}/{TotalRounds} !",
                >= 0.6f => $"Bien !\n{_score}/{TotalRounds}",
                >= 0.4f => $"Pas mal !\n{_score}/{TotalRounds}",
                _       => $"Continue !\n{_score}/{TotalRounds}"
            };

            if (feedbackLabel)
            {
                feedbackLabel.color = new Color(0.95f, 0.95f, 0.95f);
                feedbackLabel.text = msg;
                feedbackLabel.fontSize = 36f;
            }
            if (_feedbackBadge) _feedbackBadge.color = new Color(1f, 0.82f, 0.34f, 0.98f);

            Invoke(nameof(ExitPlay), 2.5f);
        }

        private bool TryReserveCompletionAward()
        {
            if (_completionAwarded) return false;
            _completionAwarded = true;
            return true;
        }

        private static float CalculateQuality(int score)
        {
            return TotalRounds > 0 ? Mathf.Clamp01((float)score / TotalRounds) : 0f;
        }

        private void SetAnswerCardsInteractable(bool interactable)
        {
            foreach (var go in _answerCards)
            {
                if (go == null) continue;
                Button button = go.GetComponent<Button>();
                if (button != null) button.interactable = interactable;

                MathCardDragger dragger = go.GetComponent<MathCardDragger>();
                if (dragger != null) dragger.enabled = interactable;
            }
        }

        private void HighlightCorrectAnswer()
        {
            foreach (var go in _answerCards)
            {
                if (go == null) continue;
                if (!TryReadAnswerValue(go, out int value) || value != _correctAnswer) continue;

                Image image = go.GetComponent<Image>();
                if (image != null) image.color = CardCorrect;
            }
        }

        private static bool TryReadAnswerValue(GameObject go, out int value)
        {
            value = 0;
            if (go == null) return false;
            string name = go.name;
            const string prefix = "Answer_";
            return name.StartsWith(prefix) && int.TryParse(name.Substring(prefix.Length), out value);
        }

        private void PrepareFinalChrome()
        {
            if (mathPanel == null) return;

            _equationBoard = mathPanel.transform.Find("MathEquationBoard") as RectTransform;
            _answerTray = mathPanel.transform.Find("MathAnswerTray") as RectTransform;

            StyleImage(mathPanel.GetComponent<Image>(), MathBgColor, 18);
            Transform topBar = mathPanel.transform.Find("MathTopBar");
            StyleImage(topBar?.GetComponent<Image>(), TopBarColor, 22);
            StyleImage(_equationBoard != null ? _equationBoard.GetComponent<Image>() : null, BoardFrameColor, 24);
            StyleImage(_answerTray != null ? _answerTray.GetComponent<Image>() : null, AnswerTrayColor, 24);

            if (topBar is RectTransform topBarRT)
            {
                topBarRT.anchorMin = new Vector2(0.04f, 0.82f);
                topBarRT.anchorMax = new Vector2(0.96f, 0.96f);
                topBarRT.offsetMin = Vector2.zero;
                topBarRT.offsetMax = Vector2.zero;
            }

            if (_equationBoard != null)
            {
                _equationBoard.anchorMin = new Vector2(0.08f, 0.38f);
                _equationBoard.anchorMax = new Vector2(0.92f, 0.70f);
                _equationBoard.offsetMin = Vector2.zero;
                _equationBoard.offsetMax = Vector2.zero;
                UiShapeFactory.AddShadow(_equationBoard.gameObject, new Color(0f, 0f, 0f, 0.22f), new Vector2(0f, -8f));
            }

            if (_answerTray != null)
            {
                _answerTray.anchorMin = new Vector2(0.12f, 0.06f);
                _answerTray.anchorMax = new Vector2(0.88f, 0.21f);
                _answerTray.offsetMin = Vector2.zero;
                _answerTray.offsetMax = Vector2.zero;
                UiShapeFactory.AddShadow(_answerTray.gameObject, new Color(0f, 0f, 0f, 0.24f), new Vector2(0f, -7f));
            }

            if (answersContent != null)
            {
                answersContent.SetParent(mathPanel.transform, false);
                answersContent.anchorMin = new Vector2(0.16f, 0.08f);
                answersContent.anchorMax = new Vector2(0.84f, 0.19f);
                answersContent.offsetMin = Vector2.zero;
                answersContent.offsetMax = Vector2.zero;
            }

            if (feedbackLabel != null)
            {
                _feedbackBadge = EnsureFeedbackBadge();
                feedbackLabel.rectTransform.anchorMin = new Vector2(0.14f, 0.25f);
                feedbackLabel.rectTransform.anchorMax = new Vector2(0.86f, 0.33f);
                feedbackLabel.rectTransform.offsetMin = Vector2.zero;
                feedbackLabel.rectTransform.offsetMax = Vector2.zero;
                feedbackLabel.alignment = TextAlignmentOptions.Center;
                feedbackLabel.transform.SetAsLastSibling();
            }

            if (dropZoneImage != null)
            {
                if (dropZone != null)
                    dropZone.sizeDelta = new Vector2(112f, 112f);

                dropZoneImage.sprite = _roundedSprite;
                dropZoneImage.color = DropZoneNormal;
                UiShapeFactory.ApplyRounded(dropZoneImage, 16);
                UiShapeFactory.AddOutline(dropZoneImage.gameObject, new Color(1f, 1f, 1f, 0.70f), new Vector2(3f, -3f));
            }
        }

        private void StyleImage(Image image, Color color, int radius)
        {
            if (image == null) return;
            image.sprite = _roundedSprite;
            image.color = color;
            UiShapeFactory.ApplyRounded(image, radius);
        }

        private Image EnsureFeedbackBadge()
        {
            Transform existing = mathPanel.transform.Find("MathFeedbackBadge");
            GameObject badgeGO = existing != null
                ? existing.gameObject
                : new GameObject("MathFeedbackBadge", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));

            if (existing == null)
                badgeGO.transform.SetParent(mathPanel.transform, false);

            Image image = badgeGO.GetComponent<Image>();
            image.sprite = _roundedSprite;
            image.color = new Color(1f, 0.96f, 0.82f, 0.95f);
            image.raycastTarget = false;
            UiShapeFactory.ApplyRounded(image, 18);
            UiShapeFactory.AddOutline(badgeGO, new Color(0.84f, 0.58f, 0.20f, 0.82f), new Vector2(2f, -2f));

            RectTransform rt = badgeGO.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.14f, 0.25f);
            rt.anchorMax = new Vector2(0.86f, 0.33f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return image;
        }

        private bool HasRequiredUI()
        {
            if (mathPanel != null && background != null && quitButton != null && dropZone != null && answersContent != null)
                return true;

            Debug.LogWarning("MathMiniGame is missing UI references.");
            return false;
        }

        // ── Utilitaires ─────────────────────────────────────────

        private static Sprite CreateRoundedRect()
        {
            const int size = 32;
            const int r = 6;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                bool inside = true;
                if (x < r && y < r)
                    inside = Vector2.Distance(new Vector2(x, y), new Vector2(r, r)) <= r;
                else if (x >= size - r && y < r)
                    inside = Vector2.Distance(new Vector2(x, y), new Vector2(size - r - 1, r)) <= r;
                else if (x < r && y >= size - r)
                    inside = Vector2.Distance(new Vector2(x, y), new Vector2(r, size - r - 1)) <= r;
                else if (x >= size - r && y >= size - r)
                    inside = Vector2.Distance(new Vector2(x, y), new Vector2(size - r - 1, size - r - 1)) <= r;

                tex.SetPixel(x, y, inside ? Color.white : Color.clear);
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }
    }

    /// <summary>
    /// Drag & drop simplifié : utilise eventData.delta pour le mouvement
    /// (pas d'offset, pas de conversion de coordonnées → pas de décalage).
    /// </summary>
    public class MathCardDragger : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        private MathMiniGame  _game;
        private int           _value;
        private RectTransform _dropZone;

        private RectTransform _rt;
        private Transform     _originalParent;
        private int           _originalSiblingIndex;
        private Vector2       _originalAnchoredPos;
        private Vector2       _originalSizeDelta;
        private bool          _dropped;
        private Canvas        _canvas;

        public void Init(MathMiniGame game, int value, RectTransform dropZone)
        {
            _game     = game;
            _value    = value;
            _dropZone = dropZone;
        }

        private void Awake()
        {
            _rt = GetComponent<RectTransform>();
        }

        private void Start()
        {
            _canvas = GetComponentInParent<Canvas>();
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            _dropped = false;
            _originalParent       = transform.parent;
            _originalSiblingIndex = transform.GetSiblingIndex();
            _originalAnchoredPos  = _rt.anchoredPosition;
            _originalSizeDelta    = _rt.sizeDelta;

            // Trouver le canvas root
            if (_canvas == null) _canvas = GetComponentInParent<Canvas>();
            var rootCanvas = _canvas.rootCanvas;

            // Reparenter au canvas root pour passer par-dessus tout
            transform.SetParent(rootCanvas.transform, true);
            transform.SetAsLastSibling();

            // Fixer la taille (le layout l'a peut-être changée)
            _rt.sizeDelta = new Vector2(124f, 124f);

            GetComponent<Image>().raycastTarget = false;
        }

        public void OnDrag(PointerEventData eventData)
        {
            // Utiliser delta / scaleFactor — méthode la plus fiable
            float scale = 1f;
            if (_canvas != null && _canvas.rootCanvas != null)
                scale = _canvas.rootCanvas.scaleFactor;

            _rt.anchoredPosition += eventData.delta / scale;

            // Highlight la dropzone
            if (_dropZone != null)
            {
                bool over = RectTransformUtility.RectangleContainsScreenPoint(
                    _dropZone, eventData.position, eventData.pressEventCamera);
                var dzImg = _dropZone.GetComponent<Image>();
                if (dzImg) dzImg.color = over
                    ? new Color(0.46f, 0.86f, 0.58f, 0.98f)
                    : new Color(1.00f, 0.84f, 0.36f, 0.98f);
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            GetComponent<Image>().raycastTarget = true;

            bool onDrop = _dropZone != null &&
                RectTransformUtility.RectangleContainsScreenPoint(
                    _dropZone, eventData.position, eventData.pressEventCamera);

            if (onDrop && !_dropped)
            {
                _dropped = true;
                // Snapper sur le centre exact de la dropzone (via world position)
                _rt.sizeDelta = new Vector2(112f, 112f);
                transform.SetParent(_dropZone.parent, true);
                _rt.position = _dropZone.position;

                _game.OnAnswerDropped(_value, gameObject);
            }
            else
            {
                // Retourner à la position d'origine
                transform.SetParent(_originalParent, false);
                transform.SetSiblingIndex(_originalSiblingIndex);
                _rt.anchoredPosition = _originalAnchoredPos;
                _rt.sizeDelta = _originalSizeDelta;
            }
        }
    }
}
