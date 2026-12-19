using NUnit.Framework;
using UnityEngine;
using BallXPitt.ScriptableObjects;
using System.Reflection;

public class LevelConfigTests
{
    private LevelConfig config;

    [SetUp]
    public void SetUp()
    {
        config = ScriptableObject.CreateInstance<LevelConfig>();
    }

    [TearDown]
    public void TearDown()
    {
        if (config != null)
        {
            Object.DestroyImmediate(config);
        }
    }

    [Test]
    public void OnValidate_SwapsInvertedSpawnBounds()
    {
        config.minX = 5f;
        config.maxX = -5f;

        MethodInfo onValidateMethod = typeof(LevelConfig).GetMethod("OnValidate", BindingFlags.NonPublic | BindingFlags.Instance);
        onValidateMethod.Invoke(config, null);

        Assert.LessOrEqual(config.minX, config.maxX);
    }

    [Test]
    public void OnValidate_ClampsInvalidRules()
    {
        config.maxBalls = 0;
        config.scoreToWin = -10;
        config.levelIndex = -1;

        MethodInfo onValidateMethod = typeof(LevelConfig).GetMethod("OnValidate", BindingFlags.NonPublic | BindingFlags.Instance);
        onValidateMethod.Invoke(config, null);

        Assert.GreaterOrEqual(config.maxBalls, 1);
        Assert.GreaterOrEqual(config.scoreToWin, 0);
        Assert.GreaterOrEqual(config.levelIndex, 0);
    }
}
