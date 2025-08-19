using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GlobalOperationDataManager : Singleton<GlobalOperationDataManager>
{
    [SerializeField] private int useActionPowerConsume; // 使用体力消耗

    /// <summary>
    /// 初始化数据
    /// </summary>
    private void InitOperationData()
    {
        useActionPowerConsume = Settings.general_init_useActionPower;
    }

    #region 获取增加减少体力消耗
    /// <summary>
    /// 获得数据
    /// </summary>
    /// <returns></returns>
    public int GetUseActionConsume()
    {
        return useActionPowerConsume;
    }

    /// <summary>
    /// 增加体力消耗
    /// </summary>
    /// <param name="useAction"></param>
    public void AddUseActionPower(int useAction)
    {
        var maxAction = GlobalDataManager.Instance.GetMaxActionPower();
        if(useAction >= maxAction)
        {
            useActionPowerConsume = maxAction;
        }
        else
        {
            useActionPowerConsume = useAction;
        }
    }

    /// <summary>
    /// 减少体力消耗
    /// </summary>
    /// <param name="useAction"></param>
    public void SubUseActionPower(int useAction)
    {
        if(useAction <= 0)
        {
            useActionPowerConsume = 0;
        }
        else
        {
            useActionPowerConsume = useAction;
        }
    }
    #endregion
}
