using System.Collections.Generic;
using UnityEngine;

namespace TamagoStitch
{
    /// <summary>
    /// Generates dirt spots and soap bubbles on Fluff using SpriteRenderers.
    /// Must be a child of Fluff (world-space).
    /// Dirt spots are masked inside Body, bubbles are NOT masked.
    /// </summary>
    public class DirtOverlay : MonoBehaviour
    {
        [SerializeField] private float refreshThreshold = 3f;
        [SerializeField] private string sortingLayerName = "Character";
        [SerializeField] private int    baseSortingOrder = 2;

        /// <summary>Half-extents in local space for spot placement (corps de Fluff).</summary>
        [SerializeField] private Vector2 spawnExtents = new(0.15f, 0.25f);

        /// <summary>Offset vertical pour centrer sur le corps (pas les pieds).</summary>
        [SerializeField] private Vector2 spawnOffset = new(0f, 0f);

        [Header("Sprites")]
        [SerializeField] private Sprite[] bubbleSprites; // sous-sprites Bulles + Mousse
        [SerializeField] private Sprite[] dirtSprites;   // sous-sprites Dirt

        // ── Spot tracking ────────────────────────────────────────
        private class SpotData
        {
            public GameObject      go;
            public SpriteRenderer  sr;
            public float           health;   // 1.0 → 0.0 (scrubbed away)
            public float           baseSize;
        }

        private readonly List<SpotData>   _spots      = new();
        private readonly List<GameObject> _bubbles    = new();
        private readonly List<GameObject> _stars      = new();
        private readonly List<GameObject> _waterDrops = new();

        private float          _lastDirtLevel = -999f;
        private Sprite         _softCircle;
        private Sprite         _starSprite;
        private float          _refreshTimer;
        private bool           _frozenForBath;
        private SpriteMask     _bodyMask;
        private SpriteRenderer _bodySR;

        // ── Public read ──────────────────────────────────────────
        public int  SpotCount   => _spots.Count;
        public int  BubbleCount => _bubbles.Count;
        public bool HasBubbles  => _bubbles.Count > 0;
        public Vector2 WorldCenter => transform.TransformPoint(spawnOffset);

        public void SetDirtSprites(Sprite[] sprites)
        {
            dirtSprites = sprites;
            _lastDirtLevel = -999f;
        }

        // ─────────────────────────────────────────────────────────

        private void Awake()
        {
            _softCircle = CreateSoftCircle();
            _starSprite = CreateStarSprite();

            ResolveBodyMask();
        }

        // Sync the SpriteMask sprite with whatever frame the animator is showing,
        // so the mask shape always matches the current animation frame.
        private void LateUpdate()
        {
            if (_bodyMask != null && _bodySR != null && _bodyMask.sprite != _bodySR.sprite)
                _bodyMask.sprite = _bodySR.sprite;
        }

        private void Update()
        {
            if (_frozenForBath)
            {
                UpdateStars();
                UpdateWaterDrops();
                return;
            }
            if (TamagotchiManager.Instance == null) return;

            _refreshTimer += Time.deltaTime;
            if (_refreshTimer < 0.5f) return;
            _refreshTimer = 0f;

            float dirtLevel = 100f - TamagotchiManager.Instance.Cleanliness;
            if (Mathf.Abs(dirtLevel - _lastDirtLevel) >= refreshThreshold)
                GenerateSpots(dirtLevel);

            UpdateStars();
        }

        private void Start()
        {
            if (_frozenForBath || TamagotchiManager.Instance == null) return;
            GenerateSpots(100f - TamagotchiManager.Instance.Cleanliness);
        }

        // ── Bath Mode API ────────────────────────────────────────

        public void FreezeForBath() => _frozenForBath = true;

        public void UnfreezeAfterBath()
        {
            _frozenForBath = false;
            _lastDirtLevel = -999f;
            ClearAllStars();
            ClearAllWaterDrops();
        }

