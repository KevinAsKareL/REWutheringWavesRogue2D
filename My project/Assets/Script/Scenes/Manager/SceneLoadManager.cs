using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;
using UnityEngine.ResourceManagement.AsyncOperations;

public class SceneLoadManager : Singleton<SceneLoadManager>
{
    private AssetReference currentScene;

    public AssetReference map;

    private void OnEnable()
    {
        EventHandler.LoadSceneEvent += OnLoadSceneEvent;
    }

    private void OnDisable()
    {
        EventHandler.LoadSceneEvent -= OnLoadSceneEvent;
    }

    private async void OnLoadSceneEvent(object data)
    {
        if (data is RoomDataSO)
        {
            var currentData = (RoomDataSO)data;

            currentScene = currentData.sceneToLoad;
        }
        await UnLoadSceneTask();
        // 加载房间
        await LoadSceneTask();
    }

    /// <summary>
    /// 异步操作加载场景
    /// </summary>
    /// <returns></returns>
    private async Awaitable LoadSceneTask()
    {
        var s = currentScene.LoadSceneAsync(LoadSceneMode.Additive);
        await s.Task;
        if(s.Status == AsyncOperationStatus.Succeeded)
        {
            SceneManager.SetActiveScene(s.Result.Scene);
        }
    }

    /// <summary>
    /// 卸载场景
    /// </summary>
    /// <returns></returns>
    private async Awaitable UnLoadSceneTask()
    {
        await SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene());
    }
}
