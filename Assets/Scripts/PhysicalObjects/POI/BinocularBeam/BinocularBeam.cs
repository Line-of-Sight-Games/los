using System;
using System.Collections;
using UnityEngine;

public class BinocularBeam : POI
{
    public int facingX, facingY;
    public float beamHeight, beamWidth;
    public Beam beam;
    public BinocularBeamTriggerCollider linkedCollider;
    public bool flashMode;
    public int turnsActive;

    public BinocularBeam Init(Vector3 location, Tuple<int, int, int, string> otherDetails, string mode)
    {
        id = GenerateGuid();
        poiType = "binocularBeam";
        x = (int)location.x;
        y = (int)location.y;
        z = 0;
        facingX = otherDetails.Item1;
        facingY = otherDetails.Item2;
        turnsActive = otherDetails.Item3;
        placedById = otherDetails.Item4;
        //set flash mode
        if (mode.Equals("Flash"))
            flashMode = true;

        //dynamic loading
        MapPhysicalPosition(x, y, z);
        placedBy = SoldierManager.Instance.FindSoldierById(placedById);
        beamHeight = GameManager.Instance.maxZ;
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
            turnsActive = Convert.ToInt32(details["turnsActive"]);
            beamHeight = Convert.ToInt32(details["beamHeight"]);
            beamWidth = Convert.ToInt32(details["beamWidth"]);

            //dynamic loading
            MapPhysicalPosition(x, y, z);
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
        details.Add("turnsActive", turnsActive);
        details.Add("beamHeight", beamHeight);
        details.Add("beamWidth", beamWidth);

        data.allPOIDetails[id] = details;
    }
    public IEnumerator DestroyBeam()
    {
        //squish beam to zero to trigger collider exits 
        beam.Init(Vector3.zero, Vector3.zero, 0, 0);
        beam.SetBeam(Vector3.zero, Vector3.zero, 0, 0);

        yield return new WaitForSeconds(0.01f);

        POIManager.Instance.DeactivatePOI(this);
    }
    public float GetBeamSize()
    {
        if (placedBy.IsAdept()) //adept ability
            return 8f;

        return 4f;
    }

    [SerializeField]
    private bool isDataLoaded;
    public override bool IsDataLoaded { get { return isDataLoaded; } }
}
