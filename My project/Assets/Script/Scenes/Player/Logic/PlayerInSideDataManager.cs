using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInSideDataManager : Singleton<PlayerInSideDataManager>
{
    [SerializeField] private int currentHp; // 当前生命值
    [SerializeField] private int armor; // 护甲
    [SerializeField] private int currentCriticalStrikeCount; // 当然暴击次数积累
    [SerializeField] private int addAtk; // 额外攻击力
    [SerializeField] private float increasedDamage; // 增伤

    #region 获得数据
    /// <summary>
    /// 获得当前生命值
    /// </summary>
    /// <returns></returns>
    public int GetCurrentHpValue()
    {
        return currentHp;
    }

    /// <summary>
    /// 获得当前护甲
    /// </summary>
    /// <returns></returns>
    public int GetArmorValue()
    {
        return armor;
    }

    /// <summary>
    /// 获得当前暴击积累
    /// </summary>
    /// <returns></returns>
    public int GetCriticalStrikeCountValue()
    {
        return currentCriticalStrikeCount;
    }

    /// <summary>
    /// 获得附加攻击力
    /// </summary>
    /// <returns></returns>
    public int GetAddAtkValue()
    {
        return addAtk;
    }

    /// <summary>
    /// 获得增伤
    /// </summary>
    /// <returns></returns>
    public float GetIncreasedDamageValue()
    {
        return increasedDamage;
    }
    #endregion
}
