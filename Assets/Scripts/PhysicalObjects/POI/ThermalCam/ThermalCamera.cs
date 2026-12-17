using System;
using UnityEngine;

public class ThermalCamera : POI, IAmDetectable, IAmDisarmable
{
    public string placedById;
    public Soldier placedBy;
    public int c, facingX, facingY;
    public float beamHeight, beamWidth;
    public Beam beam;

    private void Update()
    {
        placedBy = SoldierManager.Instance.FindSoldierById(placedById);
    }

    public ThermalCamera Init(Vector3 location, Tuple<int, int, int, string> otherDetails)
    {
        id = GenerateGuid();
        poiType = "thermalcam";
        x = (int)location.x;
        y = (int)location.y;
        z = (int)location.z;
        MapPhysicalPosition(x, y, z);

        c = otherDetails.Item1;
        facingX = otherDetails.Item2;
        facingY = otherDetails.Item3;
        placedById = otherDetails.Item4;
        placedBy = SoldierManager.Instance.FindSoldierById(placedById);
        
        beamHeight = GetBeamSize();
        beamWidth = GetBeamSize();
        beam.Init(transform.position, HelperFunctions.ConvertMathPosToPhysicalPos(new(facingX, facingY, Z)), beamHeight, beamWidth);

        poiPortrait = LoadPortrait(poiType);

        return this;
    }

    public override void LoadData(GameData data)
    {
        if (data.allPOIDetails.TryGetValue(id, out details))
        {
            poiType = (string)details["poiType"];
            poiPortrait = LoadPortrait(poiType);
            x = Convert.ToInt32(details["x"]);
            y = Convert.ToInt32(details["y"]);
            z = Convert.ToInt32(details["z"]);
            MapPhysicalPosition(x, y, z);

            c = Convert.ToInt32(details["c"]);
            facingX = Convert.ToInt32(details["facingX"]);
            facingY = Convert.ToInt32(details["facingY"]);
            placedById = (string)details["placedById"];
            beamHeight = Convert.ToInt32(details["beamHeight"]);
            beamWidth = Convert.ToInt32(details["beamWidth"]);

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
    public int ActiveC
    { get { return c; } }
    public Sprite DisarmImage { get { return poiPortrait; } }

    [SerializeField]
    private bool isDataLoaded;
    public override bool IsDataLoaded { get { return isDataLoaded; } }
}
