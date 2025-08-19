using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

[CreateAssetMenu(fileName = "MainMapSO", menuName = "Map/MainMapSO")]
public class MainMapSO : ScriptableObject
{
    public string mainMapName; // 主线地图名称
    public MainMapDifficulty mainMapDifficulty; // 主线地图难度

    public AssetReference mainMapLoad; // 场景对象
}