using UnityEngine;

namespace TuringTest
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 6f, sprintSpeed = 12f, gravity = -9.81f, jumpHeight = 2f;

        private CharacterController controller;
        private PlayerInput input;
        private Vector3 velocity;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            input = PlayerInput.GetInstance();
        }

        // Update is called once per frame
        void Update()
        {
            Move();
            ApplyGravity();
            Jump();
        }

        private void Jump()
        {
            if (controller.isGrounded && velocity.y < 0)
                velocity.y = -2f;

            if (controller.isGrounded && input.JumpPressed)
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        private void Move()
        {
  

            Vector2 moveInput = input.MoveInput;
            Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;
            float currentSpeed = Sprint();
            controller.Move(currentSpeed * Time.deltaTime * move);


        }

        private float Sprint()
        {

            if (controller.isGrounded && input.SprintPressed)
                return sprintSpeed;
            else
                return moveSpeed;

        }

        private void ApplyGravity()
        {
            velocity.y += gravity * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);
        }
    }
}