        public bool ContainsWorldPoint(Vector2 worldPos, float worldPadding)
        {
            Vector2 localPos = transform.InverseTransformPoint(worldPos);
            float maxScale = Mathf.Max(
                0.0001f,
                Mathf.Max(Mathf.Abs(transform.lossyScale.x), Mathf.Abs(transform.lossyScale.y)));
            float localPadding = worldPadding / maxScale;

            return localPos.x >= spawnOffset.x - spawnExtents.x - localPadding
                && localPos.x <= spawnOffset.x + spawnExtents.x + localPadding
                && localPos.y >= spawnOffset.y - spawnExtents.y - localPadding
                && localPos.y <= spawnOffset.y + spawnExtents.y + localPadding;
        }

        public bool ContainsSoapWorldPoint(Vector2 worldPos, float worldPadding)
        {
            if (_bodySR == null) ResolveBodyMask();
            if (_bodySR == null) return ContainsWorldPoint(worldPos, worldPadding);

            Bounds bodyBounds = _bodySR.bounds;
            bodyBounds.Expand(worldPadding * 2f);
            return bodyBounds.Contains(new Vector3(worldPos.x, worldPos.y, bodyBounds.center.z));
        }

        private void ResolveBodyMask()
        {
            Transform root = transform.root;

            _bodyMask = GetComponentInParent<SpriteMask>();
            if (_bodyMask == null && root != null)
                _bodyMask = root.GetComponentInChildren<SpriteMask>(true);

            _bodySR = _bodyMask != null ? _bodyMask.GetComponent<SpriteRenderer>() : GetComponentInParent<SpriteRenderer>();
            if (_bodySR == null && root != null)
                _bodySR = root.GetComponentInChildren<SpriteRenderer>(true);

            if (_bodyMask != null) _bodyMask.enabled = true;
        }

        /// <summary>Removes a single random spot — used by the auto-shower rinse.
        /// No bubbles: bubbles belong to the soap phase, not the rinse.</summary>
        public void RemoveRandomSpot()
        {
            if (_spots.Count == 0) return;
            int idx = Random.Range(0, _spots.Count);
            var spot = _spots[idx];
            _spots.RemoveAt(idx);
            if (spot.go == null) return;
            Destroy(spot.go);
        }

        /// <summary>
        /// Scrubs the single closest spot within reach of worldPos.
        /// Cleaning is one spot at a time — the player must move the cursor
        /// onto each spot to scrub it. Returns 1 if a spot was scrubbed, 0 otherwise.
        /// </summary>
        public int ScrubArea(Vector2 worldPos, float worldRadius, float scrubAmount)
        {
            // Prune nulls first so index bookkeeping during the search stays sane.
            for (int i = _spots.Count - 1; i >= 0; i--)
                if (_spots[i].go == null) _spots.RemoveAt(i);

            if (_spots.Count == 0) return 0;

            float scaleX = Mathf.Max(0.0001f, transform.lossyScale.x);
            Vector2 localPos    = transform.InverseTransformPoint(worldPos);
            float   localRadius = worldRadius / scaleX;

            SpotData closest     = null;
            int      closestIdx  = -1;
            float    closestDist = float.MaxValue;
            for (int i = 0; i < _spots.Count; i++)
            {
                var s = _spots[i];
                float dist = Vector2.Distance((Vector2)s.go.transform.localPosition, localPos);
                // Reach: cursor radius + the spot's own visible radius.
                if (dist > localRadius + s.baseSize * 0.5f) continue;
                if (dist < closestDist) { closestDist = dist; closestIdx = i; closest = s; }
            }

            if (closest == null) return 0;

            closest.health -= scrubAmount;

            if (closest.health <= 0f)
            {
                Vector3 spotLocal = closest.go.transform.localPosition;
                Destroy(closest.go);
                _spots.RemoveAt(closestIdx);
                SpawnBubble(spotLocal);
                SpawnBubble(spotLocal + RandomLocalOffset(0.06f));
                SpawnBubble(spotLocal + RandomLocalOffset(0.09f));
            }
            else
            {
                float scale = Mathf.Max(0.1f, closest.health);
                closest.go.transform.localScale = Vector3.one * (closest.baseSize * scale);
                var c = closest.sr.color;
                c.a = Mathf.Lerp(0.1f, 0.85f, closest.health);
                closest.sr.color = c;
            }
            return 1;
        }

