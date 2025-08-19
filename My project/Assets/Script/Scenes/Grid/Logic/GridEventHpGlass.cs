using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridEventHpGlass : GridEventBase
{

    private int hpGlassValue; // 血瓶回复生命值

    public override void Execute()
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// 获得血瓶品类对应的数值
    /// </summary>
    /// <returns></returns>
    private int GetGridTypeAndGlassValue()
    {
        int value = -1;
        var type = GetComponentInParent<MapGridBase>().GetMapGridType();
        hpGlassValue = type switch
        {
            MapGridType.hpGlass_primary => value = 20,
            _ => value = -1,
        };

        return value;
    } 
}
