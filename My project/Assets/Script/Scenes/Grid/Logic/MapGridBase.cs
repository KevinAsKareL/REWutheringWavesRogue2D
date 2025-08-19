using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MapGridBase : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public int x;
    public int y;
    [Header("图块信息")]
    [SerializeField] private MapGridType gridType; // 图块类别
    [Header("背景")]
    [SerializeField] private GameObject backGroundObj; // 背景
    [Header("选中边框")]
    [SerializeField] private GameObject selectedObj; // 选中边框
    [Header("物件图标")]
    [SerializeField] private GameObject eventObj; // 事件图标
    [Header("是否解锁迷雾")]
    [SerializeField] private bool isLockFog;// 是否解锁迷雾
    //[SerializeField] private bool isFirstFog; // 是否为已经解锁
    [Header("事件是否触发")]
    //[SerializeField] private bool isEventCanTrigger; // 事件是否可以触发
    [SerializeField] private GridEventBase childEvent; // 子类事件
    [SerializeField] private bool isEventTrigger; // 事件是否触发

    private void Start()
    {
        // 初始化一些设置
        isLockFog = false;
        isEventTrigger = false;
        //childEvent = GetComponentInChildren<GridEventBase>();
        //isEventCanTrigger = false;
        // selectedObj.SetActive(false);
        // 获取角标
        var rect = GetComponent<RectTransform>();
        x = Mathf.Abs((int)rect.anchoredPosition.x) / 100;
        y = Mathf.Abs((int)rect.anchoredPosition.y) / 100;
    }


    #region 获得数据
    public MapGridType GetMapGridType()
    {
        return gridType;
    }
    #endregion

    public void OnPointerClick(PointerEventData eventData)
    {
        // 鼠标左键职能 触发事件
        if(Input.GetMouseButtonUp(0))
        {
            if (!isEventTrigger)
            {
                // 墙则不执行
                if (gridType == MapGridType.wall)
                {
                    Debug.Log("是墙，没有事件");
                    return;
                }

                eventObj.SetActive(false);
                // 执行事件效果
                childEvent.Execute();
            }
        }

        // 鼠标右键开地图
        if(Input.GetMouseButtonUp(1))
        {
            // 检测体力是否足够
            if(gameObject.GetComponentInParent<MapGridController>().CheckActionPower())
            {
                // 检测如果迷雾已经开启则直接跳出
                if (isLockFog)
                {
                    // 输出已经解锁迷雾
                    Debug.Log("已经解锁迷雾！");
                    return;
                }

                // 体力足够则消耗体力
                var actionPower = GlobalDataManager.Instance.GetCurrentActionPower() - GlobalOperationDataManager.Instance.GetUseActionConsume();
                GlobalDataManager.Instance.SubCurrentActionPower(actionPower);
                // 刷新UI
                EventHandler.CallRefreshActionPowerEvent();
            }
            else
            {
                var pos = new Vector2(gameObject.GetComponent<RectTransform>().position.x - Screen.width / 2 + 100,
                    gameObject.GetComponent<RectTransform>().position.y - Screen.height / 2 - 50);
                //Debug.Log(gameObject.GetComponent<RectTransform>().position);
                // 地图弹出提示
                EventHandler.CallWakeUpUGUINumberPopupEvent(gameObject.transform.parent.GetComponent<RectTransform>(), pos, "体力不够啦！", UGUINumberPopupType.UGUI_Red);
                Debug.Log("体力不够啦！");
                // 字体闪烁红色
                EventHandler.CallActionPowerTextRedFlashEvent();
                return;
            }
            

            if (!isLockFog)
            {
                UnlockTheFog();
            }
            else if (isLockFog)
            {
                if(gridType == MapGridType.wall)
                {
                    // 地图弹出提示
                    Debug.Log("是墙无法扩散;");
                    return;
                }
                gameObject.GetComponentInParent<MapGridController>().UnlockOverallMapFogByCoordinate(x, y);
            }
        }
        

        
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        selectedObj.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        selectedObj.SetActive(false);
    }

    /// <summary>
    /// 解锁迷雾
    /// </summary>
    public void UnlockTheFog()
    {
        backGroundObj.GetComponent<Image>().color = Color.black;
        eventObj.SetActive(true);
        isLockFog = true;
        // 获取子类的事件
        childEvent = GetComponentInChildren<GridEventBase>();
    }


}
