using UnityEngine;

namespace TuringTest
{

    public class Bullet : MonoBehaviour
    {
        private void OnCollisionEnter(Collision collision)
        {
            IDestroyable destroyable = collision.gameObject.GetComponent<IDestroyable>();

            if (destroyable != null) 
            {
                destroyable.OnCollided();

            }
            //Destroy(gameObject);

        }
    }
}
