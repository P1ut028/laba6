using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GravityHook
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Forward motion")]
        [SerializeField] private float forwardSpeed = 6f;
        [SerializeField] private float forwardAccelFree = 20f;
        [SerializeField] private float forwardAccelHooked = 5f;

        [Header("Gravity / swing")]
        [SerializeField] private float gravityAccel = 20f;
        [SerializeField] private float grabRange = 7f;
        [SerializeField] private float minTether = 1.5f;
        [SerializeField] private float maxTether = 5f;
        [SerializeField] private float pullStrength = 35f;
        [SerializeField] private float maxSpeed = 18f;

        [Header("Energy (spent while hooked)")]
        [SerializeField] private float maxEnergy = 100f;
        [SerializeField] private float drainRate = 35f;
        [SerializeField] private float regenRate = 25f;

        [Header("Damage feedback")]
        [SerializeField] private float invulnTime = 1.2f;

        public float Energy { get; private set; }
        public float MaxEnergy => maxEnergy;
        public bool IsHooked => _hooked != null;

        private Rigidbody2D _rb;
        private SpriteRenderer _sr;
        private LineRenderer _line;
        private ParticleSystem _hitFx;

        private Anchor _hooked;
        private float _tetherLen;
        private bool _holding;
        private float _invulnUntil;

        private static readonly Color FreeColor = new Color(1f, 0.85f, 0.3f);
        private static readonly Color HookColor = new Color(0.5f, 1f, 0.9f);

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _sr = GetComponent<SpriteRenderer>();
            _rb.gravityScale = 0f;
            Energy = maxEnergy;
            SetupVisuals();
        }

        private bool ReadHold()
        {
            var kb = Keyboard.current;
            if (kb != null && kb.spaceKey.isPressed) return true;
            var ms = Mouse.current;
            if (ms != null && ms.leftButton.isPressed) return true;
            var ts = Touchscreen.current;
            if (ts != null && ts.primaryTouch.press.isPressed) return true;
            return false;
        }

        private void Update()
        {
            var kb = Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame)
                GameManager.Instance?.TogglePause();

            bool playing = GameManager.Instance == null || GameManager.Instance.State == GameState.Playing;
            _holding = playing && ReadHold();

            if (_holding && _hooked != null)
                Energy = Mathf.Max(0f, Energy - drainRate * Time.deltaTime);
            else
                Energy = Mathf.Min(maxEnergy, Energy + regenRate * Time.deltaTime);

            UpdateVisuals();
        }

        private void FixedUpdate()
        {
            var gm = GameManager.Instance;
            if (gm != null && gm.State != GameState.Playing) return;

            Vector2 pos = _rb.position;
            Vector2 v = _rb.linearVelocity;

            if (_holding && Energy > 0f)
            {
                if (_hooked == null)
                {
                    var a = Anchor.FindNearest(pos, grabRange);
                    if (a != null)
                    {
                        _hooked = a;
                        _tetherLen = Mathf.Clamp(Vector2.Distance(pos, a.transform.position), minTether, maxTether);
                        _hooked.SetHooked(true);
                    }
                }
            }
            else
            {
                ReleaseHook();
            }
            if (_hooked != null &&
                (Energy <= 0f || Vector2.Distance(pos, _hooked.transform.position) > grabRange * 1.4f))
                ReleaseHook();

            v.y -= gravityAccel * Time.fixedDeltaTime;

            if (_hooked != null)
            {
                Vector2 toA = (Vector2)_hooked.transform.position - pos;
                float dist = toA.magnitude;
                if (dist > 0.001f)
                {
                    Vector2 dir = toA / dist;
                    if (dist > _tetherLen)
                    {
                        float excess = dist - _tetherLen;
                        v += dir * (excess * pullStrength * Time.fixedDeltaTime);
                        float outward = Vector2.Dot(v, -dir);
                        if (outward > 0f) v += dir * outward;
                    }
                }
            }

            float accel = (_hooked != null) ? forwardAccelHooked : forwardAccelFree;
            v.x = Mathf.MoveTowards(v.x, forwardSpeed, accel * Time.fixedDeltaTime);

            v = Vector2.ClampMagnitude(v, maxSpeed);
            _rb.linearVelocity = v;

            ScoreManager.Instance?.ReportDistance(_rb.position.x);
            CheckOffScreen();
        }

        private void ReleaseHook()
        {
            if (_hooked != null)
            {
                _hooked.SetHooked(false);
                _hooked = null;
            }
        }

        private void CheckOffScreen()
        {
            var cam = Camera.main;
            if (cam == null) return;
            float halfH = cam.orthographicSize;
            float halfW = halfH * cam.aspect;
            Vector2 c = cam.transform.position;
            if (_rb.position.y < c.y - halfH - 1.5f || _rb.position.x < c.x - halfW - 1.5f)
                GameManager.Instance?.GameOver();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var coin = other.GetComponent<Coin>();
            if (coin != null) { coin.Collect(); return; }

            var obs = other.GetComponent<Obstacle>();
            if (obs != null) TakeHit(obs.Damage);
        }

        private void TakeHit(int dmg)
        {
            if (Time.time < _invulnUntil) return;
            var gm = GameManager.Instance;
            if (gm == null || gm.State != GameState.Playing) return;

            _invulnUntil = Time.time + invulnTime;
            if (_hitFx != null) _hitFx.Emit(30);
            ReleaseHook();
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x * 0.3f, 6f);

            bool alive = gm.DamagePlayer(dmg);
            if (alive) StartCoroutine(FlashRoutine());
        }

        private IEnumerator FlashRoutine()
        {
            float end = Time.time + invulnTime;
            while (Time.time < end)
            {
                if (_sr != null) _sr.enabled = !_sr.enabled;
                yield return new WaitForSecondsRealtime(0.08f);
            }
            if (_sr != null) _sr.enabled = true;
        }

        private void SetupVisuals()
        {
            _line = gameObject.AddComponent<LineRenderer>();
            _line.material = new Material(Shader.Find("Sprites/Default"));
            _line.widthMultiplier = 0.08f;
            _line.positionCount = 2;
            _line.numCapVertices = 4;
            _line.useWorldSpace = true;
            _line.sortingOrder = 1;
            _line.enabled = false;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(new Color(0.5f, 1f, 0.8f), 0f), new GradientColorKey(new Color(0.3f, 0.8f, 1f), 1f) },
                new[] { new GradientAlphaKey(0.9f, 0f), new GradientAlphaKey(0.5f, 1f) });
            _line.colorGradient = grad;

            var fxGo = new GameObject("HitFX");
            fxGo.transform.SetParent(transform);
            fxGo.transform.localPosition = Vector3.zero;
            _hitFx = fxGo.AddComponent<ParticleSystem>();
            _hitFx.Stop();
            var main = _hitFx.main;
            main.startLifetime = 0.5f;
            main.startSpeed = 6f;
            main.startSize = 0.25f;
            main.startColor = new Color(1f, 0.4f, 0.3f);
            main.playOnAwake = false;
            main.maxParticles = 50;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var em = _hitFx.emission; em.enabled = false;
            var sh = _hitFx.shape; sh.shapeType = ParticleSystemShapeType.Circle; sh.radius = 0.2f;
            var rend = _hitFx.GetComponent<ParticleSystemRenderer>();
            rend.material = new Material(Shader.Find("Sprites/Default"));
            rend.sortingOrder = 6;
        }

        private void UpdateVisuals()
        {
            if (_sr != null && _sr.enabled)
            {
                Color target = (_hooked != null) ? HookColor : FreeColor;
                _sr.color = Color.Lerp(_sr.color, target, Time.deltaTime * 12f);
            }

            if (_line != null)
            {
                if (_hooked != null)
                {
                    _line.enabled = true;
                    _line.SetPosition(0, transform.position);
                    _line.SetPosition(1, _hooked.transform.position);
                }
                else _line.enabled = false;
            }
        }
    }
}
