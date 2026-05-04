using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TamagoStitch
{
    /// <summary>
    /// Mini-jeu Puzzle : reconstituer une image découpée en N×N pièces.
    /// L'image est chargée au hasard depuis Assets/Art/Sprites/Games/Puzzles.
    /// Le nombre de pièces s'adapte au slicing du sprite (3×3 = 9 pièces, etc.).
    /// Aucune case vide : un tap sélectionne une pièce, un second tap l'échange
    /// avec une autre pièce. Les pièces sont libres d'être permutées.
    /// </summary>
    public class PuzzleMiniGame : MonoBehaviour
    {
        [Header("UI principale (masquee pendant le jeu)")]
        [SerializeField] private GameObject statsPanel;
        [SerializeField] private GameObject actionPanel;
        [SerializeField] private GameObject statusLabel;
        [SerializeField] private GameObject stitchGO;

        [Header("UI Puzzle")]
        [SerializeField] private GameObject       puzzlePanel;
        [SerializeField] private Image            background;
        [SerializeField] private TextMeshProUGUI  titleLabel;
        [SerializeField] private TextMeshProUGUI  movesLabel;
        [SerializeField] private Button           quitButton;
        [SerializeField] private RectTransform    gridContent;

        private const string PuzzleAssetFolder = "Assets/Art/Sprites/Games/Puzzles";
        private const float  GridAreaPx        = 660f;
        private const float  CellSpacingPx     = 8f;
        private const float  FinishDelay       = 2.5f;
        private const float  SelectedScale     = 1.08f;
        private const float  SwapFlashDuration = 0.18f;

        private static readonly Color PuzzleBgColor    = new(0.30f, 0.20f, 0.40f);
        private static readonly Color TileTintNormal   = Color.white;
        private static readonly Color TileTintSelected = new(1.00f, 0.95f, 0.55f);
        private static readonly Color TileTintSwapped  = new(0.85f, 0.95f, 1.00f);
        private static readonly Color TileTintSolved   = new(0.55f, 0.95f, 0.55f);

        public bool IsPlaying { get; private set; }

        private readonly List<Button>          _tiles      = new();
        private readonly List<Image>           _tileImages = new();
        private readonly List<Sprite>          _sprites    = new();
        private readonly List<int>             _values     = new();

        private GridLayoutGroup _gridLayout;
        private int   _side;
        private int   _cellCount;
        private int   _selectedIndex = -1;
        private int   _swaps;
        private bool  _finished;
        private bool  _completionAwarded;
        private Color _originalBgColor;

        public void Configure(
            GameObject statsPanel,
            GameObject actionPanel,
            GameObject statusLabel,
            GameObject stitchGO,
            GameObject puzzlePanel,
            Image background,
            TextMeshProUGUI titleLabel,
            TextMeshProUGUI movesLabel,
            Button quitButton,
            RectTransform gridContent)
        {
            this.statsPanel  = statsPanel;
            this.actionPanel = actionPanel;
            this.statusLabel = statusLabel;
            this.stitchGO    = stitchGO;
            this.puzzlePanel = puzzlePanel;
            this.background  = background;
            this.titleLabel  = titleLabel;
            this.movesLabel  = movesLabel;
            this.quitButton  = quitButton;
            this.gridContent = gridContent;
        }

        public void EnterPlay()
        {
            var mgr = TamagotchiManager.Instance;
            if (mgr == null || mgr.IsSleeping || mgr.IsInAction) return;
            if (!HasRequiredUI()) return;

            if (!LoadRandomPuzzle())
            {
                Debug.LogWarning($"PuzzleMiniGame: aucune image trouvée dans {PuzzleAssetFolder}.");
                return;
            }

            IsPlaying = true;
            _finished = false;
            _completionAwarded = false;
            _selectedIndex = -1;

            if (stitchGO == null)
            {
                var s = GameObject.Find("Fluff");
                if (s != null) stitchGO = s;
            }

            _originalBgColor = background.color;
            background.color = background.sprite != null ? Color.white : PuzzleBgColor;

            if (statsPanel)  statsPanel.SetActive(false);
            if (actionPanel) actionPanel.SetActive(false);
            if (statusLabel) statusLabel.SetActive(false);
            if (stitchGO)    stitchGO.SetActive(false);
            puzzlePanel.SetActive(true);

            quitButton.onClick.RemoveAllListeners();
            quitButton.onClick.AddListener(ExitPlay);

            BuildTiles();
            ResetSolved();
            Scramble(ScrambleSwapsFor(_cellCount));
            _swaps = 0;
            UpdateMovesLabel();
            if (titleLabel)
            {
                titleLabel.text = "Reconstitue l'image !";
                titleLabel.fontSize = 36f;
            }
            RefreshTiles();
        }

        public void ExitPlay()
        {
            if (!IsPlaying) return;
            IsPlaying = false;
            _selectedIndex = -1;

            if (background) background.color = _originalBgColor;
            if (statsPanel)  statsPanel.SetActive(true);
            if (actionPanel) actionPanel.SetActive(true);
            if (statusLabel) statusLabel.SetActive(true);
            if (stitchGO)    stitchGO.SetActive(true);
            if (puzzlePanel) puzzlePanel.SetActive(false);

            CancelInvoke();
            StopAllCoroutines();
        }

        // ── Chargement de l'image ───────────────────────────────

        private bool LoadRandomPuzzle()
        {
            _sprites.Clear();
#if UNITY_EDITOR
            string[] guids = UnityEditor.AssetDatabase.FindAssets("t:Texture2D", new[] { PuzzleAssetFolder });
            if (guids == null || guids.Length == 0) return false;

            string chosen = UnityEditor.AssetDatabase.GUIDToAssetPath(guids[Random.Range(0, guids.Length)]);
            Object[] subAssets = UnityEditor.AssetDatabase.LoadAllAssetsAtPath(chosen);
            foreach (Object o in subAssets)
                if (o is Sprite s) _sprites.Add(s);
#endif
            if (_sprites.Count == 0) return false;

            // Tri par suffixe numérique du nom (Puzzle_01_0, _1, ..., _8) : ordre déterministe.
            _sprites.Sort((a, b) => ParseSuffixIndex(a.name).CompareTo(ParseSuffixIndex(b.name)));

            int side = Mathf.RoundToInt(Mathf.Sqrt(_sprites.Count));
            if (side * side != _sprites.Count)
            {
                Debug.LogWarning($"PuzzleMiniGame: {_sprites.Count} pieces n'est pas un carre parfait.");
                _sprites.Clear();
                return false;
            }
            _side = side;
            _cellCount = _sprites.Count;
            return true;
        }

        private static int ParseSuffixIndex(string spriteName)
        {
            int u = spriteName.LastIndexOf('_');
            if (u < 0 || u >= spriteName.Length - 1) return 0;
            int.TryParse(spriteName.Substring(u + 1), out int idx);
            return idx;
        }

        private static int ScrambleSwapsFor(int cellCount) => Mathf.Max(cellCount, 4);

        private static int TargetSwapsFor(int cellCount)   => Mathf.Max(cellCount / 2, 2);

        // ── Construction des tuiles (rebuild si _side change) ──

        private void BuildTiles()
        {
            ClearTiles();
            EnsureGridLayout();

            float cell = (GridAreaPx - CellSpacingPx * (_side - 1)) / _side;
            _gridLayout.cellSize        = new Vector2(cell, cell);
            _gridLayout.spacing         = new Vector2(CellSpacingPx, CellSpacingPx);
            _gridLayout.constraint      = GridLayoutGroup.Constraint.FixedColumnCount;
            _gridLayout.constraintCount = _side;
            _gridLayout.childAlignment  = TextAnchor.MiddleCenter;
            _gridLayout.startCorner     = GridLayoutGroup.Corner.UpperLeft;
            _gridLayout.startAxis       = GridLayoutGroup.Axis.Horizontal;

            for (int i = 0; i < _cellCount; i++)
            {
                int idx = i;

                GameObject tileGO = new($"Tile_{i}",
                    typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                tileGO.transform.SetParent(gridContent, false);

                Image img = tileGO.GetComponent<Image>();
                img.color = TileTintNormal;
                img.preserveAspect = true;
                UiShapeFactory.AddShadow(tileGO, new Color(0f, 0f, 0f, 0.22f), new Vector2(0f, -5f));

                Button btn = tileGO.GetComponent<Button>();
                btn.targetGraphic = img;
                ColorBlock cb = btn.colors;
                cb.normalColor      = Color.white;
                cb.highlightedColor = Color.white;
                cb.pressedColor     = new Color(0.85f, 0.85f, 0.85f);
                cb.selectedColor    = Color.white;
                cb.disabledColor    = new Color(1f, 1f, 1f, 0.4f);
                btn.colors = cb;
                btn.onClick.AddListener(() => OnTileClick(idx));

                _tiles.Add(btn);
                _tileImages.Add(img);
            }
        }

        private void EnsureGridLayout()
        {
            if (_gridLayout != null) return;
            _gridLayout = gridContent.GetComponent<GridLayoutGroup>()
                          ?? gridContent.gameObject.AddComponent<GridLayoutGroup>();
        }

        private void ClearTiles()
        {
            for (int i = 0; i < _tiles.Count; i++)
                if (_tiles[i] != null) Destroy(_tiles[i].gameObject);
            _tiles.Clear();
            _tileImages.Clear();
        }

        // ── Logique de jeu ──────────────────────────────────────

        private void ResetSolved()
        {
            _values.Clear();
            for (int i = 0; i < _cellCount; i++) _values.Add(i);
        }

        private void Scramble(int swapCount)
        {
            for (int n = 0; n < swapCount; n++)
            {
                int a = Random.Range(0, _cellCount);
                int b = Random.Range(0, _cellCount - 1);
                if (b >= a) b++;
                (_values[a], _values[b]) = (_values[b], _values[a]);
            }
            if (IsSolved()) Scramble(swapCount); // securité : on n'accepte pas un brassage qui retombe sur la solution
        }

        private void OnTileClick(int i)
        {
            if (!IsPlaying || _finished) return;
            if (i < 0 || i >= _cellCount) return;

            if (_selectedIndex == -1)
            {
                _selectedIndex = i;
                ApplySelectionVisual(i, true);
                return;
            }

            if (_selectedIndex == i)
            {
                ApplySelectionVisual(i, false);
                _selectedIndex = -1;
                return;
            }

            int a = _selectedIndex;
            int b = i;
            (_values[a], _values[b]) = (_values[b], _values[a]);
            ApplySelectionVisual(a, false);
            _selectedIndex = -1;
            _swaps++;
            UpdateMovesLabel();
            RefreshTiles();
            StartCoroutine(SwapFeedback(a, b));

            if (IsSolved())
            {
                _finished = true;
                FinishGame();
            }
        }

        private bool IsSolved()
        {
            for (int i = 0; i < _cellCount; i++)
                if (_values[i] != i) return false;
            return true;
        }

        private void RefreshTiles()
        {
            for (int i = 0; i < _cellCount; i++)
            {
                int spriteIdx = _values[i];
                Image img = _tileImages[i];
                img.sprite = _sprites[spriteIdx];
                if (_finished) img.color = TileTintSolved;
                else if (_selectedIndex == i) img.color = TileTintSelected;
                else img.color = TileTintNormal;

                if (_tiles[i] != null)
                    _tiles[i].interactable = IsPlaying && !_finished;
            }
        }

        private void ApplySelectionVisual(int i, bool selected)
        {
            if (i < 0 || i >= _tiles.Count || _tiles[i] == null) return;
            RectTransform rt = _tiles[i].GetComponent<RectTransform>();
            if (rt != null) rt.localScale = selected ? Vector3.one * SelectedScale : Vector3.one;

            Image img = _tileImages[i];
            if (img != null && !_finished)
                img.color = selected ? TileTintSelected : TileTintNormal;
        }

        private IEnumerator SwapFeedback(int a, int b)
        {
            FlashTile(a, TileTintSwapped);
            FlashTile(b, TileTintSwapped);
            yield return new WaitForSeconds(SwapFlashDuration);
            if (_finished) yield break;
            if (a >= 0 && a < _tileImages.Count && _tileImages[a] != null) _tileImages[a].color = TileTintNormal;
            if (b >= 0 && b < _tileImages.Count && _tileImages[b] != null) _tileImages[b].color = TileTintNormal;
        }

        private void FlashTile(int i, Color color)
        {
            if (i < 0 || i >= _tileImages.Count || _tileImages[i] == null) return;
            _tileImages[i].color = color;
        }

        private void UpdateMovesLabel()
        {
            if (movesLabel) movesLabel.text = $"Coups : {_swaps}";
        }

        private void FinishGame()
        {
            if (!TryReserveCompletionAward()) return;

            float quality = Mathf.Clamp01((float)TargetSwapsFor(_cellCount) / Mathf.Max(_swaps, 1));

            var mgr = TamagotchiManager.Instance;
            if (mgr != null) mgr.CompleteMiniGame(quality);

            RefreshTiles();

            string msg = quality switch
            {
                >= 0.85f => $"Champion !\n{_swaps} coups",
                >= 0.6f  => $"Bravo !\n{_swaps} coups",
                >= 0.3f  => $"Bien joue !\n{_swaps} coups",
                _        => $"Termine !\n{_swaps} coups"
            };

            if (titleLabel)
            {
                titleLabel.text = msg;
                titleLabel.fontSize = 38f;
            }

            CancelInvoke(nameof(ExitPlay));
            Invoke(nameof(ExitPlay), FinishDelay);
        }

        private bool TryReserveCompletionAward()
        {
            if (_completionAwarded) return false;
            _completionAwarded = true;
            return true;
        }

        private bool HasRequiredUI()
        {
            if (puzzlePanel != null && background != null && quitButton != null && gridContent != null)
                return true;

            Debug.LogWarning("PuzzleMiniGame is missing UI references.");
            return false;
        }
    }
}
