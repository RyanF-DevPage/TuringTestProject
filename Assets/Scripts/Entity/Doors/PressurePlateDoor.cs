using System.Collections.Generic;
using UnityEngine;

namespace TuringTest
{
    public class PressurePlateDoor : PuzzleDoor
    {
        [SerializeField] private PressurePlate[] triggerPlates;

        
        private Dictionary<PressurePlate, bool> triggerStates = new();

        protected override void Start()
        {
            base.Start();
            foreach (PressurePlate plate in triggerPlates)
            {
                //Debug.Log(plate + "Plate is saved");
                triggerStates.Add(plate, false);
            }
        }

        public void ActivatePressurePlate(PressurePlate pressurePlate) { triggerStates[pressurePlate] = true; }
        public void DeactivatePressurePlate(PressurePlate pressurePlate) { triggerStates[pressurePlate] = false; }

        public void ToggleDoorState()
        {
            bool shouldOpen = true;
            foreach (var plate in triggerPlates)
            {
                if (triggerStates[plate] == false)
                {
                    shouldOpen = false;
                    break;
                }
            }
            animationController.ToggleDoor(shouldOpen);
        }
    }
}
