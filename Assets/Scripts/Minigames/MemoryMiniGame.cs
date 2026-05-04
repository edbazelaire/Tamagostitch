using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TamagoStitch
{
    /// <summary>
    /// Mini-jeu Memory : retourner des cartes par paires.
    /// Grille 4×3 = 6 paires. Bonheur augmente selon le score.
    /// </summary>
    public class MemoryMiniGame : MonoBehaviour
    {
        [Header("UI principale (masquée pendant le jeu)")]
        [SerializeField] private GameObject statsPanel;
        [SerializeField] private GameObject actionPanel;
        [SerializeField] private GameObject statusLabel;
        [SerializeField] private GameObject stitchGO;

        [Header("UI Memory")]
        [SerializeField] private GameObject       memoryPanel;
        [SerializeField] private Image             background;
        [SerializeField] private TextMeshProUGUI   titleLabel;
        [SerializeField] private TextMeshProUGUI   attemptsLabel;
        [SerializeField] private Button            quitButton;
        [SerializeField] private RectTransform     gridContent;

        // ── Constantes ──────────────────────────────────────────

        private const int Cols = 4;
        private const int Rows = 3;
        private const int PairCount = (Cols * Rows) / 2; // 6

        private static readonly Color CardBackColor  = new(0.24f, 0.28f, 0.46f);
        private static readonly Color MatchedOverlay = new(0.3f, 0.95f, 0.4f, 0.3f);
        private static readonly Color MemoryBgColor  = new(0.15f, 0.25f, 0.45f);

        private static readonly Color[] PairColors =
        {
            new(0.95f, 0.30f, 0.30f),  // rouge
            new(0.30f, 0.75f, 0.95f),  // bleu
            new(0.95f, 0.85f, 0.25f),  // jaune
            new(0.40f, 0.90f, 0.45f),  // vert
            new(0.90f, 0.45f, 0.90f),  // violet
            new(1.00f, 0.60f, 0.20f),  // orange
        };

        // ── State ────────────────────────────────────────────────

        public bool IsPlaying { get; private set; }

        private int[]  _cardValues;      // index couleur pour chaque carte
        private bool[] _flipped;         // face visible ?
        private bool[] _matched;         // paire trouvée ?

        private int  _firstFlipped  = -1;
        private int  _secondFlipped = -1;
        private bool _checking;          // en train de vérifier une paire
        private bool _completionAwarded;
        private int  _attempts;
        private int  _pairsFound;

        private readonly List<GameObject> _cardGOs   = new();
        private readonly List<Image>      _cardImgs  = new();
        private readonly List<Image>      _cardIcons = new();

        private Color  _originalBgColor;
        private Sprite _circleSprite;

        // ─────────────────────────────────────────────────────────

        private void Awake()
        {
            _circleSprite = UiShapeFactory.GetCircleSprite();
        }

        public void Configure(
            GameObject statsPanel,
            GameObject actionPanel,
            GameObject statusLabel,
            GameObject stitchGO,
            GameObject memoryPanel,
            Image background,
            TextMeshProUGUI titleLabel,
            TextMeshProUGUI attemptsLabel,
            Button quitButton,
            RectTransform gridContent)
        {
            this.statsPanel = statsPanel;
            this.actionPanel = actionPanel;
            this.statusLabel = statusLabel;
            this.stitchGO = stitchGO;
            this.memoryPanel = memoryPanel;
            this.background = background;
            this.titleLabel = titleLabel;
            this.attemptsLabel = attemptsLabel;
            this.quitButton = quitButton;
            this.gridContent = gridContent;
        }

        // ── Entrée / Sortie ─────────────────────────────────────

        public void EnterPlay()
        {
            var mgr = TamagotchiManager.Instance;
            if (mgr == null || mgr.IsSleeping || mgr.IsInAction) return;
            if (!HasRequiredUI()) return;

            IsPlaying = true;

            // Fallbacks
            if (stitchGO == null)
            {
                var s = GameObject.Find("Fluff");
                if (s != null) stitchGO = s;
            }

            _originalBgColor = background.color;
            background.color = background.sprite != null ? Color.white : MemoryBgColor;

            if (statsPanel)  statsPanel.SetActive(false);
            if (actionPanel) actionPanel.SetActive(false);
            if (statusLabel) statusLabel.SetActive(false);
            if (stitchGO) stitchGO.SetActive(false);
            memoryPanel.SetActive(true);

            quitButton.onClick.RemoveAllListeners();
            quitButton.onClick.AddListener(ExitPlay);

            // Reset
            _attempts   = 0;
            _pairsFound = 0;
            _firstFlipped  = -1;
            _secondFlipped = -1;
            _checking      = false;
            _completionAwarded = false;

            if (titleLabel)    titleLabel.text    = "Memory !";
            if (attemptsLabel) attemptsLabel.text = "Essais : 0";

            GenerateCards();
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
            if (memoryPanel) memoryPanel.SetActive(false);

            ClearCards();
            CancelInvoke();
            StopAllCoroutines();
        }

        // ── Génération des cartes ───────────────────────────────

        private void GenerateCards()
        {
            if (gridContent == null) return;

            ClearCards();

            // Créer les paires et mélanger
            int total = Cols * Rows;
            _cardValues = new int[total];
            _flipped    = new bool[total];
            _matched    = new bool[total];

            for (int i = 0; i < PairCount; i++)
            {
                _cardValues[i * 2]     = i;
                _cardValues[i * 2 + 1] = i;
            }
            ShuffleArray(_cardValues);

            // Créer les GameObjects
            for (int i = 0; i < total; i++)
            {
                int idx = i;

                var cardGO = new GameObject($"Card_{i}", typeof(RectTransform), typeof(CanvasRenderer));
                cardGO.transform.SetParent(gridContent, false);

                // Fond de la carte
                var cardImg = cardGO.AddComponent<Image>();
                cardImg.color = CardBackColor;
                UiShapeFactory.ApplyRounded(cardImg, 12);
                UiShapeFactory.AddShadow(cardGO, new Color(0f, 0f, 0f, 0.24f), new Vector2(0f, -5f));

                GameObject shineGO = new("CardShine", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                shineGO.transform.SetParent(cardGO.transform, false);
                Image shine = shineGO.GetComponent<Image>();
                shine.color = new Color(1f, 1f, 1f, 0.13f);
                shine.raycastTarget = false;
                UiShapeFactory.ApplyRounded(shine, 10);
                RectTransform shineRT = shine.rectTransform;
                shineRT.anchorMin = new Vector2(0.12f, 0.64f);
                shineRT.anchorMax = new Vector2(0.88f, 0.90f);
                shineRT.offsetMin = Vector2.zero;
                shineRT.offsetMax = Vector2.zero;

                // Bouton
                var btn = cardGO.AddComponent<Button>();
                var cs  = btn.colors;
                cs.normalColor      = CardBackColor;
                cs.highlightedColor = CardBackColor * 1.2f;
                cs.pressedColor     = CardBackColor * 0.8f;
                cs.disabledColor    = new Color(0.13f, 0.14f, 0.20f, 0.75f);
                btn.colors = cs;
                btn.onClick.AddListener(() => OnCardClick(idx));

                // Icône (cercle coloré, caché au début)
                var iconGO = new GameObject("Icon", typeof(RectTransform), typeof(CanvasRenderer));
                iconGO.transform.SetParent(cardGO.transform, false);
                var iconImg = iconGO.AddComponent<Image>();
                iconImg.sprite        = _circleSprite;
                iconImg.color         = PairColors[_cardValues[i]];
                iconImg.raycastTarget = false;

                var iconRT = iconImg.rectTransform;
                iconRT.anchorMin = new Vector2(0.15f, 0.15f);
                iconRT.anchorMax = new Vector2(0.85f, 0.85f);
                iconRT.offsetMin = Vector2.zero;
                iconRT.offsetMax = Vector2.zero;
                iconGO.SetActive(false);

                _cardGOs.Add(cardGO);
                _cardImgs.Add(cardImg);
                _cardIcons.Add(iconImg);
            }
        }

        private void ClearCards()
        {
            foreach (var go in _cardGOs)
                if (go != null) DestroyGenerated(go);
            _cardGOs.Clear();
            _cardImgs.Clear();
            _cardIcons.Clear();
        }

        private static void DestroyGenerated(GameObject go)
        {
            if (Application.isPlaying) UnityEngine.Object.Destroy(go);
            else UnityEngine.Object.DestroyImmediate(go);
        }

        // ── Clic sur une carte ──────────────────────────────────

        private void OnCardClick(int index)
        {
            if (!IsPlaying) return;
            if (_checking) return;
            if (index < 0 || index >= _cardGOs.Count) return;
            if (_flipped[index] || _matched[index]) return;

            // Retourner la carte
            StartCoroutine(FlipCard(index, true));
            _flipped[index] = true;
            RefreshCardInteractivity();

            if (_firstFlipped < 0)
            {
                _firstFlipped = index;
            }
            else
            {
                _secondFlipped = index;
                _attempts++;
                if (attemptsLabel) attemptsLabel.text = $"Essais : {_attempts}";

                // Vérifier la paire
                _checking = true;
                RefreshCardInteractivity();

                if (_cardValues[_firstFlipped] == _cardValues[_secondFlipped])
                {
                    // Paire trouvée !
                    StartCoroutine(MatchFound(_firstFlipped, _secondFlipped));
                }
                else
                {
                    // Pas de paire — retourner après un délai
                    StartCoroutine(NoMatch(_firstFlipped, _secondFlipped));
                }
            }
        }

        // ── Animations ──────────────────────────────────────────

        private IEnumerator FlipCard(int index, bool faceUp)
        {
            var rt = _cardGOs[index].GetComponent<RectTransform>();
            var img = _cardImgs[index];
            var icon = _cardIcons[index];

            // Phase 1 : rétrécir horizontalement
            float t = 0f;
            while (t < 0.12f)
            {
                t += Time.deltaTime;
                float scaleX = Mathf.Lerp(1f, 0.05f, t / 0.12f);
                rt.localScale = new Vector3(scaleX, 1f, 1f);
                yield return null;
            }

            // Changer l'apparence
            if (faceUp)
            {
                img.color = new Color(0.98f, 0.94f, 0.84f);
                icon.gameObject.SetActive(true);
            }
            else
            {
                img.color = CardBackColor;
                icon.gameObject.SetActive(false);
            }

            // Phase 2 : agrandir horizontalement
            t = 0f;
            while (t < 0.12f)
            {
                t += Time.deltaTime;
                float scaleX = Mathf.Lerp(0.05f, 1f, t / 0.12f);
                rt.localScale = new Vector3(scaleX, 1f, 1f);
                yield return null;
            }
            rt.localScale = Vector3.one;
        }

        private IEnumerator MatchFound(int a, int b)
        {
            yield return new WaitForSeconds(0.4f);
            if (!IsPlaying || a >= _cardGOs.Count || b >= _cardGOs.Count) yield break;

            _matched[a] = true;
            _matched[b] = true;

            // Highlight vert
            _cardImgs[a].color = new Color(0.70f, 0.95f, 0.70f);
            _cardImgs[b].color = new Color(0.70f, 0.95f, 0.70f);

            // Petit scale punch
            StartCoroutine(ScalePunch(_cardGOs[a].GetComponent<RectTransform>()));
            StartCoroutine(ScalePunch(_cardGOs[b].GetComponent<RectTransform>()));

            _pairsFound++;
            _firstFlipped  = -1;
            _secondFlipped = -1;
            _checking      = false;
            if (titleLabel) titleLabel.text = "Paire trouvee !";
            RefreshCardInteractivity();

            // Toutes les paires trouvées ?
            if (_pairsFound >= PairCount)
            {
                yield return new WaitForSeconds(0.5f);
                FinishGame();
            }
        }

        private IEnumerator NoMatch(int a, int b)
        {
            yield return new WaitForSeconds(0.8f);
            if (!IsPlaying || a >= _cardGOs.Count || b >= _cardGOs.Count) yield break;

            // Retourner les deux cartes
            StartCoroutine(FlipCard(a, false));
            StartCoroutine(FlipCard(b, false));
            _flipped[a] = false;
            _flipped[b] = false;

            yield return new WaitForSeconds(0.3f);

            _firstFlipped  = -1;
            _secondFlipped = -1;
            _checking      = false;
            if (titleLabel) titleLabel.text = "Reessaie !";
            RefreshCardInteractivity();
        }

        private IEnumerator ScalePunch(RectTransform rt)
        {
            float t = 0f;
            while (t < 0.3f)
            {
                t += Time.deltaTime;
                float s = 1f + 0.2f * Mathf.Sin(t / 0.3f * Mathf.PI);
                rt.localScale = Vector3.one * s;
                yield return null;
            }
            rt.localScale = Vector3.one;
        }

        // ── Fin de partie ───────────────────────────────────────

        private void FinishGame()
        {
            if (!TryReserveCompletionAward()) return;

            // Score : moins d'essais = meilleur (6 paires, minimum 6 essais)
            // perfect = 6, bon = 9, moyen = 12, mauvais = 15+
            float quality = CalculateQuality(_attempts);

            var mgr = TamagotchiManager.Instance;
            if (mgr != null)
            {
                // La recompense suit la qualite de la partie.
                mgr.CompleteMiniGame(quality);
            }

            string msg = quality switch
            {
                >= 0.9f => $"Parfait !\n{_attempts} essais !",
                >= 0.6f => $"Tres bien !\n{_attempts} essais",
                >= 0.3f => $"Pas mal !\n{_attempts} essais",
                _       => $"Bravo !\n{_attempts} essais"
            };

            if (titleLabel) titleLabel.text = msg;
            RefreshCardInteractivity();

            Invoke(nameof(ExitPlay), 2.5f);
        }

        private bool TryReserveCompletionAward()
        {
            if (_completionAwarded) return false;
            _completionAwarded = true;
            return true;
        }

        private static float CalculateQuality(int attempts)
        {
            return Mathf.Clamp01(1f - (attempts - PairCount) / 12f);
        }

        private void RefreshCardInteractivity()
        {
            for (int i = 0; i < _cardGOs.Count; i++)
            {
                Button button = _cardGOs[i] != null ? _cardGOs[i].GetComponent<Button>() : null;
                if (button == null) continue;

                bool hasState = _flipped != null && _matched != null && i < _flipped.Length && i < _matched.Length;
                button.interactable = IsPlaying
                    && !_checking
                    && !_completionAwarded
                    && hasState
                    && !_flipped[i]
                    && !_matched[i];
            }
        }

        private bool HasRequiredUI()
        {
            if (memoryPanel != null && background != null && quitButton != null && gridContent != null)
                return true;

            Debug.LogWarning("MemoryMiniGame is missing UI references.");
            return false;
        }

        // ── Utilitaires ─────────────────────────────────────────

        private static void ShuffleArray(int[] arr)
        {
            for (int i = arr.Length - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (arr[i], arr[j]) = (arr[j], arr[i]);
            }
        }

        private static Sprite CreateCircle()
        {
            const int size = 64;
            var tex    = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var center = new Vector2(size / 2f, size / 2f);
            float r    = size / 2f - 2f;

            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), center);
                tex.SetPixel(x, y, dist <= r ? Color.white : Color.clear);
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }
    }
}
