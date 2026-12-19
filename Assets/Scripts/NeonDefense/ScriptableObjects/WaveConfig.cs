using System;
using System.Collections.Generic;
using UnityEngine;
using NeonDefense.ScriptableObjects;

namespace NeonDefense.ScriptableObjects
{
    [Serializable]
    public struct EnemyGroup
    {
        public EnemyConfig enemyConfig;
        public int count;
        public float spawnRate;
    }

    [CreateAssetMenu(fileName = "NewWaveConfig", menuName = "NeonDefense/Wave Config")]
    public class WaveConfig : ScriptableObject
    {
        public List<EnemyGroup> enemyGroups = new List<EnemyGroup>();
        public float timeBetweenGroups = 2f;

        private void OnValidate()
        {
            timeBetweenGroups = Mathf.Max(0f, timeBetweenGroups);
            if (enemyGroups == null) return;

            for (int i = 0; i < enemyGroups.Count; i++)
            {
                EnemyGroup group = enemyGroups[i];
                group.count = Mathf.Max(0, group.count);
                group.spawnRate = Mathf.Max(0f, group.spawnRate);
                if (group.enemyConfig == null)
                {
                    Debug.LogWarning($"WaveConfig '{name}': Enemy group {i} has no EnemyConfig.", this);
                }
                enemyGroups[i] = group;
            }
        }
    }
}