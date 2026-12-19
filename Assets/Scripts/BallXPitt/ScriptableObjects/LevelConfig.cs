using UnityEngine;

namespace BallXPitt.ScriptableObjects
{
    [CreateAssetMenu(fileName = "NewLevelConfig", menuName = "BallXPitt/LevelConfig")]
    public class LevelConfig : ScriptableObject
    {
        [Header("Rules")]
        public int maxBalls = 10;
        public int scoreToWin = 1000;
        public int levelIndex = 1;

        [Header("Level Data")]
        public GameObject layoutPrefab;

        [Header("Spawn Bounds")]
        public float minX = -5f;
        public float maxX = 5f;
        public float spawnHeight = 10f;

        private void OnValidate()
        {
            maxBalls = Mathf.Max(1, maxBalls);
            scoreToWin = Mathf.Max(0, scoreToWin);
            levelIndex = Mathf.Max(0, levelIndex);
            if (minX > maxX)
            {
                float temp = minX;
                minX = maxX;
                maxX = temp;
            }
        }
    }
}
