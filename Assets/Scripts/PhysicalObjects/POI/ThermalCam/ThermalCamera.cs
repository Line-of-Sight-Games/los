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
        if (data.allPOIDetails.TryGetValue(id, out details))
        {
            poiType = (string)details["poiType"];
            x = Convert.ToInt32(details["x"]);
            y = Convert.ToInt32(details["y"]);
            z = Convert.ToInt32(details["z"]);
            c = Convert.ToInt32(details["c"]);
            revealed = (bool)details["revealed"];
            facingX = Convert.ToInt32(details["facingX"]);
            facingY = Convert.ToInt32(details["facingY"]);
            placedById = (string)details["placedById"];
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
        details = new()
        {
            { "poiType", poiType },
            { "x", x },
            { "y", y },
            { "z", z },
            { "c", c },
            { "revealed", revealed },
            { "facingX", facingX },
            { "facingY", facingY },
            { "placedById", placedById },
            { "beamHeight", beamHeight },
            { "beamWidth", beamWidth },
        };

        //add the poi in
        if (data.allPOIDetails.ContainsKey(id))
            data.allPOIDetails.Remove(id);

        data.allPOIDetails.Add(id, details);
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
