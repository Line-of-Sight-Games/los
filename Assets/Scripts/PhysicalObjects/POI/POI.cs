using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System;

public class POI : PhysicalObject, IAmDetectable, IDataPersistence
{
    [NonSerialized] public Dictionary<string, object> details;
    public string poiType;
    public string placedById; 
    public Soldier placedBy;
    public Sprite poiPortrait;
    public int c;
    public bool revealed;
    public Renderer renderer;

    public Sprite LoadPortrait(string portraitType)
    {
        TMP_Dropdown allPortraits = FindAnyObjectByType<AllPortraits>().allPortraitsPOIDropdown;
        return portraitType switch
        {
            "barrel" => allPortraits.options[0].image,
            "gb" => allPortraits.options[1].image,
            "terminal" => allPortraits.options[2].image,
            "claymore" => allPortraits.options[3].image,
            "depbeacon" => allPortraits.options[4].image,
            "thermalcam" => allPortraits.options[5].image,
            "drugcab" => allPortraits.options[6].image,
            _ => allPortraits.options[0].image,
        };
    }

    public virtual void SetVisibility(bool visible)
    {
        if (renderer != null)
            renderer.enabled = visible;
    }

    public virtual void SaveData(ref GameData data)
    {
    }

    public virtual void LoadData(GameData data)
    {
    }

    public virtual bool IsDataLoaded { get; }

    public virtual Soldier PlacedBy => null;

    public int ActiveC
    { get { return c; } }
}
