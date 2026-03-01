using UnityEngine;
using UnityEngine.Events;

namespace TuringTest
{
    public class LevelManager : MonoBehaviour
    {
        [SerializeField] private bool isFinalLevel;

        public UnityEvent onLevelEnter;
        public UnityEvent onLevelExit;
        public UnityEvent onLevelUpdate;
        public UnityEvent onGameOver;
        public UnityEvent onGameEnd;

        public void LevelEnter()
        {
            onLevelEnter?.Invoke();
        }

        public void LevelExit()
        {
            if (isFinalLevel)
            {
                onGameEnd?.Invoke();
                GameManager.GetInstance().ChangeState(GameState.GameEnd, this);
            }
            else
            {
                onLevelExit?.Invoke();
                GameManager.GetInstance().ChangeState(GameState.LevelExit, this);
            }
        }

        public void LevelUpdate()
        {
            onLevelUpdate?.Invoke();
        }
    }
}
