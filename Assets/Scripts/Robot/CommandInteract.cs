using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace TuringTest
{
    public class CommandInteract : MonoBehaviour
    {
        Queue<Command> commands = new();

        [SerializeField] private NavMeshAgent agent;
        [SerializeField] private GameObject moveToPointer;
        [SerializeField] private Camera cam;

        Command currentCommand;
        PlayerInput playerInput;


        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            playerInput = PlayerInput.GetInstance();
            cam = Camera.main;
        }

        // Update is called once per frame
        void Update()
        {
            if (playerInput.CommandPressed)
            {
                CommandSend();
            }
            ProcessCommands();
        }

        private void CommandSend()
        {
            Ray ray = cam.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.transform.CompareTag("Ground"))
                {
                    GameObject pointer = Instantiate(moveToPointer);
                    pointer.transform.position = hit.point;
                    commands.Enqueue(new MoveCommand(agent, hit.point));
                }
                else if (hit.transform.CompareTag("Builder"))
                {
                    commands.Enqueue(new BuildCommand(agent, hit.transform.GetComponent<Builder>()));
                }

            }

        }

        void ProcessCommands()
        {
            if (currentCommand != null && !currentCommand.isComplete) return;
            if (commands.Count == 0) return;

            currentCommand = commands.Dequeue();
            currentCommand.Execute();
        }
    }
}
