using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerOutSideDataManager : Singleton<PlayerOutSideDataManager>
{
    [SerializeField] private int maxHp; // 生命最大值
    [SerializeField] private int defaultAtk; // 基础攻击力
    [SerializeField] private int criticalStrike; // 暴击上限
    [SerializeField] private float criticalDamage; // 暴击伤害

    private void OnEnable()
    {

    }

    private void OnDisable()
    {

    }

    #region 获得数值
    /// <summary>
    /// 获得最大生命值
    /// </summary>
    /// <returns></returns>
    public int GetMaxHpValue()
    {
        return maxHp;
    }

    /// <summary>
    /// 获得基础攻击力
    /// </summary>
    /// <returns></returns>
    public int GetDefaultAtkValue()
    {
        return defaultAtk;
    }

    /// <summary>
    /// 获得暴击上限
    /// </summary>
    /// <returns></returns>
    public int GetCriticalStrikeValue()
    {
        return criticalStrike;
    }

    /// <summary>
    /// 获得暴击伤害
    /// </summary>
    /// <returns></returns>
    public float GetCriticalDamageValue()
    {
        return criticalDamage;
    }
    #endregion

    /// <summary>
    /// 修改最大生命值
    /// </summary>
    /// <param name="maxHp"></param>
    public void ChangeMaxHp(int maxHp)
    {
        // 检测是否溢出最大值
        if (maxHp > Settings.general_maxHp_upper_limit)
        {
            this.maxHp = Settings.general_maxHp_upper_limit;
        }
        else
        {
            this.maxHp = maxHp;
        }

        // 呼叫UI改变
        EventHandler.CallChangeMaxHpEvent(this.maxHp);
    }

    /// <summary>
    /// 修改基础攻击力
    /// </summary>
    /// <param name="defaultAtk"></param>
    public void ChangeDefaultAtk(int defaultAtk)
    {
        if(defaultAtk > Settings.general_default_atk_upper_limit)
        {
            this.defaultAtk = Settings.general_default_atk_upper_limit;
        }
        else
        {
            this.defaultAtk = defaultAtk;
        }  
    }

    [ContextMenu("攻击力+5")]
    public void Test()
    {
        ChangeMaxHp(100);
        EventHandler.CallRefreshAllOutsideDataUIEvent();
    }
}
