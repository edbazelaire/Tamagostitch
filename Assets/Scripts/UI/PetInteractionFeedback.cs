using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TamagoStitch
{
    public enum PetFeedbackStat
    {
        Hunger,
        Happiness,
        Energy,
        Cleanliness
    }

    public class PetInteractionFeedback : MonoBehaviour
    {
        [Header("Transform Feedback")]
        [SerializeField] private Transform punchTarget;
        [SerializeField] private float positivePunchScale = 1.08f;
        [SerializeField] private float negativeShakeDistance = 0.045f;
        [SerializeField] private float transformFeedbackDuration = 0.18f;

        [Header("Particles")]
        [SerializeField] private int maxTransientEffects = 24;
        [SerializeField] private int sortingOrder = 14;
        [SerializeField] private Vector3 localSpawnOffset = new(0f, 0.72f, -0.08f);
        [SerializeField] private Vector2 spawnSpread = new(0.28f, 0.12f);
        [SerializeField] private float particleLifetime = 0.55f;

        private static Sprite _dotSprite;
        private readonly List<GameObject> _activeEffects = new();
        private Coroutine _transformRoutine;
        private Vector3 _baseScale;
        private Vector3 _baseLocalPosition;

        public int ActiveEffectCount => _activeEffects.Count;
        public int MaxTransientEffects => maxTransientEffects;

        private void Awake()
        {
            if (punchTarget == null)
                punchTarget = transform;

            _baseScale = punchTarget.localScale;
            _baseLocalPosition = punchTarget.localPosition;
        }

        private void OnDisable()
        {
            ClearTransientEffects();
            if (punchTarget != null)
            {
                punchTarget.localScale = _baseScale;
                punchTarget.localPosition = _baseLocalPosition;
            }
        }

        public void PlayPositiveFeedback()
        {
            PlayPunch(positivePunchScale);
            SpawnBurst(new Color(1f, 0.55f, 0.72f, 0.92f), 6, 0.18f);
        }

        public void PlayNegativeFeedback()
        {
            PlayShake();
            SpawnBurst(new Color(0.55f, 0.45f, 0.38f, 0.82f), 5, 0.12f);
        }

        public void PlayStatIncreaseFeedback(PetFeedbackStat stat)
        {
            PlayPunch(positivePunchScale);
            SpawnBurst(GetStatColor(stat, true), 5, 0.16f);
        }

        public void PlayStatDecreaseFeedback(PetFeedbackStat stat)
        {
            PlayShake();
            SpawnBurst(GetStatColor(stat, false), 4, 0.10f);
        }

        public void ClearTransientEffects()
        {
            for (int i = _activeEffects.Count - 1; i >= 0; i--)
            {
                if (_activeEffects[i] != null)
                    DestroyImmediateSafe(_activeEffects[i]);
            }

            _activeEffects.Clear();
        }

        private void PlayPunch(float scale)
        {
            if (!isActiveAndEnabled || punchTarget == null)
                return;

            RestartTransformRoutine(PunchRoutine(scale));
        }

        private void PlayShake()
        {
            if (!isActiveAndEnabled || punchTarget == null)
                return;

            RestartTransformRoutine(ShakeRoutine());
        }

        private void RestartTransformRoutine(IEnumerator routine)
        {
            if (_transformRoutine != null)
                StopCoroutine(_transformRoutine);

            _transformRoutine = StartCoroutine(routine);
        }

        private IEnumerator PunchRoutine(float scale)
        {
            float elapsed = 0f;
            while (elapsed < transformFeedbackDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / transformFeedbackDuration);
                float pulse = Mathf.Sin(t * Mathf.PI);
                punchTarget.localScale = Vector3.LerpUnclamped(_baseScale, _baseScale * scale, pulse);
                yield return null;
            }

            punchTarget.localScale = _baseScale;
            _transformRoutine = null;
        }

        private IEnumerator ShakeRoutine()
        {
            float elapsed = 0f;
            while (elapsed < transformFeedbackDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / transformFeedbackDuration);
                float shake = Mathf.Sin(t * Mathf.PI * 5f) * (1f - t);
                punchTarget.localPosition = _baseLocalPosition + Vector3.right * (shake * negativeShakeDistance);
                yield return null;
            }

            punchTarget.localPosition = _baseLocalPosition;
            _transformRoutine = null;
        }

        private void SpawnBurst(Color color, int count, float rise)
        {
            if (!isActiveAndEnabled)
                return;

            for (int i = 0; i < count; i++)
            {
                GameObject particle = new("PetFeedbackParticle");
                particle.transform.SetParent(transform, false);
                particle.transform.localPosition = localSpawnOffset + new Vector3(
                    Random.Range(-spawnSpread.x, spawnSpread.x),
                    Random.Range(-spawnSpread.y, spawnSpread.y),
                    0f);
                particle.transform.localScale = Vector3.one * Random.Range(0.06f, 0.11f);

                SpriteRenderer renderer = particle.AddComponent<SpriteRenderer>();
                renderer.sprite = GetDotSprite();
                renderer.color = color;
                renderer.sortingLayerName = "Character";
                renderer.sortingOrder = sortingOrder;

                _activeEffects.Add(particle);
                StartCoroutine(ParticleRoutine(particle, renderer, rise + Random.Range(0.04f, 0.14f)));
                TrimTransientEffects();
            }
        }

        private IEnumerator ParticleRoutine(GameObject particle, SpriteRenderer renderer, float rise)
        {
            float elapsed = 0f;
            Vector3 start = particle.transform.localPosition;
            Color startColor = renderer.color;

            while (elapsed < particleLifetime && particle != null)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / particleLifetime);
                particle.transform.localPosition = start + Vector3.up * (rise * t);
                particle.transform.localScale *= 1f + Time.deltaTime * 0.18f;
                renderer.color = new Color(startColor.r, startColor.g, startColor.b, startColor.a * (1f - t));
                yield return null;
            }

            _activeEffects.Remove(particle);
            if (particle != null)
                Destroy(particle);
        }

        private void TrimTransientEffects()
        {
            while (_activeEffects.Count > maxTransientEffects)
            {
                GameObject oldest = _activeEffects[0];
                _activeEffects.RemoveAt(0);
                if (oldest != null)
                    DestroyImmediateSafe(oldest);
            }
        }

        private static Color GetStatColor(PetFeedbackStat stat, bool increase)
        {
            if (!increase)
                return stat switch
                {
                    PetFeedbackStat.Cleanliness => new Color(0.45f, 0.34f, 0.22f, 0.86f),
                    PetFeedbackStat.Energy => new Color(0.42f, 0.35f, 0.70f, 0.86f),
                    PetFeedbackStat.Hunger => new Color(0.86f, 0.44f, 0.28f, 0.86f),
                    _ => new Color(0.70f, 0.36f, 0.42f, 0.86f)
                };

            return stat switch
            {
                PetFeedbackStat.Cleanliness => new Color(0.48f, 0.86f, 1f, 0.9f),
                PetFeedbackStat.Energy => new Color(0.66f, 0.58f, 1f, 0.9f),
                PetFeedbackStat.Hunger => new Color(0.44f, 0.92f, 0.48f, 0.9f),
                _ => new Color(1f, 0.62f, 0.78f, 0.9f)
            };
        }

        private static Sprite GetDotSprite()
        {
            if (_dotSprite != null)
                return _dotSprite;

            const int size = 32;
            Texture2D texture = new(size, size, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave,
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            Color[] pixels = new Color[size * size];
            Vector2 center = new((size - 1) * 0.5f, (size - 1) * 0.5f);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center) / (size * 0.5f);
                    float alpha = Mathf.Clamp01(1f - Mathf.SmoothStep(0.45f, 1f, distance));
                    pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            _dotSprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
            _dotSprite.hideFlags = HideFlags.HideAndDontSave;
            return _dotSprite;
        }

        private static void DestroyImmediateSafe(GameObject gameObject)
        {
            if (Application.isPlaying)
                Destroy(gameObject);
            else
                DestroyImmediate(gameObject);
        }
    }
}
