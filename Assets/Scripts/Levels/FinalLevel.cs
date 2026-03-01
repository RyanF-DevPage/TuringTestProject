using UnityEngine;

namespace TuringTest
{
    public class FinalLevel : MonoBehaviour
    {
        [SerializeField] GameObject enemyPrefab;
        [SerializeField] GameObject doorPrefab;

        Enemy enemy;
        Door door;

        private void Awake()
        {
            enemy = enemyPrefab.GetComponent<Enemy>();
            door = doorPrefab.GetComponent<Door>();
            
        }
    }
}
