using UnityEngine;

namespace GravityHook
{
    public class ObstacleSpawner : MonoBehaviour
    {
        [Header("Streaming window")]
        [SerializeField] private float spawnAhead = 22f;
        [SerializeField] private float despawnBehind = 16f;

        [Header("Layout")]
        [SerializeField] private float minSpacing = 5.5f;
        [SerializeField] private float maxSpacing = 8f;
        [SerializeField] private float anchorBandMin = 1.5f;
        [SerializeField] private float anchorBandMax = 5.5f;
        [SerializeField] private float obstacleChance = 0.7f;
        [SerializeField] private float coinChance = 0.8f;

        private float _cursorX;
        private Transform _container;
        private Camera _cam;

        private void Start()
        {
            _cam = Camera.main;
            _container = new GameObject("SpawnedWorld").transform;
            _cursorX = (_cam != null ? _cam.transform.position.x : 0f) + 6f;

            for (int i = 0; i < 5; i++) SpawnSegment();
        }

        private void Update()
        {
            if (_cam == null) { _cam = Camera.main; return; }
            var gm = GameManager.Instance;
            if (gm != null && gm.State != GameState.Playing) return;

            float camX = _cam.transform.position.x;
            while (_cursorX < camX + spawnAhead) SpawnSegment();

            for (int i = _container.childCount - 1; i >= 0; i--)
            {
                var c = _container.GetChild(i);
                if (c.position.x < camX - despawnBehind) Destroy(c.gameObject);
            }
        }

        private void SpawnSegment()
        {
            float x = _cursorX;
            float anchorY = Random.Range(anchorBandMin, anchorBandMax);
            CreateAnchor(new Vector2(x, anchorY));

            if (Random.value < coinChance)
                CreateCoin(new Vector2(x + Random.Range(-1f, 1.5f), anchorY - Random.Range(2f, 3.5f)));

            if (Random.value < obstacleChance)
            {
                bool low = Random.value < 0.5f;
                float oy = low ? Random.Range(-4f, -2.5f) : anchorY + Random.Range(1.5f, 2.5f);
                float ox = x + Random.Range(1.5f, 3f);
                CreateObstacle(new Vector2(ox, oy),
                    new Vector2(Random.Range(0.8f, 1.4f), Random.Range(1.2f, 3f)));
            }

            _cursorX += Random.Range(minSpacing, maxSpacing);
        }

        private void CreateAnchor(Vector2 p)
        {
            var go = new GameObject("Anchor");
            go.transform.SetParent(_container);
            go.transform.position = p;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.Circle;
            sr.color = new Color(0.5f, 0.8f, 1f);
            sr.sortingOrder = 2;
            var a = go.AddComponent<Anchor>();
            a.BaseScale = 0.6f;

            var ring = new GameObject("Glow");
            ring.transform.SetParent(go.transform);
            ring.transform.localPosition = Vector3.zero;
            ring.transform.localScale = Vector3.one * 2.4f;
            var rs = ring.AddComponent<SpriteRenderer>();
            rs.sprite = SpriteFactory.Circle;
            rs.color = new Color(0.5f, 0.8f, 1f, 0.15f);
            rs.sortingOrder = 1;
        }

        private void CreateObstacle(Vector2 p, Vector2 size)
        {
            var go = new GameObject("Obstacle");
            go.transform.SetParent(_container);
            go.transform.position = p;
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.Square;
            sr.color = new Color(0.95f, 0.3f, 0.35f);
            sr.sortingOrder = 2;
            var bc = go.AddComponent<BoxCollider2D>();
            bc.isTrigger = true;
            go.AddComponent<Obstacle>();
        }

        private void CreateCoin(Vector2 p)
        {
            var go = new GameObject("Coin");
            go.transform.SetParent(_container);
            go.transform.position = p;
            go.transform.localScale = Vector3.one * 0.45f;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.Circle;
            sr.color = new Color(1f, 0.85f, 0.2f);
            sr.sortingOrder = 3;
            var cc = go.AddComponent<CircleCollider2D>();
            cc.isTrigger = true;
            go.AddComponent<Coin>();
        }
    }
}
