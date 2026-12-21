using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SmokeCloud : POI
{
    public int turnsUntilDissipation;
    public List<string> alliesAffected, enemiesAffected;
    public SphereCollider innerCloud;
    public SphereCollider outerCloud;

    public SmokeCloud Init(Tuple<Vector3, string> location, string thrownBy)
    {
        Id = GenerateGuid();
        poiType = "smoke";
        X = (int)location.Item1.x;
        Y = (int)location.Item1.y;
        Z = (int)location.Item1.z;
        TerrainOn = location.Item2;
        turnsUntilDissipation = 3;
        placedById = thrownBy;

        //dynamic loading
        MapPhysicalPosition(X, Y, Z);
        placedBy = SoldierManager.Instance.FindSoldierById(placedById);
        SpawnCloud();

        return this;
    }

    public override void LoadData(GameData data)
    {
        if (data.allPOIDetails.TryGetValue(id, out details))
        {
            //load position
            poiType = (string)details["poiType"];
            x = Convert.ToInt32(details["x"]);
            y = Convert.ToInt32(details["y"]);
            z = Convert.ToInt32(details["z"]);
            terrainOn = (string)details["terrainOn"];
            transform.position = new Vector3(x - 0.5f, z + 0.2f, y - 0.5f);
            turnsUntilDissipation = Convert.ToInt32(details["turnsUntilDissipation"]);
            alliesAffected = (details["alliesAffected"] as JArray).Select(token => token.ToString()).ToList();
            enemiesAffected = (details["enemiesAffected"] as JArray).Select(token => token.ToString()).ToList();
            placedById = (string)details["placedById"];

            //dynamic loading
            MapPhysicalPosition(x, y, z);
            poiPortrait = LoadPortrait(poiType);
            placedBy = SoldierManager.Instance.FindSoldierById(placedById);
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
            { "terrainOn", terrainOn },
            { "turnsUntilDissipation", turnsUntilDissipation },
            { "alliesAffected", alliesAffected },
            { "enemiesAffected", enemiesAffected },
            { "placedById", placedById }
        };

        //add the item in
        if (data.allPOIDetails.ContainsKey(id))
            data.allPOIDetails.Remove(id);

        data.allPOIDetails.Add(id, details);
    }
    public void SpawnCloud()
    {
        GameManager.Instance.CheckAllSmokeClouds();
    }
    public void DissipateCloud()
    {
        //pay xp
        int xp = alliesAffected.Count - enemiesAffected.Count;
        if (xp > 0)
            MenuManager.Instance.AddXpAlert(placedBy, xp, $"Smoke grenade covered {alliesAffected.Count} allies and {enemiesAffected.Count} enemies.", true);

        //show dissipation alert
        MenuManager.Instance.CreateCloudDissipationAlert(this);

        //dissipate and recheck
        GameManager.Instance.CheckAllSmokeClouds();
    }
    public int TurnsUntilDissipation
    {
        get { return turnsUntilDissipation; }
        set
        {
            turnsUntilDissipation = value;
            if (turnsUntilDissipation == 0)
                DissipateCloud();
        }
    }

    [SerializeField]
    private bool isDataLoaded;
    public override bool IsDataLoaded { get { return isDataLoaded; } }

    public override Soldier PlacedBy => placedBy;
}
