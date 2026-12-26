using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using NeonDefense.Managers;
using System.Reflection;

public class GameManagerTests
{
    private GameObject managerGO;
    private GameManager manager;

    [SetUp]
    public void SetUp()
    {
        managerGO = new GameObject("GameManager");
        manager = managerGO.AddComponent<GameManager>();
    }

    [TearDown]
    public void TearDown()
    {
        if (managerGO != null)
        {
            Object.DestroyImmediate(managerGO);
        }
    }

    [Test]
    public void SceneReload_LeavesGameOver_SoTheNextDefeatIsHandled()
    {
        Call("HandleGameOver");
        Assert.AreEqual(GameState.GameOver, manager.CurrentState);

        Call("HandleSceneLoaded", default(Scene), LoadSceneMode.Single);
        Assert.AreEqual(GameState.Playing, manager.CurrentState);

        Call("HandleGameOver");
        Assert.AreEqual(GameState.GameOver, manager.CurrentState);
    }

    // MonoBehaviour messages do not run in EditMode, so the handlers are called directly.
    private void Call(string method, params object[] args)
    {
        MethodInfo info = typeof(GameManager).GetMethod(method, BindingFlags.NonPublic | BindingFlags.Instance);
        Assert.IsNotNull(info, $"GameManager.{method} not found");
        info.Invoke(manager, args);
    }
}
