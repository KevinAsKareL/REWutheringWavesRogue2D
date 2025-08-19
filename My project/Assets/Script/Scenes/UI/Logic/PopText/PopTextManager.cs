using DamageNumbersPro;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.PlayerSettings;

public class PopTextManager : Singleton<PopTextManager>
{
    [Header("Mesh")]
    [SerializeField] private DamageNumberMesh meshMapText_Green; // 绿色字体
    [SerializeField] private DamageNumberMesh meshMapText_Red; // 红色字体
    [Header("UGUI")]
    [SerializeField] private DamageNumberGUI ugui_Red; // 红色字体
    [SerializeField] private DamageNumberGUI ugui_Green; // 绿色字体

    private void OnEnable()
    {
        EventHandler.WakeUpUGUINumberPopupEvent += OnWakeUpUGUINumberPopupEvent;
        EventHandler.WakeUpMeshNumberPopupEvent += OnWakeUpMeshNumberPopupEvent;
    }

    private void OnDisable()
    {
        EventHandler.WakeUpUGUINumberPopupEvent -= OnWakeUpUGUINumberPopupEvent;
        EventHandler.WakeUpMeshNumberPopupEvent -= OnWakeUpMeshNumberPopupEvent;
    }

    /// <summary>
    /// Mesh地图字体跳出
    /// </summary>
    /// <param name="vector"></param>
    /// <param name="text"></param>
    /// <param name="type"></param>
    private void OnWakeUpMeshNumberPopupEvent(Vector3 targetPos, string text, MeshNumberPopUpType type)
    {
        var currentNumber = type switch
        {
            MeshNumberPopUpType.MapText_Green => meshMapText_Green,
            MeshNumberPopUpType.MapText_Red => meshMapText_Red,
            _ => throw new System.NotImplementedException(),
        };
        currentNumber.Spawn(targetPos, text); // 发出字体
    }

    /// <summary>
    /// UI字体跳出
    /// </summary>
    /// <param name="transform"></param>
    /// <param name="vector"></param>
    /// <param name="text"></param>
    /// <param name="type"></param>
    private void OnWakeUpUGUINumberPopupEvent(RectTransform transform, Vector2 pos, string text, UGUINumberPopupType type)
    {
        var currentNumber = type switch
        {
            UGUINumberPopupType.UGUI_Red => ugui_Red,
            UGUINumberPopupType.UGUI_Green => ugui_Green,
            _ => throw new System.NotImplementedException(),
        };
        currentNumber.SpawnGUI(transform, pos, text);
    }
}
