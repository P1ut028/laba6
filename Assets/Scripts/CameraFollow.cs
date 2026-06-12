using UnityEngine;

namespace GravityHook
{
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] private float xOffset = 4f;
        [SerializeField] private float ySmooth = 3f;
        [SerializeField] private float yClampMin = -2f;
        [SerializeField] private float yClampMax = 4f;

        private Transform _target;
        private float _x;

        private void Start()
        {
            var p = FindObjectOfType<PlayerController>();
            if (p != null) _target = p.transform;
            _x = transform.position.x;
        }

        private void LateUpdate()
        {
            if (_target == null)
            {
                var p = FindObjectOfType<PlayerController>();
                if (p == null) return;
                _target = p.transform;
            }

            float targetX = _target.position.x + xOffset;
            _x = Mathf.Max(_x, targetX);
            float targetY = Mathf.Clamp(_target.position.y, yClampMin, yClampMax);
            float y = Mathf.Lerp(transform.position.y, targetY, Time.deltaTime * ySmooth);
            transform.position = new Vector3(_x, y, transform.position.z);
        }
    }
}
