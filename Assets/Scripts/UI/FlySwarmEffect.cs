using UnityEngine;

namespace TamagoStitch
{
    public class FlySwarmEffect : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer[] flyRenderers;
        [SerializeField] private Sprite[] animationFrames;
        [SerializeField] private Vector2 centerOffset = new(0f, 0.65f);
        [SerializeField] private Vector2 orbitRadius = new(0.45f, 0.22f);
        [SerializeField] private float orbitSpeed = 95f;
        [SerializeField] private float frameRate = 10f;

        public int FlyCount => flyRenderers == null ? 0 : flyRenderers.Length;

        private void Reset()
        {
            flyRenderers = GetComponentsInChildren<SpriteRenderer>(true);
        }

        private void Awake()
        {
            if (flyRenderers == null || flyRenderers.Length == 0)
                flyRenderers = GetComponentsInChildren<SpriteRenderer>(true);
        }

        private void OnEnable()
        {
            ApplyFrame(0);
        }

        private void OnValidate()
        {
            orbitRadius.x = Mathf.Max(0f, orbitRadius.x);
            orbitRadius.y = Mathf.Max(0f, orbitRadius.y);
            orbitSpeed = Mathf.Max(0f, orbitSpeed);
            frameRate = Mathf.Max(1f, frameRate);
        }

        private void Update()
        {
            if (flyRenderers == null || flyRenderers.Length == 0)
                return;

            int frameIndex = animationFrames == null || animationFrames.Length == 0
                ? -1
                : Mathf.FloorToInt(Time.time * frameRate) % animationFrames.Length;

            for (int i = 0; i < flyRenderers.Length; i++)
            {
                SpriteRenderer fly = flyRenderers[i];
                if (fly == null)
                    continue;

                float phase = Time.time * orbitSpeed + i * (360f / flyRenderers.Length);
                float radians = phase * Mathf.Deg2Rad;
                fly.transform.localPosition = new Vector3(
                    centerOffset.x + Mathf.Cos(radians) * orbitRadius.x,
                    centerOffset.y + Mathf.Sin(radians * 1.25f) * orbitRadius.y,
                    -0.04f - i * 0.01f);
                fly.flipX = Mathf.Cos(radians) < 0f;

                if (frameIndex >= 0)
                    fly.sprite = animationFrames[(frameIndex + i) % animationFrames.Length];
            }
        }

        private void ApplyFrame(int frameIndex)
        {
            if (animationFrames == null || animationFrames.Length == 0 || flyRenderers == null)
                return;

            for (int i = 0; i < flyRenderers.Length; i++)
            {
                if (flyRenderers[i] != null)
                    flyRenderers[i].sprite = animationFrames[(frameIndex + i) % animationFrames.Length];
            }
        }
    }
}
