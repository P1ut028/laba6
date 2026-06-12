using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GravityHook
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Config")]
        [SerializeField] private int maxLives = 3;
        [SerializeField] private string gameScene = "Game";
        [SerializeField] private string menuScene = "MainMenu";

        public GameState State { get; private set; } = GameState.Playing;
        public int Lives { get; private set; }
        public int MaxLives => maxLives;

        public event Action<GameState> OnStateChanged;
        public event Action<int> OnLivesChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            Lives = maxLives;
            Time.timeScale = 1f;
            State = GameState.Playing;
        }

        private void Start()
        {
            ScoreManager.Instance?.ResetScore();
            OnLivesChanged?.Invoke(Lives);
            OnStateChanged?.Invoke(State);
        }

        public bool DamagePlayer(int amount = 1)
        {
            if (State != GameState.Playing) return Lives > 0;
            Lives = Mathf.Max(0, Lives - amount);
            OnLivesChanged?.Invoke(Lives);
            if (Lives <= 0) { GameOver(); return false; }
            return true;
        }

        public void TogglePause()
        {
            if (State == GameState.Playing) PauseGame();
            else if (State == GameState.Paused) ResumeGame();
        }

        public void PauseGame()
        {
            if (State != GameState.Playing) return;
            State = GameState.Paused;
            Time.timeScale = 0f;
            OnStateChanged?.Invoke(State);
        }

        public void ResumeGame()
        {
            if (State != GameState.Paused) return;
            State = GameState.Playing;
            Time.timeScale = 1f;
            OnStateChanged?.Invoke(State);
        }

        public void GameOver()
        {
            if (State == GameState.GameOver) return;
            State = GameState.GameOver;
            Time.timeScale = 0f;
            ScoreManager.Instance?.CommitBest();
            OnStateChanged?.Invoke(State);
        }

        public void RestartGame()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(gameScene);
        }

        public void GoToMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(menuScene);
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
