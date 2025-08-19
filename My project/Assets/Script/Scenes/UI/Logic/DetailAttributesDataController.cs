using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DetailAttributesDataController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI hpText; // 生命值文本
    [SerializeField] private TextMeshProUGUI atkText; // 攻击力文本
    [SerializeField] private TextMeshProUGUI criticalStrikeText; // 暴击率文本
    [SerializeField] private TextMeshProUGUI criticalDamageText; // 暴击伤害文本
    [SerializeField] private TextMeshProUGUI increasedDamageText; // 增伤文本

    /// <summary>
    /// 刷新详细数值
    /// </summary>
    public void RefreshDetails()
    {
        // 整合血量
        hpText.text = PlayerInSideDataManager.Instance.GetCurrentHpValue().ToString() + " / " +
            PlayerOutSideDataManager.Instance.GetMaxHpValue().ToString();
        // 整合攻击力
        atkText.text = PlayerOutSideDataManager.Instance.GetDefaultAtkValue().ToString() + "<color=\"red\">+" +
            PlayerInSideDataManager.Instance.GetAddAtkValue().ToString();
        // 整合暴击率
        criticalStrikeText.text = PlayerOutSideDataManager.Instance.GetCriticalStrikeValue().ToString() + "<color=\"red\">(" + 
            PlayerInSideDataManager.Instance.GetCriticalStrikeCountValue().ToString() + ")";
        // 整合暴击伤害
        var criticalDamage = PlayerOutSideDataManager.Instance.GetCriticalDamageValue();
        criticalDamage = (float)Math.Round(criticalDamage,2); // 两位数四舍五入
        criticalDamageText.text = (criticalDamage * 100).ToString() + "%";

        // 整合增伤
        var increasedDamage = PlayerInSideDataManager.Instance.GetIncreasedDamageValue();
        increasedDamage = (float) Math.Round(increasedDamage,2);
        increasedDamageText.text = (increasedDamage * 100).ToString() + "%";
    }
}
