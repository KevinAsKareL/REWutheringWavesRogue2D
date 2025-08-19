
using System;

/// <summary>
/// 主要地图难度
/// </summary>
public enum MainMapDifficulty
{
    easy, normal, hard
}

/// <summary>
/// 地图图块
/// </summary>
public enum MapGridType
{
    wall,//墙
    hpGlass_primary, // 初级生命血瓶
}

/// <summary>
/// UGUI字体
/// </summary>
public enum UGUINumberPopupType
{
    UGUI_Green,
    UGUI_Red
}

/// <summary>
/// Mesh字体
/// </summary>
public enum MeshNumberPopUpType
{
    MapText_Green, // 绿色字体
    MapText_Red, // 红色字体
}