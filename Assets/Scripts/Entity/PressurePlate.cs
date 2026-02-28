using UnityEngine;
using UnityEngine.Events;

namespace TuringTest
{
    public class PressurePlate : MonoBehaviour
    {

        [SerializeField] private float checkRadius;
        [SerializeField] private LayerMask pickupLayer;
        [SerializeField] private Material triggerColor;

        public UnityEvent<PressurePlate> OnCubePlace;
        public UnityEvent<PressurePlate> OnCubeRemoved;


        private void OnCollisionEnter(Collision collision)
        {
            Collider[] hitColliders = Physics.OverlapSphere(transform.position, checkRadius, pickupLayer);

            foreach (Collider collider in hitColliders) 
            {
                if (collider.CompareTag("PickCube") && collider.GetComponent<PickCube>().GetHoverColor() == triggerColor)
                {
                    OnCubePlace?.Invoke(this);
                    break;
                }
            }
        }

        private void OnCollisionExit(Collision collision)
        {
            if (collision.gameObject.CompareTag("PickCube"))
            {
                OnCubeRemoved?.Invoke(this);
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, checkRadius);
        }


    }
}