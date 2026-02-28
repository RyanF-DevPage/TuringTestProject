using UnityEngine;

namespace TuringTest 
{
    [DefaultExecutionOrder(-100)]
    public class PlayerInput : MonoBehaviour
    {
        public Vector2 MoveInput { get; private set; }

        public Vector2 LookInput { get; private set; }

        public bool JumpPressed { get; private set; }
        public bool SprintPressed { get; private set; }
        public bool isShooting { get; private set; }
        public bool NextPressed { get; private set; }
        public bool InteractPressed { get; private set; }
        public bool CommandPressed { get; private set; }

        public PlayerInputAction actions;

        #region singleton
        private static PlayerInput instance;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(instance);
                return;
            }
            instance = this;
            actions = new PlayerInputAction();
        }
        public static PlayerInput GetInstance() { return instance; }
        #endregion


        private void OnEnable()
        {
            actions.Player.Enable();

            actions.Player.Move.performed += ctx => MoveInput = ctx.ReadValue<Vector2>();
            actions.Player.Move.canceled += _ => MoveInput = Vector2.zero;

            actions.Player.Look.performed += ctx => LookInput = ctx.ReadValue<Vector2>();
            actions.Player.Look.canceled += _ => LookInput = Vector2.zero;

            actions.Player.Jump.performed += ctx => JumpPressed = true;

            actions.Player.Attack.performed += _ => isShooting = true;

            actions.Player.Sprint.performed += ctx => SprintPressed = true;
            actions.Player.Sprint.canceled += _ => SprintPressed = false;

            actions.Player.Next.performed += ctx => NextPressed = true;

            actions.Player.Interact.performed += ctx => InteractPressed = true;

            actions.Player.Command.performed += ctx => CommandPressed = true;
        }

        private void LateUpdate()
        {
            JumpPressed = false;
            isShooting = false;
            NextPressed = false;
            InteractPressed = false;
            CommandPressed = false;
        }

        private void OnDisable()
        {
            actions.Player.Disable();  //unsubscribing to the action so that if the gameobject is turned off it isn't still tryign to access them
        }

    }
}
