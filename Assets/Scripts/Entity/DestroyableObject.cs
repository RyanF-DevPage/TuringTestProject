using UnityEngine;

namespace TuringTest
{
    public abstract class DestroyableObject : MonoBehaviour, IDestroyable
    {
        public virtual void OnCollided()
        {
            Destroy(gameObject);
        }

    }
}