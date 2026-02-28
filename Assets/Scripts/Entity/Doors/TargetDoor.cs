using System.Collections.Generic;
using UnityEngine;

namespace TuringTest
{
    public class TargetDoor : PuzzleDoor
    {
        [SerializeField] private List<GameObject> targets;

        protected override void Start()
        {
            base.Start();
            animationController = GetComponent<DoorAnimationController>();    
        }

        public void RemoveTarget(GameObject target)
        {
            targets.Remove(target);
        }

        public void ToggleDoorState()
        {
            if (targets.Count == 0)
                animationController.ToggleDoor(true);
        }
    }
}
