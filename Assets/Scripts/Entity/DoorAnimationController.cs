using System.Collections.Generic;
using UnityEngine;

namespace TuringTest
{
    public class DoorAnimationController : MonoBehaviour
    {
        private Animator doorAnimator;
        [SerializeField] private string isOpenParameter = "isOpen";

        private void Start()
        {
            doorAnimator = GetComponent<Animator>();

        }

        //public void DoorState()
        //{
        //    doorAnimator.SetBool(isOpenParameter, ToggleDoorState(triggerStates));
        //}

        public void ToggleDoor(bool isOpen)
        {
            doorAnimator.SetBool(isOpenParameter, isOpen);
        }




    }
}