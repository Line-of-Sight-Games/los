using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TabunCloud : POI
{
    public int turnsUntilDissipation;
    public List<string> alliesAffected, enemiesAffected;
    public SphereCollider innerCloud;
    public SphereCollider outerCloud;

    public TabunCloud Init(Tuple<Vector3, string> location, string thrownBy)
    {
        Id = GenerateGuid();
        poiType = "tabun";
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
        base.LoadData(data);

        if (data.allPOIDetails.TryGetValue(id, out details))
        {
            turnsUntilDissipation = Convert.ToInt32(details["turnsUntilDissipation"]);
            alliesAffected = (details["alliesAffected"] as JArray).Select(token => token.ToString()).ToList();
            enemiesAffected = (details["enemiesAffected"] as JArray).Select(token => token.ToString()).ToList();

            //dynamic loading
            MapPhysicalPosition(x, y, z);
            transform.position = new Vector3(x - 0.5f, z + 0.2f, y - 0.5f);
            placedBy = SoldierManager.Instance.FindSoldierById(placedById);
        }

        isDataLoaded = true;
    }
    public override void SaveData(ref GameData data)
    {
        base.SaveData(ref data);

        details.Add("turnsUntilDissipation", turnsUntilDissipation);
        details.Add("alliesAffected", alliesAffected);
        details.Add("enemiesAffected", enemiesAffected);

        data.allPOIDetails[id] = details;
    }
    public void SpawnCloud()
    {
        GameManager.Instance.CheckAllTabunClouds();
    }
    public void DissipateCloud()
    {
        //pay xp
        int xp = enemiesAffected.Count - alliesAffected.Count;
        if (xp > 0)
            MenuManager.Instance.AddXpAlert(placedBy, xp, $"Tabun grenade affected {enemiesAffected.Count} enemies and {alliesAffected.Count} allies.", false);

        //show dissipation alert
        MenuManager.Instance.CreateCloudDissipationAlert(this);

        //dissipate and recheck
        GameManager.Instance.CheckAllTabunClouds();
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
