using UnityEngine;
using UnityEngine.Events;

namespace TuringTest
{
    public class Enemy: DestroyableObject
    {
        public UnityEvent<Enemy> OnEliminated;

        public override void OnCollided()
        {
            Destroy(transform.parent.parent.gameObject);
            OnEliminated?.Invoke(this);
        }
    }
}
