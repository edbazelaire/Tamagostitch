using UnityEngine;
using UnityEngine.UI;

namespace TamagoStitch
{
    /// <summary>
    /// Drives Stitch's UI Image: color feedback per state + idle bob + scale punch.
    /// Sprites are optional — colour feedback is the fallback when they are not assigned.
    /// </summary>
    public class StitchVisual : MonoBehaviour
    {
        [Header("Sprites (optionnel — couleurs si non assignées)")]
        [SerializeField] private Sprite spriteNeutral;
        [SerializeField] private Sprite spriteHappy;
        [SerializeField] private Sprite spriteSad;
        [SerializeField] private Sprite spriteSleeping;
        [SerializeField] private Sprite spriteEating;
        [SerializeField] private Sprite spritePlaying;

        [Header("Animator (optionnel)")]
        [SerializeField] private Animator  animator;
        [SerializeField] private SleepZzz  sleepZzz;

        [Header("Punch d'échelle sur action")]
        [SerializeField] private float punchScale = 1.25f;
        [SerializeField] private float punchSpeed = 8f;

        // ── Couleurs par état (palette Stitch) ────────────────────
        private static readonly Color ColNeutral  = new(0.30f, 0.53f, 0.90f);
        private static readonly Color ColHappy    = new(0.20f, 0.78f, 1.00f);
        private static readonly Color ColHungry   = new(1.00f, 0.45f, 0.20f);
        private static readonly Color ColSad      = new(0.50f, 0.52f, 0.72f);
        private static readonly Color ColSleepy   = new(0.45f, 0.35f, 0.65f);
        private static readonly Color ColSleeping = new(0.22f, 0.18f, 0.42f);
        private static readonly Color ColEating   = new(0.20f, 0.85f, 0.45f);
        private static readonly Color ColPlaying  = new(1.00f, 0.82f, 0.20f);
        private static readonly Color ColDirty    = new(0.45f, 0.35f, 0.25f);
        private static readonly Color ColAngry    = new(1.00f, 0.20f, 0.15f);

        // ── Privé ─────────────────────────────────────────────────
        private static readonly int HashSleeping = Animator.StringToHash("Sleeping");
        private static readonly int HashCancel   = Animator.StringToHash("cancel");

        private Image _img;
        private float _currentScale = 1f;
        private float _targetScale  = 1f;
        private TamagotchiManager.StitchState _prevState;

        // ─────────────────────────────────────────────────────────

        private void Awake()
        {
            _img = GetComponent<Image>();
        }

        private void Start()
        {
            // Auto-find Animator anywhere in the Fluff hierarchy if not set in Inspector
            if (animator == null)
                animator = GetComponentInParent<Animator>()
                        ?? GetComponentInChildren<Animator>(true);

            var mgr = TamagotchiManager.Instance;
            mgr.OnStateChanged.AddListener(ApplyState);
            ApplyState(mgr.CurrentState);
        }

        private void Update()
        {
            // Retour progressif vers l'échelle cible (punch)
            _currentScale = Mathf.Lerp(_currentScale, _targetScale, Time.deltaTime * punchSpeed);
            transform.localScale = Vector3.one * _currentScale;
        }

        // ─────────────────────────────────────────────────────────

        private void ApplyState(TamagotchiManager.StitchState state)
        {
            if (_img != null)
            {
                _img.color = state switch
                {
                    TamagotchiManager.StitchState.Happy    => ColHappy,
                    TamagotchiManager.StitchState.Hungry   => ColHungry,
                    TamagotchiManager.StitchState.Sad      => ColSad,
                    TamagotchiManager.StitchState.Sleepy   => ColSleepy,
                    TamagotchiManager.StitchState.Sleeping => ColSleeping,
                    TamagotchiManager.StitchState.Eating   => ColEating,
                    TamagotchiManager.StitchState.Playing  => ColPlaying,
                    TamagotchiManager.StitchState.Dirty    => ColDirty,
                    TamagotchiManager.StitchState.Angry    => ColAngry,
                    _                                      => ColNeutral,
                };

                if (spriteNeutral != null)
                {
                    _img.sprite = state switch
                    {
                    TamagotchiManager.StitchState.Happy    => spriteHappy    ?? spriteNeutral,
                    TamagotchiManager.StitchState.Sad      => spriteSad      ?? spriteNeutral,
                    TamagotchiManager.StitchState.Angry    => spriteSad      ?? spriteNeutral,
                        TamagotchiManager.StitchState.Sleepy   => spriteSleeping ?? spriteNeutral,
                        TamagotchiManager.StitchState.Sleeping => spriteSleeping ?? spriteNeutral,
                        TamagotchiManager.StitchState.Eating   => spriteEating   ?? spriteNeutral,
                        TamagotchiManager.StitchState.Playing  => spritePlaying  ?? spriteNeutral,
                        _                                      => spriteNeutral,
                    };
                }
            }

            // Bone animation
            if (animator != null)
            {
                if (state == TamagotchiManager.StitchState.Sleeping)
                {
                    animator.Play(HashSleeping, 0);
                }
                else if (_prevState == TamagotchiManager.StitchState.Sleeping)
                {
                    // Leaving sleep: fire the cancel trigger so the controller transitions back to Idle
                    animator.SetTrigger(HashCancel);
                }
            }

            _prevState = state;

            // Zzz effect
            if (sleepZzz != null)
            {
                if (state == TamagotchiManager.StitchState.Sleeping) sleepZzz.StartZzz();
                else                                                  sleepZzz.StopZzz();
            }

            // Punch d'échelle sur action
            if (state is TamagotchiManager.StitchState.Eating
                      or TamagotchiManager.StitchState.Playing
                      or TamagotchiManager.StitchState.Happy
                      or TamagotchiManager.StitchState.Angry)
            {
                _currentScale = punchScale;
            }
            _targetScale = 1f;
        }
    }
}
