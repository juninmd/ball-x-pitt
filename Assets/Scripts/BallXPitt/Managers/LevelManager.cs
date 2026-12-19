// Ball-x-Pitt System - Updated for Release Workflow (Code generated and updated)
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using BallXPitt.Core;
using BallXPitt.ScriptableObjects;
using BallXPitt.Factories;

namespace BallXPitt.Managers
{
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        [SerializeField] private LevelConfig currentLevelConfig;
        [SerializeField] private BallConfig defaultBallConfig;

        private readonly HashSet<Ball> _activeBallSet = new HashSet<Ball>();
        private int _ballsRemaining;
        private int _activeBalls;
        private bool _levelActive;
        private GameObject _layoutInstance;

        public int ActiveBalls => _activeBalls;
        public int BallsRemaining => _ballsRemaining;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        private void OnEnable()
        {
            GameEvents.OnBallSpawned += HandleBallSpawned;
            GameEvents.OnBallDestroyed += HandleBallDestroyed;
        }

        private void OnDisable()
        {
            GameEvents.OnBallSpawned -= HandleBallSpawned;
            GameEvents.OnBallDestroyed -= HandleBallDestroyed;
        }

        public void StartLevel(LevelConfig config)
        {
            if (config != null)
            {
                currentLevelConfig = config;
            }

            if (currentLevelConfig == null)
            {
                Debug.LogError("No LevelConfig assigned!");
                return;
            }

            _levelActive = false;
            if (_activeBallSet.Count > 0)
            {
                Ball[] activeBalls = new Ball[_activeBallSet.Count];
                _activeBallSet.CopyTo(activeBalls);
                foreach (Ball ball in activeBalls)
                {
                    if (ball != null)
                    {
                        ball.Despawn();
                    }
                }
            }
            _activeBallSet.Clear();
            _ballsRemaining = currentLevelConfig.maxBalls;
            _activeBalls = 0;
            _levelActive = true;
            if (_layoutInstance != null) Destroy(_layoutInstance);
            if (currentLevelConfig.layoutPrefab != null)
            {
                _layoutInstance = Instantiate(currentLevelConfig.layoutPrefab, Vector3.zero, Quaternion.identity);
            }

            GameEvents.OnLevelStarted?.Invoke(currentLevelConfig.levelIndex);
        }

        private void Update()
        {
            if (!_levelActive || currentLevelConfig == null) return;


            var mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.wasPressedThisFrame && _ballsRemaining > 0)
            {
                Vector3 mousePos = Camera.main.ScreenToWorldPoint(mouse.position.ReadValue());
                float clampedX = Mathf.Clamp(mousePos.x, currentLevelConfig.minX, currentLevelConfig.maxX);
                Vector3 spawnPos = new Vector3(clampedX, currentLevelConfig.spawnHeight, 0f);

                // Only spend a ball when one was actually spawned (missing config/pool/prefab returns null)
                if (BallFactory.CreateBall(defaultBallConfig, spawnPos) != null)
                {
                    _ballsRemaining--;
                }
            }
        }

        private void HandleBallSpawned(Ball ball)
        {
            if (!_levelActive || ball == null) return;
            if (_activeBallSet.Add(ball))
            {
                _activeBalls++;
            }
        }

        private void HandleBallDestroyed(Ball ball)
        {
            if (!_levelActive || ball == null) return;
            if (_activeBallSet.Remove(ball))
            {
                _activeBalls--;
            }
            CheckLevelCompletion();
        }

        private void CheckLevelCompletion()
        {
            if (!_levelActive) return;

            if (_activeBalls <= 0 && _ballsRemaining <= 0)
            {
                _levelActive = false;


                if (ScoreManager.Instance != null && ScoreManager.Instance.TotalScore >= currentLevelConfig.scoreToWin)
                {
                    Debug.Log("Level Won!");
                    GameEvents.OnLevelCompleted?.Invoke();
                }
                else
                {
                    Debug.Log("Game Over!");
                    GameEvents.OnGameOver?.Invoke();
                }
            }
        }
    }
}
