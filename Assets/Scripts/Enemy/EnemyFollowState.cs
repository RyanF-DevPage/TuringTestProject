using UnityEngine;

namespace TuringTest
{
    public class EnemyFollowState : EnemyState

    {
        float distanceToPlayer;

        public EnemyFollowState(EnemyController enemy) : base(enemy)
        {
        }

        public override void OnStateEnter()
        {
            enemyController.agent.destination = enemyController.player.position;
            Debug.Log("Enemy is following player");
        }

        public override void OnStateExit()
        {
            Debug.Log("Enemy no longer following player");
        }

        public override void OnStateUpdate()
        {
            if(enemyController.player != null)
            {
                distanceToPlayer = Vector3.Distance(enemyController.transform.position, enemyController.player.position);
                if (distanceToPlayer > enemyController.maxPlayerDistance)
                {
                    enemyController.ChangeState(new EnemyIdleState(enemyController));
                }

                if (distanceToPlayer < enemyController.minPlayerDistance)
                {
                    enemyController.ChangeState(new EnemyAttackState(enemyController));
                }

                enemyController.agent.destination = enemyController.player.position;
            }
            else
            {
                enemyController.ChangeState(new EnemyIdleState(enemyController));
            }
        }


    }
}