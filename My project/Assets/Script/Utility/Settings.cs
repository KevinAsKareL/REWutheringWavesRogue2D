using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Settings
{
    #region 角色通用全局初始数据上限
    public const int general_maxHp_upper_limit = 99999; // 最大生命值上限
    public const int general_default_atk_upper_limit = 99999; // 最大基础攻击力上限
    public const int general_extra_atk_upper_limit = 99999; // 最大额外攻击力上限
    public const int general_coin_upper_limit = 999999; // 最大金币上限
    public const int general_useAcion_limit = 999; // 最大体力上限
    #endregion

    #region 通用全局运营数据
    public const int general_init_useActionPower = 6; // 角色初始消耗体力
    #endregion

    #region 角色不同卡组不同初始数值
    public const int default_maxhp = 80; // 初始最大生命值
    public const int default_atk = 10; // 初始攻击力
    public const int default_coin = 99; // 初始金币
    public const int default_max_ActionPower = 100; // 初始体力
    public const int default_critical_strike = 20; // 初始暴击
    public const float default_critical_damage = 1.5f; // 初始暴击伤害
    public const float default_increased_damage = 1.0f; // 初始增伤
    #endregion


    #region 地图设置
    public const int map_width = 17; // 地图宽度坐标
    public const int map_height = 10; // 地图高度坐标
    #endregion
}
