using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using UnityEngine;

public class DrugCabinet : POI, IHaveInventory
{
    public Inventory inventory;
    [NonSerialized] public JArray itemsJArray;
    public List<string> inventoryList;

    public DrugCabinet Init(Tuple<Vector3, string> location)
    {
        Id = GenerateGuid();
        poiType = "drugcab";
        X = (int)location.Item1.x;
        Y = (int)location.Item1.y;
        Z = (int)location.Item1.z;
        TerrainOn = location.Item2;

        //dynamic loading
        MapPhysicalPosition(x, y, z);
        poiPortrait = LoadPortrait(poiType);
        placedBy = SoldierManager.Instance.FindSoldierById(placedById);
        inventory = new Inventory(this);

        return this;
    }

    public override void LoadData(GameData data)
    {
        base.LoadData(data);

        if (data.allPOIDetails.TryGetValue(id, out details))
        {
            itemsJArray = (JArray)details["inventory"];

            //dynamic loading
            MapPhysicalPosition(x, y, z);
            poiPortrait = LoadPortrait(poiType);
            placedBy = SoldierManager.Instance.FindSoldierById(placedById);
            inventory = new Inventory(this);
            foreach (string itemId in itemsJArray)
                inventoryList.Add(itemId);
        }

        isDataLoaded = true;
    }

    public override void SaveData(ref GameData data)
    {
        base.SaveData(ref data);

        details.Add("inventory", Inventory.AllItemIds);

        data.allPOIDetails[id] = details;
    }

    public void AddItemToDC(Item item)
    {
        inventory.AddItem(item);
    }

    public Inventory Inventory { get { return inventory; } }
    public GameObject GameObject { get { return gameObject; } }
    public List<string> InventoryList { get { return inventoryList; } }
    public Dictionary<string, string> InventorySlots { get { return null; } }

    [SerializeField]
    private bool isDataLoaded;
    public override bool IsDataLoaded { get { return isDataLoaded; } }

    public override Soldier PlacedBy => placedBy;
}
