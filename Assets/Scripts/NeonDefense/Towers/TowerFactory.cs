using UnityEngine;
using NeonDefense.Strategies;
using NeonDefense.ScriptableObjects;

namespace NeonDefense.Towers
{
    /// <summary>
    /// Factory responsible for creating Towers and injecting their strategies.
    /// </summary>
    public class TowerFactory : MonoBehaviour
    {
        /// <summary>
        /// Instantiates a tower based on the provided configuration.
        /// </summary>
        /// <param name="config">The configuration data for the tower.</param>
        /// <param name="position">The world position to place the tower.</param>
        /// <returns>The created Tower instance, or null if failed.</returns>
        public Tower CreateTower(TowerConfig config, Vector3 position)
        {
            if (config == null || config.prefab == null)
            {
                 Debug.LogWarning("Invalid TowerConfig!");
                 return null;
            }

            Tower tower = Instantiate(config.prefab, position, Quaternion.identity);
            IAttackStrategy strategy = CreateStrategy(config.attackStrategyType);
            tower.Initialize(config, strategy);
            return tower;
        }

        private IAttackStrategy CreateStrategy(AttackStrategyType type)
        {
            switch (type)
            {
                case AttackStrategyType.Laser: return new LaserAttackStrategy();
                case AttackStrategyType.Missile: return new MissileAttackStrategy();
                default: return new LaserAttackStrategy();
            }
        }
    }
}
