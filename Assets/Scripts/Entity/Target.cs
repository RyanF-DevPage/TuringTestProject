using UnityEngine;
using UnityEngine.Events;

namespace TuringTest
{
    public class Target : DestroyableObject
    {
        public UnityEvent OnShot;

        public override void OnCollided()
        {
            base.OnCollided();
            OnShot?.Invoke();
        }
    }
}
