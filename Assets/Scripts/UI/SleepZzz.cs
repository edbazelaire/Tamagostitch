using UnityEngine;

namespace TamagoStitch
{
    [RequireComponent(typeof(ParticleSystem))]
    public class SleepZzz : MonoBehaviour
    {
        [Tooltip("Material with a 'z' sprite texture — leave empty for the default particle look.")]
        [SerializeField] private Material particleMaterial;

        private ParticleSystem _ps;

        // ─────────────────────────────────────────────────────────

        private void Awake()
        {
            _ps = GetComponent<ParticleSystem>();
            ConfigureSystem();
        }

        public void StartZzz()
        {
            gameObject.SetActive(true);
            if (_ps == null) _ps = GetComponent<ParticleSystem>();
            _ps.Play(true);
        }

        public void StopZzz()
        {
            if (_ps != null)
                _ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            gameObject.SetActive(false);
        }

        // ─────────────────────────────────────────────────────────

        private void ConfigureSystem()
        {
            // ── Main ──────────────────────────────────────────────
            var main             = _ps.main;
            main.loop            = true;
            main.startLifetime   = new ParticleSystem.MinMaxCurve(2.0f, 2.8f);
            main.startSpeed      = new ParticleSystem.MinMaxCurve(0.6f, 1.1f);
            main.startSize       = new ParticleSystem.MinMaxCurve(0.25f, 0.45f);
            main.startColor      = new ParticleSystem.MinMaxGradient(new Color(0.55f, 0.45f, 0.85f, 1f));
            main.maxParticles    = 12;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = 0f;
            main.playOnAwake     = false;

            // ── Emission: one burst every ~0.85 s ─────────────────
            var emission = _ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[]
            {
                new ParticleSystem.Burst(1, 1, 1, 1, 0.85f)
            });

            // ── Shape: narrow upward cone ─────────────────────────
            var shape       = _ps.shape;
            shape.enabled   = true;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle     = 10f;
            shape.radius    = 0.01f;

            // ── Velocity over lifetime: gentle horizontal sway ────
            var vel     = _ps.velocityOverLifetime;
            vel.enabled = true;
            vel.space   = ParticleSystemSimulationSpace.Local;
            vel.x       = new ParticleSystem.MinMaxCurve(-0.15f, 0.15f);
            vel.y       = new ParticleSystem.MinMaxCurve(0f);
            vel.z       = new ParticleSystem.MinMaxCurve(0f);

            // ── Size over lifetime: pop in, hold, gentle fade out ─
            var sizeOverLifetime    = _ps.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            var sizeCurve = new AnimationCurve(
                new Keyframe(0.00f, 0.20f, 0f, 3f),
                new Keyframe(0.25f, 1.00f, 0f, 0f),
                new Keyframe(1.00f, 0.70f, 0f, 0f)
            );
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, sizeCurve);

            // ── Color over lifetime: fade out in last 35% ─────────
            var colorOverLifetime    = _ps.colorOverLifetime;
            colorOverLifetime.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(
                new GradientColorKey[]
                {
                    new(new Color(0.55f, 0.45f, 0.85f), 0f),
                    new(new Color(0.55f, 0.45f, 0.85f), 1f)
                },
                new GradientAlphaKey[]
                {
                    new(1f, 0.00f),
                    new(1f, 0.65f),
                    new(0f, 1.00f)
                }
            );
            colorOverLifetime.color = new ParticleSystem.MinMaxGradient(gradient);

            // ── Renderer ──────────────────────────────────────────
            var rend          = _ps.GetComponent<ParticleSystemRenderer>();
            rend.renderMode   = ParticleSystemRenderMode.Billboard;
            rend.sortingOrder = 10;
            if (particleMaterial != null)
                rend.material = particleMaterial;
        }
    }
}
