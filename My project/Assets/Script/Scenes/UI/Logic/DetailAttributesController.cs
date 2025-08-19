using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DetailAttributesController : Singleton<DetailAttributesController>, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private GameObject detailedAttributesUI; // 详细属性UI

    [SerializeField] private DetailAttributesDataController details;


    private void Start()
    {
        details = detailedAttributesUI.GetComponent<DetailAttributesDataController>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        
        detailedAttributesUI.SetActive(true);
        // 同步刷新信息
        details.RefreshDetails();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        detailedAttributesUI.SetActive(false);
    }
}