        /// <summary>Spawn soap foam bubbles at a world-space position (called by BathMiniGame).</summary>
        public void SpawnFoamAt(Vector2 worldPos)
        {
            Vector3 localPos = transform.InverseTransformPoint(ClampToBodyBounds(worldPos));
            SpawnBubble(localPos);
            if (Random.value > 0.65f)
                SpawnBubble(localPos + RandomLocalOffset(0.05f));
        }

        private Vector3 ClampToBodyBounds(Vector2 worldPos)
        {
            if (_bodySR == null) ResolveBodyMask();
            if (_bodySR == null) return worldPos;

            Bounds bodyBounds = _bodySR.bounds;
            return new Vector3(
                Mathf.Clamp(worldPos.x, bodyBounds.min.x, bodyBounds.max.x),
                Mathf.Clamp(worldPos.y, bodyBounds.min.y, bodyBounds.max.y),
                transform.position.z);
        }

        // ── Bubbles (NOT masked — visible outside body) ─────────

        private Sprite GetRandomBubbleSprite()
        {
            if (bubbleSprites != null && bubbleSprites.Length > 0)
                return bubbleSprites[Random.Range(0, bubbleSprites.Length)];
            return _softCircle;
        }

        private Sprite GetRandomDirtSprite()
        {
            if (dirtSprites != null && dirtSprites.Length > 0)
                return dirtSprites[Random.Range(0, dirtSprites.Length)];
            return _softCircle;
        }

        private void SpawnBubble(Vector3 localPos)
        {
            var go = new GameObject("Bubble");
            go.transform.SetParent(transform, false);

            localPos += RandomLocalOffset(0.025f);
            go.transform.localPosition = localPos;

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = GetRandomBubbleSprite();
            sr.sortingLayerName = sortingLayerName;
            sr.sortingOrder     = baseSortingOrder + 1;
            sr.maskInteraction  = SpriteMaskInteraction.None;
            sr.color = new Color(1f, 1f, 1f, Random.Range(0.75f, 1f));

            float sz = Random.Range(0.10f, 0.16f) * 0.6f;
            go.transform.localScale = new Vector3(sz, sz, 1f);
            go.transform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(-25f, 25f));

            _bubbles.Add(go);
        }

        private Vector3 RandomLocalOffset(float worldRadius)
        {
            return transform.InverseTransformVector((Vector3)(Random.insideUnitCircle * worldRadius));
        }

        public void RemoveBubblesUntilCount(int targetCount)
        {
            targetCount = Mathf.Max(0, targetCount);
            while (_bubbles.Count > targetCount)
                RemoveOneBubble();
        }

        public void ClearBubbles(float fraction)
        {
            int toRemove = Mathf.Max(1, Mathf.RoundToInt(_bubbles.Count * fraction));
            for (int i = 0; i < toRemove && _bubbles.Count > 0; i++)
            {
                int idx = Random.Range(0, _bubbles.Count);
                if (_bubbles[idx] != null) Destroy(_bubbles[idx]);
                _bubbles.RemoveAt(idx);
            }
        }

        /// <summary>Removes a single random bubble with a soft fade-out + drift.</summary>
        public void RemoveOneBubble()
        {
            if (_bubbles.Count == 0) return;
            int idx = Random.Range(0, _bubbles.Count);
            var bubble = _bubbles[idx];
            _bubbles.RemoveAt(idx);
            if (bubble == null) return;
            StartCoroutine(FadeBubbleOut(bubble, 0.4f));
        }

        private System.Collections.IEnumerator FadeBubbleOut(GameObject go, float duration)
        {
            if (go == null) yield break;
            var sr = go.GetComponent<SpriteRenderer>();
            if (sr == null) { Destroy(go); yield break; }

            float startA = sr.color.a;
            float t = 0f;
            while (t < duration && go != null)
            {
                t += Time.deltaTime;
                var c = sr.color;
                c.a = Mathf.Lerp(startA, 0f, t / duration);
                sr.color = c;
                go.transform.localPosition += Vector3.up * Time.deltaTime * 0.05f;
                yield return null;
            }
            if (go != null) Destroy(go);
        }

