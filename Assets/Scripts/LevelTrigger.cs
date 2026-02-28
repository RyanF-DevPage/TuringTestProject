using UnityEngine;

namespace TuringTest
{
    public class LevelTrigger : MonoBehaviour
    {
        [SerializeField] private LevelManager exitingLevel;

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                exitingLevel.LevelExit();
            }
        }

    }
}
