using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System;

public class POI : PhysicalObject, IAmDetectable, IDataPersistence
{
    [NonSerialized] public Dictionary<string, object> details;
    public bool isDestroyed;
    public string poiType;
    public string placedById; 
    public Soldier placedBy;
    public Sprite poiPortrait;
    public int c;
    public bool revealedTeam1;
    public bool revealedTeam2;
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
        details = new()
        {
            { "isDestroyed", isDestroyed },
            { "poiType", poiType },
            { "x", x },
            { "y", y },
            { "z", z },
            { "terrainOn", terrainOn },
            { "c", c },
            { "revealedTeam1", revealedTeam1 },
            { "revealedTeam2", revealedTeam2 },
            { "placedById", placedById },
        };

        Debug.Log($"SAVING POI: {poiType} | ID: {id} | isDestroyed: {isDestroyed}");

        if (data.allPOIDetails.ContainsKey(id))
            data.allPOIDetails.Remove(id);

        data.allPOIDetails.Add(id, details);
    }

    public virtual void LoadData(GameData data)
    {
        if (data.allPOIDetails.TryGetValue(id, out details))
        {
            isDestroyed = (bool)details["isDestroyed"];

            if (isDestroyed)
            {
                Destroy(gameObject);
                return;
            }

            isDestroyed = (bool)details["isDestroyed"];
            poiType = (string)details["poiType"];
            x = Convert.ToInt32(details["x"]);
            y = Convert.ToInt32(details["y"]);
            z = Convert.ToInt32(details["z"]);
            terrainOn = (string)details["terrainOn"];
            c = Convert.ToInt32(details["c"]);
            revealedTeam1 = (bool)details["revealedTeam1"];
            revealedTeam2 = (bool)details["revealedTeam2"];
            placedById = (string)details["placedById"];
        }
    }

    public virtual bool IsDataLoaded { get; }

    public virtual Soldier PlacedBy => null;

    public int ActiveC
    { get { return c; } }
}
