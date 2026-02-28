using UnityEngine;
using UnityEngine.AI;

namespace TuringTest
{
    public class EnemyController : MonoBehaviour
    {
        private EnemyState currentState;

        public Transform[] targetPoints;
        public Transform enemyEye;
        public float playerCheckDistance;
        public float checkRadius = 0.4f;
        public float maxPlayerDistance = 10f;
        public float minPlayerDistance = 2f;
        
        [HideInInspector] public NavMeshAgent agent;
        [HideInInspector] public Transform player;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            agent = GetComponent<NavMeshAgent>();
            currentState = new EnemyIdleState(this);
            currentState.OnStateEnter();
        }

        // Update is called once per frame
        void Update()
        {
            currentState.OnStateUpdate();
        }

        public void ChangeState(EnemyState newState)
        {
            currentState.OnStateExit();
            currentState = newState;
            currentState.OnStateEnter();
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(enemyEye.position, checkRadius);
            Gizmos.DrawWireSphere(enemyEye.position + enemyEye.forward * playerCheckDistance, checkRadius);

            Gizmos.DrawLine(enemyEye.position, enemyEye.position + enemyEye.forward * playerCheckDistance);
        }
    }
}