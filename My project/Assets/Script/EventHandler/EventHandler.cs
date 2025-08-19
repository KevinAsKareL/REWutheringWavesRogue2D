using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventHandler
{
    #region 场景切换

    /// <summary>
    /// 切换场景
    /// </summary>
    public static event Action<object> LoadSceneEvent;
    public static void CallLoadSceneEvent(object obj)
    {
        LoadSceneEvent?.Invoke(obj);
    }
    #endregion

    #region 局内数据处理
    /// <summary>
    /// 初始化局内数据
    /// </summary>
    public static event Action InitInsideDataEvent;
    public static void CallInitInsideDataEvent()
    {
        InitInsideDataEvent?.Invoke();
    }

    
    #endregion

    #region 局外数据处理
    /// <summary>
    /// 初始化局外数据
    /// </summary>
    public static event Action InitOutsideDataEvent;
    public static void CallInitOutsideDataEvent()
    {
        InitOutsideDataEvent?.Invoke();
    }

    /// <summary>
    /// 刷新局外UI所有数值
    /// </summary>
    public static event Action RefreshAllOutsideDataUIEvent;
    public static void CallRefreshAllOutsideDataUIEvent()
    {
        RefreshAllOutsideDataUIEvent?.Invoke();
    }

    /// <summary>
    /// 刷新基础数值
    /// </summary>
    public static event Action RefreshDetailAttributeDataEvent;
    public static void CallRefreshDetailAttributeDataEvent()
    {
        RefreshDetailAttributeDataEvent?.Invoke();
    }

    /// <summary>
    /// 刷新体力UI数据
    /// </summary>
    public static event Action RefreshActionPowerEvent;
    public static void CallRefreshActionPowerEvent()
    {
        RefreshActionPowerEvent?.Invoke();
    }

    /// <summary>
    /// 体力文本红色闪烁
    /// </summary>
    public static event Action ActionPowerTextRedFlashEvent;
    public static void CallActionPowerTextRedFlashEvent()
    {
        ActionPowerTextRedFlashEvent?.Invoke();
    }

    /// <summary>
    /// 改变最大生命值后的事件
    /// </summary>
    public static event Action<int> ChangeMaxHpEvent;
    public static void CallChangeMaxHpEvent(int maxHp)
    {
        ChangeMaxHpEvent?.Invoke(maxHp);
    }

    /// <summary>
    /// 改变基础攻击力后的事件
    /// </summary>
    public static event Action<int> ChangeDefaultAtkEvent;
    public static void CallChangeDefaultAtkEvent(int defaultAtk)
    {
        ChangeDefaultAtkEvent?.Invoke(defaultAtk);
    }

    #endregion


    #region 字体弹出

    /// <summary>
    /// 呼叫UGUI字体弹出
    /// </summary>
    public static event Action<RectTransform, Vector2, string, UGUINumberPopupType> WakeUpUGUINumberPopupEvent;
    public static void CallWakeUpUGUINumberPopupEvent(RectTransform rectTransform, Vector2 pos, string text, UGUINumberPopupType type)
    {
        WakeUpUGUINumberPopupEvent?.Invoke(rectTransform, pos, text, type);
    }

    /// <summary>
    /// 呼叫Mesh字体弹出
    /// </summary>
    public static event Action<Vector3, string, MeshNumberPopUpType> WakeUpMeshNumberPopupEvent;
    public static void CallWakeUpMeshNumberPopupEvent(Vector3 targetPos, string wakeUpText, MeshNumberPopUpType type)
    {
        WakeUpMeshNumberPopupEvent?.Invoke(targetPos, wakeUpText, type);
    }
    #endregion
}
