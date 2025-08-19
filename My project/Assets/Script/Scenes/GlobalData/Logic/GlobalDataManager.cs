using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GlobalDataManager : Singleton<GlobalDataManager>
{
    // 总数据
    [SerializeField] private int round; // 轮次

    // 玩家相关
    [SerializeField] private int coin; // 玩家金币
    [SerializeField] private int currentActionPower; // 当前体力
    [SerializeField] private int maxActionPower; // 体力上限

    /// <summary>
    /// 初始化数据
    /// </summary>
    private void InitGlobalData()
    {
        round = 1;
        coin = Settings.default_coin;
        maxActionPower = Settings.default_max_ActionPower;
        currentActionPower = maxActionPower;
    }

    #region 获取当前类的所有数据

    // 获取轮次数据
    public int GetRoundValue()
    {
        return round;
    }

    // 获取金币数据
    public int GetCoinValue()
    {
        return coin;
    }

    // 获取当前体力
    public int GetCurrentActionPower()
    {
        return currentActionPower;
    }

    // 获取体力上限
    public int GetMaxActionPower()
    {
        return maxActionPower;
    }

    #endregion

    #region 当前体力的增长和减少
    /// <summary>
    /// 增加当前体力
    /// </summary>
    /// <param name="currentActionPower"></param>
    public void AddCurrentActionPower(int currentActionPower)
    {
        if(currentActionPower >= maxActionPower)
        {
            this.currentActionPower = maxActionPower;
        }
        else
        {
            this.currentActionPower = currentActionPower;
        }
    }

    /// <summary>
    /// 减少当前体力
    /// </summary>
    /// <param name="currentActionPower"></param>
    public void SubCurrentActionPower(int currentActionPower)
    {
        if (currentActionPower <= 0)
        {
            this.currentActionPower = 0;
        }
        else
        {
            this.currentActionPower = currentActionPower;
        }
    }

    #endregion

    #region 体力上限的增长和减少
    /// <summary>
    /// 增加体力上限
    /// </summary>
    /// <param name="maxActionPower"></param>
    public void AddMaxActionPower(int maxActionPower)
    {
        if(maxActionPower >= Settings.general_useAcion_limit)
        {
            this.maxActionPower = Settings.general_useAcion_limit;
        }
        else
        {
            this.maxActionPower = maxActionPower;
        }
    }

    /// <summary>
    /// 减少体力上限
    /// </summary>
    /// <param name="maxActionPower"></param>
    public void SubMaxActionPower(int maxActionPower)
    {
        if(maxActionPower <= 1)
        {
            this.maxActionPower = 1;
        }
        else
        {
            this.maxActionPower = maxActionPower;
        }
    }
    #endregion
}
