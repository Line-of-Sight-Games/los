using System;
using UnityEngine;

public class ThermalCamera : POI, IAmDisarmable
{
    public int facingX, facingY;
    public float beamHeight, beamWidth;
    public Beam beam;

    public ThermalCamera Init(Vector3 location, Tuple<int, int, int, string> otherDetails)
    {
        id = GenerateGuid();
        poiType = "thermalcam";
        x = (int)location.x;
        y = (int)location.y;
        z = (int)location.z;
        c = otherDetails.Item1;
        facingX = otherDetails.Item2;
        facingY = otherDetails.Item3;
        placedById = otherDetails.Item4;

        //dynamic loading
        MapPhysicalPosition(x, y, z);
        poiPortrait = LoadPortrait(poiType);
        placedBy = SoldierManager.Instance.FindSoldierById(placedById);
        beamHeight = GetBeamSize();
        beamWidth = GetBeamSize();
        beam.Init(transform.position, HelperFunctions.ConvertMathPosToPhysicalPos(new(facingX, facingY, Z)), beamHeight, beamWidth);

        return this;
    }

    public override void LoadData(GameData data)
    {
        base.LoadData(data);

        if (data.allPOIDetails.TryGetValue(id, out details))
        {
            facingX = Convert.ToInt32(details["facingX"]);
            facingY = Convert.ToInt32(details["facingY"]);
            beamHeight = Convert.ToInt32(details["beamHeight"]);
            beamWidth = Convert.ToInt32(details["beamWidth"]);

            //dynamic loading
            MapPhysicalPosition(x, y, z);
            poiPortrait = LoadPortrait(poiType);
            placedBy = SoldierManager.Instance.FindSoldierById(placedById);
            beam.Init(transform.position, HelperFunctions.ConvertMathPosToPhysicalPos(new(facingX, facingY, Z)), beamHeight, beamWidth);
        }

        isDataLoaded = true;
    }

    public override void SaveData(ref GameData data)
    {
        base.SaveData(ref data);

        details.Add("facingX", facingX);
        details.Add("facingY", facingY);
        details.Add("beamHeight", beamHeight);
        details.Add("beamWidth", beamWidth);

        data.allPOIDetails[id] = details;
    }
    public float GetBeamSize()
    {
        if (placedBy.IsAdept()) //adept ability
            return 8f;

        return 1.5f;
    }
    public override void SetVisibility(bool visible)
    {
        base.SetVisibility(visible);

        if (beam != null && beam.renderer != null)
            beam.renderer.enabled = visible;
    }
    public Sprite DisarmImage { get { return poiPortrait; } }

    [SerializeField]
    private bool isDataLoaded;
    public override bool IsDataLoaded { get { return isDataLoaded; } }

    public override Soldier PlacedBy => placedBy;
}
