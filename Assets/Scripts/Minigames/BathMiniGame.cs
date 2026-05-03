using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TamagoStitch
{
    /// <summary>
    /// Controller for the standalone shower scene.
    /// Three persistent buttons (Shower, Soap, Towel) sit on the background.
    /// The player clicks them in sequence — Shower → Soap → Shower → Towel —
    /// then presses on Fluff to apply the active tool.
    /// </summary>
    public class BathMiniGame : MonoBehaviour
    {
        [Header("Buttons (integrated in scene background)")]
        [SerializeField] private Button showerButton;
        [SerializeField] private Button soapButton;
        [SerializeField] private Button towelButton;

        [Header("Tool overlay")]
        [SerializeField] private Image toolCursor;
        [SerializeField] private Image progressGauge;

        [Header("Tool sprites")]
        [SerializeField] private Sprite spriteDouche;
        [SerializeField] private Sprite spriteSavon;
        [SerializeField] private Sprite spriteServiette;

        [Header("References")]
        [SerializeField] private DirtOverlay   dirtOverlay;
        [SerializeField] private RectTransform canvasRect;

        [Header("Hitbox world-space")]
        [SerializeField] private float hitboxRadius = 1.5f;

        [Header("Tuning")]
        [SerializeField] private float rinseDuration = 2.5f;
        [SerializeField] private float dryDuration   = 2f;
        [SerializeField] private float scrubRate     = 5f;
        [SerializeField] private float foamPixelsPerSpawn = 90f;

        [Header("Scene flow")]
        [SerializeField] private string mainSceneName = "MainScene";

        [Header("Particles")]
        [SerializeField] private GameObject showerWater;

        private enum Phase { None, Rinse1, Soap, Rinse2, Dry, Done }
        private Phase     _phase = Phase.None;
        private float     _progress;
        private float     _phaseTimer;
        private float     _exitTimer;
        private float     _blinkTimer;
        private bool      _toolActive;
        private int       _initialSpotCount;
        private Camera    _uiCamera;
        private Transform _fluffTransform;
        private Vector2   _prevScreenPos;
        private float     _scrubVelocity;
        private float     _rinseSpotTimer;
        private float     _foamTravelSinceSpawn;
        private int       _initialBubbleCount;
        private int       _soapStartSpotCount;

        private static readonly Color ToolPressed = new(0.8f, 0.8f, 0.8f, 1f);

        private void Start()
        {
            // Only run when wired into the shower scene.
            if (showerButton == null && soapButton == null && towelButton == null) return;

            if (canvasRect != null)
            {
                var canvas = canvasRect.GetComponent<Canvas>();
                if (canvas != null) _uiCamera = canvas.worldCamera;
            }
            if (_uiCamera == null) _uiCamera = Camera.main;

            if (dirtOverlay == null)
            {
#if UNITY_2023_1_OR_NEWER
                dirtOverlay = FindFirstObjectByType<DirtOverlay>();
#else
                dirtOverlay = FindObjectOfType<DirtOverlay>();
#endif
            }

            if (dirtOverlay != null)
            {
                var animator = dirtOverlay.GetComponentInParent<Animator>();
                _fluffTransform = animator != null ? animator.transform : dirtOverlay.transform.root;
            }
            if (_fluffTransform == null)
            {
                var fluff = GameObject.Find("Fluff");
                if (fluff != null) _fluffTransform = fluff.transform;
            }

            if (showerButton) showerButton.onClick.AddListener(OnShowerClicked);
            if (soapButton)   soapButton.onClick.AddListener(OnSoapClicked);
            if (towelButton)  towelButton.onClick.AddListener(OnTowelClicked);

            if (dirtOverlay != null)
            {
                dirtOverlay.FreezeForBath();
                float dirt = TamagotchiManager.Instance != null
                    ? 100f - TamagotchiManager.Instance.Cleanliness
                    : 80f;
                dirtOverlay.GenerateSpots(dirt);
                _initialSpotCount = dirtOverlay.SpotCount;
            }

            if (toolCursor)    toolCursor.gameObject.SetActive(false);
            if (progressGauge) progressGauge.gameObject.SetActive(false);
            if (showerWater)   showerWater.SetActive(false);

            UpdateButtonInteractable();
        }

        private void Update()
        {
            if (_phase == Phase.Done)
            {
                _exitTimer -= Time.deltaTime;
                if (_exitTimer <= 0f) ExitToMain();
                return;
            }

            UpdateButtonBlink();

            if (!_toolActive) return;

            switch (_phase)
            {
                case Phase.Rinse1:
                case Phase.Rinse2:
                    UpdateRinseAuto();
                    break;
                case Phase.Soap:
                case Phase.Dry:
                    HandleInteraction();
                    break;
            }
        }

        // ── Phase progression ───────────────────────────────────

        private Phase NextExpected() => _phase switch
        {
            Phase.None   => Phase.Rinse1,
            Phase.Rinse1 => Phase.Soap,
            Phase.Soap   => Phase.Rinse2,
            Phase.Rinse2 => Phase.Dry,
            _            => Phase.None,
        };

        private void OnShowerClicked()
        {
            Debug.LogWarning("OnShowerClicked()");

            if (_toolActive) return;
            var next = NextExpected();
            if (next == Phase.Rinse1 || next == Phase.Rinse2) ActivatePhase(next);
        }

        private void OnSoapClicked()
        {
            if (_toolActive) return;
            if (NextExpected() == Phase.Soap) ActivatePhase(Phase.Soap);
        }

        private void OnTowelClicked()
        {
            if (_toolActive) return;
            if (NextExpected() == Phase.Dry) ActivatePhase(Phase.Dry);
        }

        private void ActivatePhase(Phase phase)
        {
            _phase            = phase;
            _toolActive       = true;
            _progress         = 0f;
            _phaseTimer       = 0f;
            _scrubVelocity    = 0f;
            _rinseSpotTimer   = 0f;
            _foamTravelSinceSpawn = 0f;
            _prevScreenPos    = Pointer.current != null ? Pointer.current.position.ReadValue() : Vector2.zero;

            if (phase == Phase.Rinse2 && dirtOverlay != null)
                _initialBubbleCount = dirtOverlay.BubbleCount;

            if (phase == Phase.Soap && dirtOverlay != null)
                _soapStartSpotCount = dirtOverlay.SpotCount;

            // Tool cursor only for drag-based phases (soap, towel).
            bool useToolCursor = phase == Phase.Soap || phase == Phase.Dry;
            if (toolCursor)
            {
                toolCursor.gameObject.SetActive(useToolCursor);
                if (useToolCursor)
                {
                    toolCursor.color = Color.white;
                    toolCursor.preserveAspect = true;
                    if (phase == Phase.Soap)
                    {
                        toolCursor.sprite = spriteSavon;
                        toolCursor.rectTransform.sizeDelta = new Vector2(70, 70);
                    }
                    else
                    {
                        toolCursor.sprite = spriteServiette;
                        toolCursor.rectTransform.sizeDelta = new Vector2(80, 80);
                    }
                }
            }

            if (showerWater)
                showerWater.SetActive(phase == Phase.Rinse1 || phase == Phase.Rinse2);

            UpdateButtonInteractable();
        }

        private void CompletePhase()
        {
            _toolActive = false;
            if (toolCursor)    toolCursor.gameObject.SetActive(false);
            if (progressGauge) progressGauge.gameObject.SetActive(false);
            if (showerWater)   showerWater.SetActive(false);

            var mgr = TamagotchiManager.Instance;
            switch (_phase)
            {
                case Phase.Rinse1:
                    mgr?.AddCleanliness(15f);
                    break;
                case Phase.Soap:
                    if (dirtOverlay != null) dirtOverlay.ClearAllSpots();
                    mgr?.AddCleanliness(20f);
                    break;
                case Phase.Rinse2:
                    if (dirtOverlay != null) dirtOverlay.ClearAllBubbles();
                    mgr?.AddCleanliness(15f);
                    break;
                case Phase.Dry:
                    mgr?.SetCleanliness(100f);
                    mgr?.SaveGame();
                    _phase     = Phase.Done;
                    _exitTimer = 2.5f;
                    if (dirtOverlay != null)
                    {
                        dirtOverlay.ClearAllSpots();
                        dirtOverlay.ClearAllBubbles();
                        var anim = dirtOverlay.transform.root.GetComponentInChildren<Animator>();
                        if (anim != null) anim.Play("Happy_01", 0, 0f);
                    }
                    return;
            }

            UpdateButtonInteractable();
        }

        // ── Button visuals ──────────────────────────────────────

        private void UpdateButtonInteractable()
        {
            var next = NextExpected();
            if (showerButton) showerButton.interactable = !_toolActive && (next == Phase.Rinse1 || next == Phase.Rinse2);
            if (soapButton)   soapButton.interactable   = !_toolActive && next == Phase.Soap;
            if (towelButton)  towelButton.interactable  = !_toolActive && next == Phase.Dry;
        }

        private void UpdateButtonBlink()
        {
            _blinkTimer += Time.deltaTime * 3f;
            float pulse01 = (Mathf.Sin(_blinkTimer * Mathf.PI) + 1f) * 0.5f;
            var next = NextExpected();

            BlinkButton(showerButton, !_toolActive && (next == Phase.Rinse1 || next == Phase.Rinse2), pulse01);
            BlinkButton(soapButton,   !_toolActive && next == Phase.Soap,                             pulse01);
            BlinkButton(towelButton,  !_toolActive && next == Phase.Dry,                              pulse01);
        }

        // Sprite-less buttons are transparent click hotspots over the bg art —
        // we render a white pulse over them to indicate "click me next".
        // Sprite-bearing buttons just pulse their own opacity.
        private static void BlinkButton(Button btn, bool isActive, float pulse01)
        {
            if (btn == null) return;
            var img = btn.GetComponent<Image>();
            if (img == null) return;

            var c = img.color;
            if (img.sprite == null)
            {
                c.r = c.g = c.b = 1f;
                c.a = isActive ? Mathf.Lerp(0.15f, 0.55f, pulse01) : 0f;
            }
            else
            {
                c.a = isActive ? Mathf.Lerp(0.6f, 1f, pulse01) : 0.55f;
            }
            img.color = c;
        }

        // ── Interaction ─────────────────────────────────────────

        private bool IsOverFluff(Vector2 screenPos, out Vector2 worldPos)
        {
            worldPos = Vector2.zero;
            var cam = _uiCamera != null ? _uiCamera : Camera.main;
            if (cam == null) return false;
            worldPos = cam.ScreenToWorldPoint(screenPos);

            if (dirtOverlay != null)
                return _phase == Phase.Soap
                    ? dirtOverlay.ContainsSoapWorldPoint(worldPos, 0.04f)
                    : dirtOverlay.ContainsWorldPoint(worldPos, 0.08f);

            if (_fluffTransform == null) return false;
            float dist = Vector2.Distance(worldPos, _fluffTransform.position);
            return dist <= hitboxRadius;
        }

        private void HandleInteraction()
        {
            var pointer = Pointer.current;
            if (pointer == null) return;

            Vector2 screenPos = pointer.position.ReadValue();
            bool    pressed   = pointer.press.isPressed;

            if (toolCursor != null && toolCursor.gameObject.activeSelf)
            {
                var canvas   = toolCursor.canvas;
                var canvasRT = canvas != null ? canvas.GetComponent<RectTransform>() : canvasRect;
                if (canvasRT != null)
                {
                    RectTransformUtility.ScreenPointToLocalPointInRectangle(
                        canvasRT, screenPos,
                        canvas != null ? canvas.worldCamera : _uiCamera,
                        out Vector2 cursorLocal);
                    toolCursor.rectTransform.anchoredPosition = cursorLocal;
                }
            }

            bool overFluff = IsOverFluff(screenPos, out Vector2 worldPos);

            switch (_phase)
            {
                case Phase.Soap: HandleSoap(pressed, overFluff, worldPos, screenPos); break;
                case Phase.Dry:  HandleDry(pressed, overFluff); break;
            }

            _prevScreenPos = screenPos;
        }

        // Auto-play shower: water drops fall from the fixed shower head and
        // wash dirt off Fluff one spot at a time over the rinse duration.
        private void UpdateRinseAuto()
        {
            _progress += Time.deltaTime / rinseDuration;

            if (dirtOverlay != null)
            {
                // Continuous water drops.
                if (Random.value < Time.deltaTime * 14f)
                    dirtOverlay.SpawnWaterDrop();

                if (_phase == Phase.Rinse1)
                {
                    // Wash off only the easy ~half — the rest is what the soap phase
                    // is for. Otherwise soap activates on a clean Fluff and skips.
                    int targetRemovals = Mathf.Max(1, _initialSpotCount / 2);
                    int alreadyRemoved = _initialSpotCount - dirtOverlay.SpotCount;
                    if (alreadyRemoved < targetRemovals)
                    {
                        _rinseSpotTimer += Time.deltaTime;
                        float interval = rinseDuration / (targetRemovals + 1f);
                        if (_rinseSpotTimer >= interval && dirtOverlay.SpotCount > 0)
                        {
                            _rinseSpotTimer = 0f;
                            dirtOverlay.RemoveRandomSpot();
                        }
                    }
                }
                else if (_initialBubbleCount > 0)
                {
                    // Rinse2 removes foam continuously, with a fade, before the phase ends.
                    float rinse01 = Mathf.Clamp01(_progress / 0.85f);
                    int targetRemaining = Mathf.CeilToInt(_initialBubbleCount * (1f - rinse01));
                    dirtOverlay.RemoveBubblesUntilCount(targetRemaining);
                }
            }

            TamagotchiManager.Instance?.AddCleanliness(Time.deltaTime * 5f);
            if (progressGauge) progressGauge.fillAmount = _progress;
            if (_progress >= 1f) CompletePhase();
        }

        private void HandleSoap(bool pressed, bool overFluff, Vector2 worldPos, Vector2 screenPos)
        {
            if (toolCursor != null)
                toolCursor.color = (pressed && overFluff) ? ToolPressed : Color.white;

            _phaseTimer += Time.deltaTime;

            if (pressed && overFluff && dirtOverlay != null)
            {
                float moveDelta      = Vector2.Distance(screenPos, _prevScreenPos);
                _scrubVelocity       = Mathf.Lerp(_scrubVelocity, moveDelta / Time.deltaTime, Time.deltaTime * 8f);
                float motionBoost    = Mathf.Clamp01(_scrubVelocity / 300f);
                float effectiveScrub = scrubRate * Time.deltaTime * (0.5f + 0.5f * motionBoost);

                dirtOverlay.ScrubArea(worldPos, 0.18f, effectiveScrub);

                _foamTravelSinceSpawn += moveDelta;
                if (_foamTravelSinceSpawn >= foamPixelsPerSpawn)
                {
                    _foamTravelSinceSpawn = 0f;
                    dirtOverlay.SpawnFoamAt(worldPos);
                }

                TamagotchiManager.Instance?.AddCleanliness(Time.deltaTime * 3f);
            }
            else
            {
                _scrubVelocity = 0f;
                _foamTravelSinceSpawn = 0f;
            }

            int soapHalfTarget = Mathf.Max(0, _soapStartSpotCount / 2);

            if (dirtOverlay != null && _soapStartSpotCount > 0)
            {
                int target = Mathf.Max(1, _soapStartSpotCount - soapHalfTarget);
                int scrubbedSinceSoap = _soapStartSpotCount - dirtOverlay.SpotCount;
                _progress = Mathf.Clamp01((float)scrubbedSinceSoap / target);
            }

            if (progressGauge) progressGauge.fillAmount = _progress;

            bool halfClean = dirtOverlay == null || dirtOverlay.SpotCount <= soapHalfTarget;
            bool timeout   = _phaseTimer >= 4f;

            if (halfClean || timeout)
            {
                if (dirtOverlay != null) dirtOverlay.ClearAllSpots();
                CompletePhase();
            }
        }

        private void HandleDry(bool pressed, bool overFluff)
        {
            if (toolCursor != null)
                toolCursor.color = (pressed && overFluff) ? ToolPressed : Color.white;

            if (pressed && overFluff)
            {
                _progress += Time.deltaTime / dryDuration;
                TamagotchiManager.Instance?.AddCleanliness(Time.deltaTime * 4f);

                if (dirtOverlay != null && Random.value < Time.deltaTime * 8f)
                {
                    var pointer = Pointer.current;
                    if (pointer != null)
                    {
                        Vector2 screenPos = pointer.position.ReadValue();
                        var cam = _uiCamera != null ? _uiCamera : Camera.main;
                        if (cam != null)
                        {
                            Vector2 wp = cam.ScreenToWorldPoint(screenPos);
                            dirtOverlay.SpawnStar(wp);
                        }
                    }
                }
            }

            if (progressGauge) progressGauge.fillAmount = _progress;

            if (_progress >= 1f) CompletePhase();
        }

        private void ExitToMain()
        {
            TamagotchiManager.Instance?.SetCleanliness(100f);
            TamagotchiManager.Instance?.SaveGame();
            SceneManager.LoadScene(mainSceneName);
        }
    }
}
