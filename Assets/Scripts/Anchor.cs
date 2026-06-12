using System.Collections.Generic;
using UnityEngine;

namespace GravityHook
{
    public class Anchor : MonoBehaviour
    {
        public static readonly List<Anchor> All = new List<Anchor>();

        public float BaseScale = 0.6f;

        private SpriteRenderer _sr;
        private float _pulse;
        private static readonly Color Idle = new Color(0.5f, 0.8f, 1f);
        private static readonly Color Hooked = new Color(0.4f, 1f, 0.7f);

        private void Awake() => _sr = GetComponent<SpriteRenderer>();
        private void OnEnable() => All.Add(this);
        private void OnDisable() => All.Remove(this);

        public void SetHooked(bool hooked)
        {
            if (_sr != null) _sr.color = hooked ? Hooked : Idle;
        }

        private void Update()
        {
            _pulse += Time.deltaTime * 3f;
            float s = (1f + Mathf.Sin(_pulse) * 0.08f) * BaseScale;
            transform.localScale = new Vector3(s, s, 1f);
        }

        public static Anchor FindNearest(Vector2 point, float maxRange)
        {
            Anchor best = null;
            float bestSqr = maxRange * maxRange;
            for (int i = 0; i < All.Count; i++)
            {
                float d = ((Vector2)All[i].transform.position - point).sqrMagnitude;
                if (d <= bestSqr) { bestSqr = d; best = All[i]; }
            }
            return best;
        }
    }
}
