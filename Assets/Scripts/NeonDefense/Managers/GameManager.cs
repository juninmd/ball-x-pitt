using UnityEngine;
using NeonDefense.Core;
using UnityEngine.SceneManagement;

namespace NeonDefense.Managers
{
    public enum GameState
    {
        Playing,
        GameOver,
        Paused
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public GameState CurrentState { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            CurrentState = GameState.Playing;
        }

        private void OnEnable()
        {
            GameEvents.OnGameOver += HandleGameOver;
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        private void OnDisable()
        {
            GameEvents.OnGameOver -= HandleGameOver;
            SceneManager.sceneLoaded -= HandleSceneLoaded;
        }

        // This object outlives the reload, so Start() does not run again to leave the GameOver state.
        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (mode != LoadSceneMode.Single) return;
            CancelInvoke(nameof(RestartLevel));
            CurrentState = GameState.Playing;
        }

        private void HandleGameOver()
        {
            if (CurrentState == GameState.GameOver) return;

            CurrentState = GameState.GameOver;
            Debug.Log("Game Over! Restarting level in 5 seconds...");
            Invoke(nameof(RestartLevel), 5f);
        }

        private void RestartLevel()
        {
            // Simple restart logic
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
