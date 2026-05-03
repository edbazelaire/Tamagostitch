using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TamagoStitch
{
    /// <summary>
    /// Mini-jeu Guitare style "Guitar Hero" simplifié pour enfants.
    /// 3 lanes colorées, des notes descendent depuis le haut, le joueur tape
    /// sur le bouton de la lane quand la note entre dans la zone de hit.
    /// </summary>
    public class GuitarMiniGame : MonoBehaviour
    {
        [Header("UI principale (masquée pendant le jeu)")]
        [SerializeField] private GameObject statsPanel;
        [SerializeField] private GameObject actionPanel;
        [SerializeField] private GameObject statusLabel;
        [SerializeField] private GameObject stitchGO;

        [Header("UI Guitare")]
        [SerializeField] private GameObject       guitarPanel;
        [SerializeField] private Image            background;
        [SerializeField] private TextMeshProUGUI  titleLabel;
        [SerializeField] private TextMeshProUGUI  scoreLabel;
        [SerializeField] private Button           quitButton;
        [SerializeField] private RectTransform    trackArea;
        [SerializeField] private RectTransform    hitZone;
        [SerializeField] private Image            hitZoneImage;
        [SerializeField] private Button[]         laneButtons;

        private const int   LaneCount         = 3;
        private const int   TotalNotes        = 20;
        private const float NoteScrollSpeed   = 520f;
        private const float NoteSpawnInterval = 0.8f;
        private const float SpawnJitter       = 0.20f;
        private const float HitWindowPx       = 90f;
        private const float NoteWidth         = 150f;
        private const float NoteHeight        = 70f;
        private const float StartDelay        = 1.2f;

        private static readonly Color GuitarBgColor = new(0.10f, 0.10f, 0.16f);
        private static readonly Color HitZoneIdle   = new(1f, 1f, 1f, 0.18f);
        private static readonly Color HitZoneFlash  = new(1f, 0.95f, 0.55f, 0.55f);

        private static readonly Color[] LaneColors =
        {
            new(0.90f, 0.32f, 0.32f),
            new(0.95f, 0.82f, 0.30f),
            new(0.40f, 0.85f, 0.50f)
        };

        private static readonly Color[] LanePressed =
        {
            new(1.00f, 0.55f, 0.55f),
            new(1.00f, 0.95f, 0.55f),
            new(0.65f, 1.00f, 0.72f)
        };

        public bool IsPlaying { get; private set; }

        private class Note
        {
            public RectTransform rt;
            public Image image;
            public int lane;
            public bool consumed;
        }

        private readonly List<Note> _notes = new();
        private int   _hits;
        private int   _resolved;
        private int   _spawned;
        private float _spawnTimer;
        private float _startCountdown;
        private Color _originalBgColor;
        private float[] _laneFlashTimers;

        public void Configure(
            GameObject statsPanel,
            GameObject actionPanel,
            GameObject statusLabel,
            GameObject stitchGO,
            GameObject guitarPanel,
            Image background,
            TextMeshProUGUI titleLabel,
            TextMeshProUGUI scoreLabel,
            Button quitButton,
            RectTransform trackArea,
            RectTransform hitZone,
            Image hitZoneImage,
            Button[] laneButtons)
        {
            this.statsPanel  = statsPanel;
            this.actionPanel = actionPanel;
            this.statusLabel = statusLabel;
            this.stitchGO    = stitchGO;
            this.guitarPanel = guitarPanel;
            this.background  = background;
            this.titleLabel  = titleLabel;
            this.scoreLabel  = scoreLabel;
            this.quitButton  = quitButton;
            this.trackArea   = trackArea;
            this.hitZone     = hitZone;
            this.hitZoneImage = hitZoneImage;
            this.laneButtons = laneButtons;
        }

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

            _originalBgColor = background.color;
            background.color = GuitarBgColor;

            if (statsPanel)  statsPanel.SetActive(false);
            if (actionPanel) actionPanel.SetActive(false);
            if (statusLabel) statusLabel.SetActive(false);
            if (stitchGO)    stitchGO.SetActive(false);
            guitarPanel.SetActive(true);

            quitButton.onClick.RemoveAllListeners();
            quitButton.onClick.AddListener(ExitPlay);

            _laneFlashTimers = new float[LaneCount];
            for (int i = 0; i < laneButtons.Length && i < LaneCount; i++)
            {
                int laneIdx = i;
                laneButtons[i].onClick.RemoveAllListeners();
                laneButtons[i].onClick.AddListener(() => OnLaneTap(laneIdx));
                ResetLaneVisual(i);
            }

            ClearNotes();
            _hits         = 0;
            _resolved     = 0;
            _spawned      = 0;
            _spawnTimer   = 0f;
            _startCountdown = StartDelay;

            UpdateScoreLabel();
            if (titleLabel)
            {
                titleLabel.fontSize = 36f;
                titleLabel.text = "Pret ?";
            }
            if (hitZoneImage) hitZoneImage.color = HitZoneIdle;
        }

        public void ExitPlay()
        {
            if (!IsPlaying) return;
            IsPlaying = false;

            if (background) background.color = _originalBgColor;
            if (statsPanel)  statsPanel.SetActive(true);
            if (actionPanel) actionPanel.SetActive(true);
            if (statusLabel) statusLabel.SetActive(true);
            if (stitchGO)    stitchGO.SetActive(true);
            if (guitarPanel) guitarPanel.SetActive(false);

            ClearNotes();
            CancelInvoke();
        }

        private void Update()
        {
            if (!IsPlaying) return;

            if (_laneFlashTimers != null)
            {
                for (int i = 0; i < _laneFlashTimers.Length; i++)
                {
                    if (_laneFlashTimers[i] > 0f)
                    {
                        _laneFlashTimers[i] -= Time.deltaTime;
                        if (_laneFlashTimers[i] <= 0f) ResetLaneVisual(i);
                    }
                }
            }

            if (_startCountdown > 0f)
            {
                _startCountdown -= Time.deltaTime;
                if (_startCountdown <= 0f && titleLabel) titleLabel.text = "GO !";
                return;
            }

            if (titleLabel && titleLabel.text == "GO !" && _resolved > 0)
                titleLabel.text = "";

            if (_spawned < TotalNotes)
            {
                _spawnTimer -= Time.deltaTime;
                if (_spawnTimer <= 0f)
                {
                    SpawnNote();
                    _spawnTimer = NoteSpawnInterval + Random.Range(-SpawnJitter, SpawnJitter);
                }
            }

            float hitY = hitZone.anchoredPosition.y;
            float missY = hitY - HitWindowPx;

            for (int i = 0; i < _notes.Count; i++)
            {
                Note n = _notes[i];
                if (n.consumed || n.rt == null) continue;
                Vector2 ap = n.rt.anchoredPosition;
                ap.y -= NoteScrollSpeed * Time.deltaTime;
                n.rt.anchoredPosition = ap;

                if (ap.y < missY)
                {
                    n.consumed = true;
                    _resolved++;
                    if (n.image != null) n.image.color = new Color(0.4f, 0.4f, 0.4f, 0.5f);
                    UpdateScoreLabel();
                }
            }

            if (_spawned >= TotalNotes && _resolved >= _spawned)
                FinishGame();
        }

        private void SpawnNote()
        {
            int lane = Random.Range(0, LaneCount);
            int last = _notes.Count > 0 ? _notes[_notes.Count - 1].lane : -1;
            if (lane == last && Random.value < 0.5f)
                lane = (lane + 1) % LaneCount;

            float trackTop = trackArea.rect.height * (1f - trackArea.pivot.y);

            GameObject noteGO = new($"Note_{_spawned}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            noteGO.transform.SetParent(trackArea, false);

            RectTransform rt = (RectTransform)noteGO.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(NoteWidth, NoteHeight);
            rt.anchoredPosition = new Vector2(LaneCenterX(lane), trackTop + NoteHeight);

            Image img = noteGO.GetComponent<Image>();
            img.color = LaneColors[lane];
            img.raycastTarget = false;

            _notes.Add(new Note { rt = rt, image = img, lane = lane });
            _spawned++;
        }

        private float LaneCenterX(int lane)
        {
            float laneWidth = trackArea.rect.width / LaneCount;
            float laneLeft = -trackArea.rect.width * 0.5f + laneWidth * 0.5f;
            return laneLeft + lane * laneWidth;
        }

        private void OnLaneTap(int lane)
        {
            if (!IsPlaying || _startCountdown > 0f) return;

            FlashLane(lane);

            float hitY = hitZone.anchoredPosition.y;
            Note best = null;
            float bestDist = HitWindowPx + 1f;

            for (int i = 0; i < _notes.Count; i++)
            {
                Note n = _notes[i];
                if (n.consumed || n.lane != lane || n.rt == null) continue;
                float dist = Mathf.Abs(n.rt.anchoredPosition.y - hitY);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = n;
                }
            }

            if (best != null && bestDist <= HitWindowPx)
            {
                best.consumed = true;
                _hits++;
                _resolved++;
                if (best.image != null) best.image.color = new Color(1f, 1f, 1f, 0.95f);
                if (best.rt != null) best.rt.localScale = Vector3.one * 1.25f;
                UpdateScoreLabel();
                if (hitZoneImage) hitZoneImage.color = HitZoneFlash;
                CancelInvoke(nameof(ResetHitZone));
                Invoke(nameof(ResetHitZone), 0.12f);
            }
        }

        private void FlashLane(int lane)
        {
            if (lane < 0 || lane >= laneButtons.Length || laneButtons[lane] == null) return;
            Image img = laneButtons[lane].GetComponent<Image>();
            if (img != null) img.color = LanePressed[lane];
            if (_laneFlashTimers != null && lane < _laneFlashTimers.Length)
                _laneFlashTimers[lane] = 0.12f;
        }

        private void ResetLaneVisual(int lane)
        {
            if (lane < 0 || lane >= laneButtons.Length || laneButtons[lane] == null) return;
            Image img = laneButtons[lane].GetComponent<Image>();
            if (img != null) img.color = LaneColors[lane];
        }

        private void ResetHitZone()
        {
            if (hitZoneImage) hitZoneImage.color = HitZoneIdle;
        }

        private void ClearNotes()
        {
            for (int i = 0; i < _notes.Count; i++)
                if (_notes[i] != null && _notes[i].rt != null) Destroy(_notes[i].rt.gameObject);
            _notes.Clear();
        }

        private void UpdateScoreLabel()
        {
            if (scoreLabel) scoreLabel.text = $"{_hits} / {_resolved}";
        }

        private void FinishGame()
        {
            float quality = TotalNotes > 0 ? (float)_hits / TotalNotes : 0f;

            var mgr = TamagotchiManager.Instance;
            if (mgr != null) mgr.CompleteMiniGame(quality);

            string msg = quality switch
            {
                >= 0.85f => $"Rockstar !\n{_hits}/{TotalNotes}",
                >= 0.6f  => $"Bien joue !\n{_hits}/{TotalNotes}",
                >= 0.3f  => $"Pas mal !\n{_hits}/{TotalNotes}",
                _        => $"Continue !\n{_hits}/{TotalNotes}"
            };

            if (titleLabel)
            {
                titleLabel.text = msg;
                titleLabel.fontSize = 40f;
            }

            CancelInvoke(nameof(ExitPlay));
            Invoke(nameof(ExitPlay), 2.5f);
        }

        private bool HasRequiredUI()
        {
            if (guitarPanel != null && background != null && quitButton != null
                && trackArea != null && hitZone != null
                && laneButtons != null && laneButtons.Length >= LaneCount)
                return true;

            Debug.LogWarning("GuitarMiniGame is missing UI references.");
            return false;
        }
    }
}
