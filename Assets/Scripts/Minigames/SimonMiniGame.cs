using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TamagoStitch
{
    /// <summary>
    /// Mini-jeu Simon : 4 pads colorés clignotent dans un ordre,
    /// le joueur doit reproduire la séquence. Longueur croissante par manche.
    /// </summary>
    public class SimonMiniGame : MonoBehaviour
    {
        [Header("UI principale (masquée pendant le jeu)")]
        [SerializeField] private GameObject statsPanel;
        [SerializeField] private GameObject actionPanel;
        [SerializeField] private GameObject statusLabel;
        [SerializeField] private GameObject stitchGO;

        [Header("UI Simon")]
        [SerializeField] private GameObject       simonPanel;
        [SerializeField] private Image            background;
        [SerializeField] private TextMeshProUGUI  titleLabel;
        [SerializeField] private TextMeshProUGUI  scoreLabel;
        [SerializeField] private Button           quitButton;
        [SerializeField] private Button[]         pads;

        private const int   TotalRounds   = 5;
        private const int   StartLength   = 1;
        private const float FlashDuration = 0.42f;
        private const float FlashGap      = 0.16f;
        private const float TapFlashTime  = 0.18f;
        private const float NextRoundWait = 1.1f;

        private static readonly Color SimonBgColor = new(0.10f, 0.12f, 0.22f);
        private static readonly Color WrongColor   = new(0.95f, 0.22f, 0.22f);

        private static readonly Color[] PadIdle =
        {
            new(0.85f, 0.30f, 0.30f),
            new(0.95f, 0.85f, 0.30f),
            new(0.40f, 0.85f, 0.45f),
            new(0.35f, 0.65f, 0.95f)
        };

        private static readonly Color[] PadFlash =
        {
            new(1.00f, 0.60f, 0.60f),
            new(1.00f, 0.97f, 0.60f),
            new(0.65f, 1.00f, 0.72f),
            new(0.65f, 0.88f, 1.00f)
        };

        public bool IsPlaying { get; private set; }

        private readonly List<int> _sequence = new();
        private int   _round;
        private int   _stepIndex;
        private int   _correctSteps;
        private int   _totalSteps;
        private bool  _acceptingInput;
        private bool  _completionAwarded;
        private Color _originalBgColor;

        public void Configure(
            GameObject statsPanel,
            GameObject actionPanel,
            GameObject statusLabel,
            GameObject stitchGO,
            GameObject simonPanel,
            Image background,
            TextMeshProUGUI titleLabel,
            TextMeshProUGUI scoreLabel,
            Button quitButton,
            Button[] pads)
        {
            this.statsPanel  = statsPanel;
            this.actionPanel = actionPanel;
            this.statusLabel = statusLabel;
            this.stitchGO    = stitchGO;
            this.simonPanel  = simonPanel;
            this.background  = background;
            this.titleLabel  = titleLabel;
            this.scoreLabel  = scoreLabel;
            this.quitButton  = quitButton;
            this.pads        = pads;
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
            background.color = background.sprite != null ? Color.white : SimonBgColor;

            if (statsPanel)  statsPanel.SetActive(false);
            if (actionPanel) actionPanel.SetActive(false);
            if (statusLabel) statusLabel.SetActive(false);
            if (stitchGO)    stitchGO.SetActive(false);
            simonPanel.SetActive(true);

            quitButton.onClick.RemoveAllListeners();
            quitButton.onClick.AddListener(ExitPlay);

            for (int i = 0; i < pads.Length; i++)
            {
                int padIdx = i;
                pads[i].onClick.RemoveAllListeners();
                pads[i].onClick.AddListener(() => OnPadClicked(padIdx));
                ResetPadVisual(i);
            }

            _round         = 0;
            _correctSteps  = 0;
            _totalSteps    = 0;
            _acceptingInput = false;
            _completionAwarded = false;
            _sequence.Clear();
            UpdateScoreLabel();
            SetPadsInteractable(false);
            if (titleLabel)
            {
                titleLabel.fontSize = 40f;
                titleLabel.text = "Regarde bien !";
            }

            StartCoroutine(StartRound());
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
            if (simonPanel)  simonPanel.SetActive(false);

            StopAllCoroutines();
            CancelInvoke();
            _acceptingInput = false;
            SetPadsInteractable(false);
        }

        private IEnumerator StartRound()
        {
            if (_round >= TotalRounds)
            {
                FinishGame();
                yield break;
            }

            int targetLen = StartLength + _round;
            while (_sequence.Count < targetLen)
                _sequence.Add(Random.Range(0, pads.Length));

            _stepIndex = 0;
            _acceptingInput = false;
            SetPadsInteractable(false);
            if (titleLabel) titleLabel.text = $"Manche {_round + 1}";

            yield return new WaitForSeconds(0.55f);

            for (int i = 0; i < _sequence.Count; i++)
            {
                yield return PadFlashCoroutine(_sequence[i], FlashDuration);
                yield return new WaitForSeconds(FlashGap);
            }

            _acceptingInput = true;
            SetPadsInteractable(true);
            if (titleLabel) titleLabel.text = "A toi !";
        }

        private IEnumerator PadFlashCoroutine(int idx, float dur)
        {
            if (idx < 0 || idx >= pads.Length || pads[idx] == null) yield break;

            Image img = pads[idx].GetComponent<Image>();
            RectTransform rt = pads[idx].GetComponent<RectTransform>();
            Vector3 origScale = rt != null ? rt.localScale : Vector3.one;

            if (img != null) img.color = PadFlash[idx];
            if (rt != null)  rt.localScale = origScale * 1.08f;

            yield return new WaitForSeconds(dur);

            if (img != null) img.color = PadIdle[idx];
            if (rt != null)  rt.localScale = origScale;
        }

        private void OnPadClicked(int padIdx)
        {
            if (!_acceptingInput) return;
            if (padIdx < 0 || padIdx >= pads.Length) return;

            StartCoroutine(PadFlashCoroutine(padIdx, TapFlashTime));

            bool correct = _stepIndex < _sequence.Count && _sequence[_stepIndex] == padIdx;
            _totalSteps++;

            if (correct)
            {
                _correctSteps++;
                _stepIndex++;
                UpdateScoreLabel();

                if (_stepIndex >= _sequence.Count)
                {
                    _acceptingInput = false;
                    SetPadsInteractable(false);
                    _round++;
                    if (titleLabel) titleLabel.text = "Manche reussie !";
                    StartCoroutine(NextRoundDelay());
                }
            }
            else
            {
                _acceptingInput = false;
                SetPadsInteractable(false);
                _round++;
                if (titleLabel) titleLabel.text = "Oups, on continue !";
                UpdateScoreLabel();
                StartCoroutine(WrongFeedback(padIdx, _stepIndex < _sequence.Count ? _sequence[_stepIndex] : -1));
                StartCoroutine(NextRoundDelay());
            }
        }

        private IEnumerator NextRoundDelay()
        {
            yield return new WaitForSeconds(NextRoundWait);
            if (_round < TotalRounds) StartCoroutine(StartRound());
            else FinishGame();
        }

        private void FinishGame()
        {
            if (!TryReserveCompletionAward()) return;

            float quality = CalculateQuality(_correctSteps, _totalSteps);

            var mgr = TamagotchiManager.Instance;
            if (mgr != null) mgr.CompleteMiniGame(quality);

            string msg = quality switch
            {
                >= 0.85f => $"Super !\n{_correctSteps}/{_totalSteps}",
                >= 0.6f  => $"Bien !\n{_correctSteps}/{_totalSteps}",
                >= 0.3f  => $"Pas mal !\n{_correctSteps}/{_totalSteps}",
                _        => $"Continue !\n{_correctSteps}/{_totalSteps}"
            };

            if (titleLabel)
            {
                titleLabel.text = msg;
                titleLabel.fontSize = 36f;
            }

            Invoke(nameof(ExitPlay), 2.5f);
        }

        private IEnumerator WrongFeedback(int chosen, int expected)
        {
            if (chosen >= 0 && chosen < pads.Length && pads[chosen] != null)
            {
                Image chosenImage = pads[chosen].GetComponent<Image>();
                if (chosenImage != null) chosenImage.color = WrongColor;
            }

            yield return new WaitForSeconds(0.22f);

            if (expected >= 0 && expected < pads.Length)
                yield return PadFlashCoroutine(expected, 0.35f);

            for (int i = 0; i < pads.Length; i++)
                ResetPadVisual(i);
        }

        private bool TryReserveCompletionAward()
        {
            if (_completionAwarded) return false;
            _completionAwarded = true;
            SetPadsInteractable(false);
            return true;
        }

        private static float CalculateQuality(int correctSteps, int totalSteps)
        {
            return totalSteps > 0 ? Mathf.Clamp01((float)correctSteps / totalSteps) : 0f;
        }

        private void UpdateScoreLabel()
        {
            if (scoreLabel) scoreLabel.text = $"{_correctSteps} / {_totalSteps}";
        }

        private void ResetPadVisual(int idx)
        {
            if (idx < 0 || idx >= pads.Length || pads[idx] == null) return;
            Image img = pads[idx].GetComponent<Image>();
            if (img != null) img.color = PadIdle[idx];

            RectTransform rt = pads[idx].GetComponent<RectTransform>();
            if (rt != null) rt.localScale = Vector3.one;
        }

        private void SetPadsInteractable(bool interactable)
        {
            if (pads == null) return;
            for (int i = 0; i < pads.Length; i++)
            {
                if (pads[i] == null) continue;
                pads[i].interactable = interactable;
            }
        }

        private bool HasRequiredUI()
        {
            if (simonPanel != null && background != null && quitButton != null && pads != null && pads.Length >= 4)
                return true;

            Debug.LogWarning("SimonMiniGame is missing UI references.");
            return false;
        }
    }
}
