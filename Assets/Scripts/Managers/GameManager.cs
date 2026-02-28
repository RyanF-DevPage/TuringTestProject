using UnityEngine;
using UnityEngine.SceneManagement;

namespace TuringTest
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private LevelManager[] levels;

        private GameState currentState;
        private LevelManager currentLevel;
        private int currentLevelIndex = 0;
        private bool isInputActive = false;

        #region Singleton
        public static GameManager instance;
        private void Awake()
        {
            if (instance != null && instance != this) 
            { 
                Destroy(gameObject);
                return;
            }

            instance = this;
        }

        public static GameManager GetInstance()
        {
            return instance;
        }
        #endregion

        public bool IsInputActive()
        {
            return isInputActive;
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if (levels.Length > 0)
            {
                ChangeState(GameState.BriefingCutscene, levels[currentLevelIndex]);
            }
        }

        public void ChangeState(GameState state, LevelManager level)
        {
            currentLevel = level;
            currentState = state;

            switch (currentState)
            {
                case GameState.BriefingCutscene:
                    StartBriefing();
                    break;
                case GameState.LevelEnter:
                    LevelEnter();
                    break;
                case GameState.LevelUpdate:
                    LevelUpdate();
                    break;
                case GameState.LevelExit:
                    LevelExit();
                    break;
                case GameState.GameOver:
                    GameOver();
                    break;
                case GameState.GameEnd:
                    GameEnd();
                    break;
            }
        }

        private void GameEnd()
        {
            Debug.Log("GameEnding");

        }

        private void GameOver()
        {
            isInputActive = false;
            Debug.Log("Game over");
        }

        private void LevelExit()
        {
            Debug.Log("Level Exit");
            ChangeState(GameState.LevelEnter, levels[++currentLevelIndex]);
        }

        private void LevelUpdate()
        {
            Debug.Log("Running Current Level " + currentLevel.gameObject.name);
            currentLevel.LevelUpdate();
        }

        private void LevelEnter()
        {
            Debug.Log("Level Enter");
            isInputActive = true;
            currentLevel.LevelEnter();
            ChangeState(GameState.LevelUpdate, currentLevel);
        }

        private void StartBriefing()
        {
            Debug.Log("Briefing state started.");        
            isInputActive = false;
            ChangeState(GameState.LevelEnter, currentLevel);
        }

        public void RestartGame()
        {
            Scene currentScene = SceneManager.GetActiveScene();

            SceneManager.LoadScene(currentScene.name);
        }

        public void LoadScene(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }

        public void QuitGame()
        {
            Application.Quit();
            Debug.Log("Game Quit");
        }
    }
}
