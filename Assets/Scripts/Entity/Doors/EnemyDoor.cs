using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

namespace TuringTest
{
    public class EnemyDoor: PuzzleDoor
    {
        [SerializeField] private List<GameObject> enemies;

        protected override void Start()
        {
            base.Start();
            animationController = GetComponent<DoorAnimationController>();
        }

        public void RemoveTarget(GameObject target)
        {
            enemies.Remove(target);
        }

        public void ToggleDoorState()
        {
            if (enemies.Count == 0)
                animationController.ToggleDoor(true);
        }
    }
}
