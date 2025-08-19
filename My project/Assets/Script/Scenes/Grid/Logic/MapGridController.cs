using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapGridController : MonoBehaviour
{
    [SerializeField] private MapGridBase[] mapGridBases;

    private void Start()
    {
        mapGridBases = gameObject.GetComponentsInChildren<MapGridBase>();
    }

    /// <summary>
    /// 检测体力是否足够
    /// </summary>
    /// <returns></returns>
    public bool CheckActionPower()
    {
        if(GlobalDataManager.Instance.GetCurrentActionPower() >= GlobalOperationDataManager.Instance.GetUseActionConsume())
        {
            return true;
        }
        else
        {
            return false;
        }
        
    }

    /// <summary>
    /// 解锁大地图迷雾根据坐标
    /// </summary>
    /// <param name="x">x坐标</param>
    /// <param name="y">y坐标</param>
    public void UnlockOverallMapFogByCoordinate(int x , int y)
    {
        for(int i = x-1; i <= x+1; i++)
        {
            if (i < 0) continue;
            if (i >= Settings.map_width) continue;
            for(int j = y-1; j <= y+1; j++)
            {
                if (j < 0) continue;
                if (j >= Settings.map_height) continue;
                // 视野为1不需要四角
                if (Mathf.Abs(i - x) == 1 && Mathf.Abs(j - y) == 1) continue;

                foreach(MapGridBase m in mapGridBases)
                {
                    if (m.x == i && m.y == j)
                        m.UnlockTheFog();
                }
            }
        }
    }
}