        public void ClearAllBubbles()
        {
            foreach (var b in _bubbles)
                if (b != null) Destroy(b);
            _bubbles.Clear();
        }

        // ── Stars (essuyage) ────────────────────────────────────

        public void SpawnStar(Vector2 worldPos)
        {
            Vector3 localPos = transform.InverseTransformPoint(worldPos);
            for (int i = 0; i < 6; i++)
            {
                var go = new GameObject("Star");
                go.transform.SetParent(transform, false);
                Vector3 offset = (Vector3)(Random.insideUnitCircle * 0.16f);
                go.transform.localPosition = localPos + offset;

                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = _starSprite;
                sr.sortingLayerName = sortingLayerName;
                sr.sortingOrder     = baseSortingOrder + 5;
                sr.maskInteraction  = SpriteMaskInteraction.None;
                sr.color = new Color(1f, Random.Range(0.92f, 1f), Random.Range(0.45f, 0.8f), 1f);

                float sz = Random.Range(0.18f, 0.28f) * 0.6f;
                go.transform.localScale = new Vector3(sz, sz, 1f);
                go.transform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));

                _stars.Add(go);
            }
        }

        private void UpdateStars()
        {
            // Les étoiles montent et disparaissent
            for (int i = _stars.Count - 1; i >= 0; i--)
            {
                var go = _stars[i];
                if (go == null) { _stars.RemoveAt(i); continue; }

                go.transform.localPosition += Vector3.up * Time.deltaTime * 0.05f;
                var sr = go.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    var c = sr.color;
                    c.a -= Time.deltaTime * 0.9f;
                    sr.color = c;
                    if (c.a <= 0f)
                    {
                        Destroy(go);
                        _stars.RemoveAt(i);
                    }
                }
            }
        }

        public void ClearAllStars()
        {
            foreach (var s in _stars)
                if (s != null) Destroy(s);
            _stars.Clear();
        }

        // ── Water drops (auto-shower) ───────────────────────────

        public void SpawnWaterDrop()
        {
            var go = new GameObject("WaterDrop");
            go.transform.SetParent(transform, false);

            float xOffset = Random.Range(-spawnExtents.x * 0.95f, spawnExtents.x * 0.95f);
            float yStart  = spawnOffset.y + spawnExtents.y + Random.Range(0.10f, 0.30f);
            go.transform.localPosition = new Vector3(xOffset, yStart, -0.005f);

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite           = _softCircle;
            sr.sortingLayerName = sortingLayerName;
            sr.sortingOrder     = baseSortingOrder + 4;
            sr.maskInteraction  = SpriteMaskInteraction.None;
            sr.color            = new Color(0.55f, 0.85f, 1f, Random.Range(0.7f, 0.95f));

            float sz = Random.Range(0.045f, 0.08f);
            // Tall droplet shape.
            go.transform.localScale = new Vector3(sz * 0.45f, sz * 1.6f, 1f);

            _waterDrops.Add(go);
        }

        private void UpdateWaterDrops()
        {
            float yFloor = spawnOffset.y - spawnExtents.y * 0.6f;
            for (int i = _waterDrops.Count - 1; i >= 0; i--)
            {
                var go = _waterDrops[i];
                if (go == null) { _waterDrops.RemoveAt(i); continue; }

                go.transform.localPosition += Vector3.down * Time.deltaTime * 3f;
                var sr = go.GetComponent<SpriteRenderer>();
                if (sr == null) continue;

                if (go.transform.localPosition.y < yFloor)
                {
                    var c = sr.color;
                    c.a -= Time.deltaTime * 4f;
                    sr.color = c;
                    if (c.a <= 0f)
                    {
                        Destroy(go);
                        _waterDrops.RemoveAt(i);
                    }
                }
            }
        }

        public void ClearAllWaterDrops()
        {
            foreach (var w in _waterDrops)
                if (w != null) Destroy(w);
            _waterDrops.Clear();
        }

        // ── Dirt spots (masked inside Body) ─────────────────────

        public void GenerateSpots(float dirtLevel)
        {
            _lastDirtLevel = dirtLevel;

            if (dirtLevel < 5f)
            {
                ClearAllSpots();
                return;
            }

            int   targetCount = Mathf.RoundToInt(dirtLevel / 5f);   // 0 – 20
            float avgSize     = 0.15f + dirtLevel * 0.003f;

            // Remove excess spots when dirt decreased
            while (_spots.Count > targetCount)
            {
                int last = _spots.Count - 1;
                if (_spots[last].go != null) Destroy(_spots[last].go);
                _spots.RemoveAt(last);
            }

            // Add only the missing spots when dirt increased
            for (int i = _spots.Count; i < targetCount; i++)
            {
                var go = new GameObject($"DirtSpot_{i}");
                go.transform.SetParent(transform, false);

                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = GetRandomDirtSprite();
                sr.sortingLayerName = sortingLayerName;
                sr.sortingOrder     = baseSortingOrder;
                sr.maskInteraction  = SpriteMaskInteraction.VisibleInsideMask;

                float shade = Random.Range(0.08f, 0.25f);
                float hueShift = Random.Range(0.8f, 1.2f);
                sr.color = new Color(
                    shade * hueShift,
                    shade * 0.7f * Random.Range(0.7f, 1.3f),
                    shade * 0.3f * Random.Range(0.5f, 1.5f),
                    Random.Range(0.40f, 0.85f));

                float sz = avgSize * Random.Range(0.4f, 1.8f);
                go.transform.localScale = new Vector3(
                    sz * Random.Range(0.7f, 1.4f),
                    sz * Random.Range(0.7f, 1.4f),
                    1f);

                go.transform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));

                go.transform.localPosition = new Vector3(
                    spawnOffset.x + Random.Range(-spawnExtents.x, spawnExtents.x),
                    spawnOffset.y + Random.Range(-spawnExtents.y, spawnExtents.y),
                    -0.01f);

                _spots.Add(new SpotData
                {
                    go       = go,
                    sr       = sr,
                    health   = 1f,
                    baseSize = sz
                });
            }
        }

        /// <summary>Force-clear all remaining spots (timeout).</summary>
        public void ClearAllSpots()
        {
            foreach (var s in _spots)
                if (s.go != null) Destroy(s.go);
            _spots.Clear();
        }

        // ── Sprites utilitaires ─────────────────────────────────

        private static Sprite CreateSoftCircle()
        {
            const int size = 32;
            var tex    = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var center = new Vector2(size / 2f, size / 2f);
            float r    = size / 2f - 1f;

            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dist  = Vector2.Distance(new Vector2(x, y), center);
                float alpha = Mathf.Clamp01((r - dist) / 4f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }

            tex.Apply();
            tex.filterMode = FilterMode.Bilinear;
            return Sprite.Create(tex, new Rect(0, 0, size, size),
                                 new Vector2(0.5f, 0.5f), 100f);
        }

        private static Sprite CreateStarSprite()
        {
            const int size = 32;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float c = (size - 1) / 2f;
            float r = size / 2f;

            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float nx = (x - c) / r;
                float ny = (y - c) / r;
                float dist = Mathf.Sqrt(nx * nx + ny * ny);

                // Thin horizontal + vertical arms that fade toward the edge.
                float armH = Mathf.Clamp01(1f - Mathf.Abs(ny) * 6f) * Mathf.Clamp01(1f - dist);
                float armV = Mathf.Clamp01(1f - Mathf.Abs(nx) * 6f) * Mathf.Clamp01(1f - dist);
                // Bright opaque core.
                float core = Mathf.Clamp01(1f - dist * 2.8f);

                float alpha = Mathf.Clamp01(Mathf.Max(core, Mathf.Max(armH, armV)));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }

            tex.Apply();
            tex.filterMode = FilterMode.Bilinear;
            return Sprite.Create(tex, new Rect(0, 0, size, size),
                                 new Vector2(0.5f, 0.5f), 100f);
        }
    }
}
