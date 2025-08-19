using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ExploreController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI actionPowerText; // 体力文本

    private void OnEnable()
    {
        EventHandler.RefreshActionPowerEvent += OnRefreshActionPowerEvent;
        EventHandler.ActionPowerTextRedFlashEvent += OnActionPowerTextRedFlashEvent;
    }

    private void OnDisable()
    {
        EventHandler.RefreshActionPowerEvent -= OnRefreshActionPowerEvent;
        EventHandler.ActionPowerTextRedFlashEvent -= OnActionPowerTextRedFlashEvent;
    }

    private void OnActionPowerTextRedFlashEvent()
    {
        RedLightText();
    }

    /// <summary>
    /// 刷新体力
    /// </summary>
    /// <exception cref="System.NotImplementedException"></exception>
    private void OnRefreshActionPowerEvent()
    {
        actionPowerText.text = "体力：" + GlobalDataManager.Instance.GetCurrentActionPower().ToString() + "/"+
            GlobalDataManager.Instance.GetMaxActionPower().ToString();
    }



    /// <summary>
    /// 闪烁红色灯光
    /// </summary>
    private void RedLightText()
    {
        var sequence = DOTween.Sequence();
        sequence.Append(actionPowerText.DOColor(Color.red, 0.2f));
        sequence.Append(actionPowerText.DOColor(Color.white, 0.2f));
        sequence.Append(actionPowerText.DOColor(Color.red, 0.2f));
        sequence.Append(actionPowerText.DOColor(Color.white, 0.2f));
    }
}
