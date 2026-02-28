using UnityEngine;

namespace TuringTest
{

    public class Bullet : MonoBehaviour
    {
        private readonly float damage = 30f;
        private void OnCollisionEnter(Collision collision)
        {
            IDestroyable destroyable = collision.gameObject.GetComponent<IDestroyable>();

            destroyable?.OnCollided();

            IDamageable damageable = collision.gameObject.GetComponent<IDamageable>();

            damageable?.TakeDamage(damage);
        }
    }
}
