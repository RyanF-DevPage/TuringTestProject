using UnityEngine;

namespace TuringTest
{
    public class EnemyAttackState : EnemyState
    {
        float distanceToPlayer;
        Health playerHealth;
        float damagePerSecond = -5f;

        public EnemyAttackState(EnemyController enemy) : base(enemy)
        {
            playerHealth = enemyController.player.GetComponent<Health>();
        }

        public override void OnStateEnter()
        {
            
        }

        public override void OnStateExit()
        {
            
        }

        public override void OnStateUpdate()
        {
            Attack();
            if (enemyController.player != null)
            {
                distanceToPlayer = Vector3.Distance(enemyController.transform.position, enemyController.player.position);
                if (distanceToPlayer > 2)
                {
                    enemyController.ChangeState(new EnemyFollowState(enemyController));
                }
                // will be updated to attack scripts
                enemyController.agent.destination = enemyController.player.position;
            }
            else
            {
                enemyController.ChangeState(new EnemyIdleState(enemyController));
            }
        }

        void Attack()
        {
            if (playerHealth != null)
            {
                playerHealth.ChangeHealth(damagePerSecond * Time.deltaTime);
            }
        }
    }
}
