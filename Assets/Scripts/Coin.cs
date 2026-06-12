using UnityEngine;

namespace GravityHook
{
    [RequireComponent(typeof(Collider2D))]
    public class Coin : MonoBehaviour
    {
        public int Value = 10;
        private float _spin;

        private void Update()
        {
            _spin += Time.deltaTime * 180f;
            transform.rotation = Quaternion.Euler(0, 0, _spin);
        }

        public void Collect()
        {
            ScoreManager.Instance?.AddScore(Value);
            Destroy(gameObject);
        }
    }
}
