using TMPro;
using UnityEngine;

namespace TuringTest
{
    public class ObjectiveManager : MonoBehaviour
    {
        [SerializeField] private TMP_Text objectiveText;

        #region Singleton
        public static ObjectiveManager instance;
        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
        }

        public static ObjectiveManager GetInstance()
        {
            return instance;
        }
        #endregion


        public void SetObjective(string objective)
        {
            objectiveText.text = "Current Objective: " + objective;
        }
    }
}
