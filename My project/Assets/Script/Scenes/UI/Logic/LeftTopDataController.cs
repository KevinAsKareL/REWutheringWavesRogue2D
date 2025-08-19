using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LeftTopDataController : Singleton<LeftTopDataController>
{
    [SerializeField] private TextMeshProUGUI currentHpTMP; // 当前生命值文本
    [SerializeField] private TextMeshProUGUI maxHpTMP; //  最大生命值文本
    [SerializeField] private TextMeshProUGUI defaultAtkTMP; // 基础攻击力文本
    [SerializeField] private TextMeshProUGUI addAtkTMP; // 附加攻击力文本
    [SerializeField] private TextMeshProUGUI coinTMP; // 金钱文本
    [SerializeField] private TextMeshProUGUI roundTMP; // 轮次文本

    private void OnEnable()
    {
        EventHandler.RefreshAllOutsideDataUIEvent += OnRefreshAllOutsideDataUIEvent;
    }

    private void OnDisable()
    {
        EventHandler.RefreshAllOutsideDataUIEvent -= OnRefreshAllOutsideDataUIEvent;
    }

    /// <summary>
    /// 刷新顶端的所有数据
    /// </summary>
    private void OnRefreshAllOutsideDataUIEvent()
    {
        currentHpTMP.text = PlayerInSideDataManager.Instance.GetCurrentHpValue().ToString();
        maxHpTMP.text = PlayerOutSideDataManager.Instance.GetMaxHpValue().ToString();
        defaultAtkTMP.text = PlayerOutSideDataManager.Instance.GetDefaultAtkValue().ToString();
        addAtkTMP.text = "+" + PlayerInSideDataManager.Instance.GetAddAtkValue().ToString();
        coinTMP.text = GlobalDataManager.Instance.GetCoinValue().ToString();
        roundTMP.text = "第" + GlobalDataManager.Instance.GetRoundValue().ToString() + "轮次";
    }
}
