using System;
using UnityEngine;

public class DeploymentBeacon : POI, IAmDisarmable
{
    public DeploymentBeacon Init(Vector3 location, string placedBySoldierId)
    {
        Id = GenerateGuid();
        poiType = "depbeacon";
        X = (int)location.x;
        Y = (int)location.y;
        Z = (int)location.z;
        
        placedById = placedBySoldierId;

        //dynamic loading
        MapPhysicalPosition(x, y, z);
        poiPortrait = LoadPortrait(poiType);
        placedBy = SoldierManager.Instance.FindSoldierById(placedById);

        return this;
    }

    public override void LoadData(GameData data)
    {
        base.LoadData(data);

        if (data.allPOIDetails.TryGetValue(id, out details))
        {
            //dynamic loading
            MapPhysicalPosition(x, y, z);
            poiPortrait = LoadPortrait(poiType);
            placedBy = SoldierManager.Instance.FindSoldierById(placedById);
        }

        isDataLoaded = true;
    }

    public override void SaveData(ref GameData data)
    {
        base.SaveData(ref data);
    }
    public Sprite DisarmImage { get { return poiPortrait; } }

    [SerializeField]
    private bool isDataLoaded;
    public override bool IsDataLoaded { get { return isDataLoaded; } }

    public override Soldier PlacedBy => placedBy;
}

