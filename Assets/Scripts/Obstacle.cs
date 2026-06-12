using UnityEngine;

namespace GravityHook
{
    [RequireComponent(typeof(Collider2D))]
    public class Obstacle : MonoBehaviour
    {
        public int Damage = 1;
    }
}
