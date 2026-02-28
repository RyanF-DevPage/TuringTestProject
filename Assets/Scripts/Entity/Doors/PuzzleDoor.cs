using UnityEngine;

namespace TuringTest
{
    public class PuzzleDoor : MonoBehaviour
    {
        protected DoorAnimationController animationController;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        protected virtual void Start()
        {
            animationController = GetComponent<DoorAnimationController>();
        }
    }
}
