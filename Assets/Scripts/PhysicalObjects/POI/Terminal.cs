using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using UnityEngine;

public class Terminal : POI
{
    public string terminalType;
    public bool terminalEnabled;
    public List<string> soldiersAlreadyNegotiated;
    public JArray soldiersAlreadyNegotiatedJArray;
    public List<string> soldiersAlreadyHacked;
    public JArray soldiersAlreadyHackedJArray;

    private void Start()
    {
        terminalEnabled = true;
    }

    public Terminal Init(Tuple<Vector3, string> location, string type)
    {
        id = GenerateGuid();
        poiType = "terminal";
        x = (int)location.Item1.x;
        y = (int)location.Item1.y;
        z = (int)location.Item1.z;
        terrainOn = location.Item2;
        terminalType = type;

        //dynamic loading
        MapPhysicalPosition(x, y, z);
        poiPortrait = LoadPortrait(poiType);
        placedBy = SoldierManager.Instance.FindSoldierById(placedById);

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
            terrainOn = (string)details["terrainOn"];
            terminalType = (string)details["terminalType"];
            terminalEnabled = (bool)details["terminalEnabled"];
            soldiersAlreadyNegotiatedJArray = (JArray)details["soldiersAlreadyNegotiated"];
            soldiersAlreadyHackedJArray = (JArray)details["soldiersAlreadyHacked"];

            //dynamic loading
            MapPhysicalPosition(x, y, z);
            poiPortrait = LoadPortrait(poiType);
            placedBy = SoldierManager.Instance.FindSoldierById(placedById);
            soldiersAlreadyNegotiated = new();
            foreach (string soldierId in soldiersAlreadyNegotiatedJArray)
                soldiersAlreadyNegotiated.Add(soldierId);
            soldiersAlreadyHacked = new();
            foreach (string soldierId in soldiersAlreadyHackedJArray)
                soldiersAlreadyHacked.Add(soldierId);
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
            { "terminalType", terminalType },
            { "terminalEnabled", terminalEnabled },

            //save list of soldiers already interacted
            { "soldiersAlreadyNegotiated", soldiersAlreadyNegotiated },
            { "soldiersAlreadyHacked", soldiersAlreadyHacked }
        };

        //add the item in
        if (data.allPOIDetails.ContainsKey(id))
            data.allPOIDetails.Remove(id);

        data.allPOIDetails.Add(id, details);
    }

    public List<string> SoldiersAlreadyNegotiated
    {
        get { return soldiersAlreadyNegotiated; }
        set { soldiersAlreadyNegotiated = value; }
    }
    public List<string> SoldiersAlreadyHacked
    {
        get { return soldiersAlreadyHacked; }
        set { soldiersAlreadyHacked = value; }
    }

    [SerializeField]
    private bool isDataLoaded;
    public override bool IsDataLoaded { get { return isDataLoaded; } }

    public override Soldier PlacedBy => placedBy;
}

