using System.Collections;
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
        private const float HitWindowPx       = 130f;
        private const float PerfectWindowPx   = 70f;
        private const float NoteWidth         = 150f;
        private const float NoteHeight        = 70f;
        private const float StartDelay        = 1.2f;
        private const int   MaxActiveNotes    = 8;
        private const float ConsumedCleanupDelay = 0.18f;
        private const float HitZoneFlashTime  = 0.18f;

        private static readonly Color GuitarBgColor      = new(0.10f, 0.10f, 0.16f);
        private static readonly Color HitZoneIdle        = new(1f, 1f, 1f, 0.18f);
        private static readonly Color HitZonePerfectFlash = new(0.55f, 1.00f, 0.55f, 0.65f);
        private static readonly Color HitZoneFlash       = new(1.00f, 0.95f, 0.45f, 0.65f);
        private static readonly Color MissZoneFlash      = new(1.00f, 0.40f, 0.40f, 0.65f);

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
        private bool  _completionAwarded;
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
            background.color = background.sprite != null ? Color.white : GuitarBgColor;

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
            _completionAwarded = false;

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
            for (int i = 0; i < laneButtons.Length && i < LaneCount; i++)
                ResetLaneVisual(i);
            ResetHitZone();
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

            if (_spawned < TotalNotes && ActiveNoteCount() < MaxActiveNotes)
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

            for (int i = _notes.Count - 1; i >= 0; i--)
            {
                Note n = _notes[i];
                if (n == null || n.rt == null)
                {
                    _notes.RemoveAt(i);
                    continue;
                }
                if (n.consumed) continue;

                Vector2 ap = n.rt.anchoredPosition;
                ap.y -= NoteScrollSpeed * Time.deltaTime;
                n.rt.anchoredPosition = ap;

                if (ap.y < missY)
                    ResolveNote(n, false);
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

            CreateNote(lane, trackArea.rect.height + NoteHeight, $"Note_{_spawned}");
            _spawned++;
        }

        private Note CreateNote(int lane, float y, string noteName = "Note")
        {
            lane = Mathf.Clamp(lane, 0, LaneCount - 1);

            GameObject noteGO = new(noteName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            noteGO.transform.SetParent(trackArea, false);

            // Anchor en bas-centre comme la hitZone : meme repere Y → comparaisons cohérentes.
            RectTransform rt = (RectTransform)noteGO.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(NoteWidth, NoteHeight);
            rt.anchoredPosition = new Vector2(LaneCenterX(lane), y);

            Image img = noteGO.GetComponent<Image>();
            img.color = LaneColors[lane];
            img.raycastTarget = false;
            UiShapeFactory.ApplyRounded(img, 12);
            UiShapeFactory.AddShadow(noteGO, new Color(0f, 0f, 0f, 0.22f), new Vector2(0f, -4f));

            GameObject shineGO = new("NoteShine", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            shineGO.transform.SetParent(noteGO.transform, false);
            Image shine = shineGO.GetComponent<Image>();
            shine.color = new Color(1f, 1f, 1f, 0.18f);
            shine.raycastTarget = false;
            UiShapeFactory.ApplyRounded(shine, 10);
            RectTransform shineRT = shine.rectTransform;
            shineRT.anchorMin = new Vector2(0.12f, 0.56f);
            shineRT.anchorMax = new Vector2(0.88f, 0.88f);
            shineRT.offsetMin = Vector2.zero;
            shineRT.offsetMax = Vector2.zero;

            Note note = new() { rt = rt, image = img, lane = lane };
            _notes.Add(note);
            return note;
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
                ResolveNote(best, true);
                FlashHitZone(bestDist <= PerfectWindowPx ? HitZonePerfectFlash : HitZoneFlash);
            }
            else
            {
                FlashHitZone(MissZoneFlash);
            }
        }

        private bool ResolveNote(Note note, bool hit)
        {
            if (note == null || note.consumed) return false;

            note.consumed = true;
            _resolved++;
            if (hit) _hits++;

            if (note.image != null)
                note.image.color = hit ? new Color(1f, 1f, 1f, 0.95f) : new Color(0.4f, 0.4f, 0.4f, 0.5f);
            if (note.rt != null)
                note.rt.localScale = hit ? Vector3.one * 1.25f : Vector3.one * 0.82f;

            UpdateScoreLabel();
            if (Application.isPlaying) StartCoroutine(RemoveNoteAfterDelay(note));
            else RemoveNote(note);
            return true;
        }

        private void FlashHitZone(Color color)
        {
            if (hitZoneImage == null) return;
            hitZoneImage.color = color;
            CancelInvoke(nameof(ResetHitZone));
            Invoke(nameof(ResetHitZone), HitZoneFlashTime);
        }

        private IEnumerator RemoveNoteAfterDelay(Note note)
        {
            yield return new WaitForSeconds(ConsumedCleanupDelay);

            RemoveNote(note);
        }

        private void RemoveNote(Note note)
        {
            if (note == null) return;
            if (note.rt != null) DestroyGenerated(note.rt.gameObject);
            _notes.Remove(note);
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
            StopAllCoroutines();
            for (int i = 0; i < _notes.Count; i++)
                if (_notes[i] != null && _notes[i].rt != null) DestroyGenerated(_notes[i].rt.gameObject);
            _notes.Clear();
        }

        private static void DestroyGenerated(GameObject go)
        {
            if (Application.isPlaying) UnityEngine.Object.Destroy(go);
            else UnityEngine.Object.DestroyImmediate(go);
        }

        private void UpdateScoreLabel()
        {
            if (scoreLabel) scoreLabel.text = $"{_hits} / {_resolved}";
        }

        private void FinishGame()
        {
            if (!TryReserveCompletionAward()) return;

            float quality = CalculateQuality(_hits);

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

        private bool TryReserveCompletionAward()
        {
            if (_completionAwarded) return false;
            _completionAwarded = true;
            return true;
        }

        private static float CalculateQuality(int hits)
        {
            return TotalNotes > 0 ? Mathf.Clamp01((float)hits / TotalNotes) : 0f;
        }

        private int ActiveNoteCount()
        {
            int count = 0;
            for (int i = 0; i < _notes.Count; i++)
            {
                Note note = _notes[i];
                if (note != null && !note.consumed && note.rt != null)
                    count++;
            }

            return count;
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
