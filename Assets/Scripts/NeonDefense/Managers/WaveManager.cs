using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NeonDefense.Core;
using NeonDefense.ScriptableObjects;
using NeonDefense.Enemies;

namespace NeonDefense.Managers
{
    public class WaveManager : MonoBehaviour
    {
        [SerializeField] private List<WaveConfig> waves;
        [SerializeField] private List<Transform> waypoints;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private float timeBetweenWaves = 5f;
        [SerializeField] private bool autoStart = false;

        private int currentWaveIndex = 0;
        private int activeEnemies = 0;
        private bool isSpawning = false;

        private void OnEnable()
        {
            GameEvents.OnEnemyKilled += HandleEnemyKilled;
            GameEvents.OnEnemyReachedGoal += HandleEnemyReachedGoal;
        }

        private void OnDisable()
        {
            GameEvents.OnEnemyKilled -= HandleEnemyKilled;
            GameEvents.OnEnemyReachedGoal -= HandleEnemyReachedGoal;
        }

        private void Start()
        {
            if (!ValidateSetup()) { enabled = false; return; }
            if (autoStart && waves.Count > 0)
            {
                StartCoroutine(StartWaveCoroutine());
            }
        }

        private bool ValidateSetup()
        {
            if (waves == null) return Fail("Waves list is not assigned.");
            if (spawnPoint == null) return Fail("spawnPoint is not assigned.");
            if (waypoints == null || waypoints.Count == 0) return Fail("At least one waypoint is required.");
            return true;
        }

        private bool Fail(string message)
        {
            Debug.LogError($"WaveManager: {message}", this);
            return false;
        }

        private IEnumerator StartWaveCoroutine()
        {
            if (currentWaveIndex >= waves.Count) yield break;
            GameEvents.OnWaveStart?.Invoke(currentWaveIndex);
            isSpawning = true;
            WaveConfig currentWave = waves[currentWaveIndex];

            if (currentWave == null || currentWave.enemyGroups == null)
            {
                Debug.LogError($"WaveManager: Wave {currentWaveIndex} is missing enemy groups; skipping wave.", this);
            }
            else
            {
                foreach (EnemyGroup group in currentWave.enemyGroups)
                {
                    if (group.enemyConfig == null || group.enemyConfig.prefab == null)
                    {
                        Debug.LogError($"WaveManager: Wave {currentWaveIndex} has an enemy group without EnemyConfig or prefab; skipping group.", this);
                        continue;
                    }
                    bool groupFailed = false;
                    for (int i = 0; i < group.count; i++)
                    {
                        if (!SpawnEnemy(group.enemyConfig))
                        {
                            groupFailed = true;
                            break;
                        }
                        if (group.spawnRate <= 0f) yield return null;
                        else yield return new WaitForSeconds(group.spawnRate);
                    }
                    if (!groupFailed) yield return new WaitForSeconds(currentWave.timeBetweenGroups);
                }
            }
            isSpawning = false;
            CheckWaveEndAndTriggerEvent();
        }

        private bool SpawnEnemy(EnemyConfig config)
        {
            if (EnemyPool.Instance == null)
            {
                Debug.LogError("WaveManager: EnemyPool.Instance is not available; skipping spawn.", this);
                return false;
            }
            Enemy newEnemy = EnemyPool.Instance.Get(config.prefab);
            if (newEnemy == null) return false;
            newEnemy.transform.position = spawnPoint.position;
            newEnemy.transform.rotation = spawnPoint.rotation;
            newEnemy.Initialize(config, waypoints);
            activeEnemies++;
            return true;
        }

        private void HandleEnemyKilled(Enemy enemy)
        {
            activeEnemies--;
            CheckWaveEndAndTriggerEvent();
        }

        private void HandleEnemyReachedGoal(Enemy enemy, int damage)
        {
            activeEnemies--;
            CheckWaveEndAndTriggerEvent();
        }

        private void CheckWaveEndAndTriggerEvent()
        {
            if (!isSpawning && activeEnemies <= 0)
            {
                GameEvents.OnWaveEnd?.Invoke(currentWaveIndex);
                UpdateWaveIndexAndScheduleNext();
            }
        }

        private void UpdateWaveIndexAndScheduleNext()
        {
            currentWaveIndex++;
            if (currentWaveIndex < waves.Count)
            {
                Invoke(nameof(StartNextWave), timeBetweenWaves);
            }
        }

        private void StartNextWave()
        {
            StartCoroutine(StartWaveCoroutine());
        }
    }
}
