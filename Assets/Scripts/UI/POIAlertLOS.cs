using UnityEngine;
using UnityEngine.EventSystems;

public class POIAlertLOS : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Soldier soldier;
    public SoldierPortrait soldierPortrait;

    public POI poi;
    public POIPortrait poiPortrait;
    
    public POIAlertLOS Init(Soldier soldier, POI poi)
    {
        SetSoldierAndPOI(soldier, poi);
        return this;
    }
    public void SetSoldierAndPOI(Soldier soldier, POI poi)
    {
        this.soldier = soldier;
        this.poi = poi;

        soldierPortrait.Init(soldier);
        poiPortrait.Init(poi);
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        MenuManager.Instance.CreateLOSArrowPair(soldier, poi);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        MenuManager.Instance.DestroyLOSArrowPair(soldier, poi);
    }
}
