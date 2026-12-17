using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SoldierManager : MonoBehaviour, IDataPersistence
{
    public static SoldierManager Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public List<string> allSoldierIds = new();
    public List<Soldier> allSoldiers = new();
    public Soldier soldierPrefab;

    public GameObject friendlyDisplayColumn, enemyDisplayColumn;
    private void Update()
    {
        foreach (SoldierUI soldierUI in FindObjectsByType<SoldierUI>())
        {
            if (soldierUI.linkedSoldier != null)
            {
                if (soldierUI.linkedSoldier.IsOnturn())
                    soldierUI.DisplayInFriendlyColumn();
                else
                    soldierUI.DisplayInEnemyColumn();
            }
        }
        
        //order soldiers by display priority
        SetSiblingIndexByPriority();
    }
    public void SetSiblingIndexByPriority()
    {
        // Get all sibling components
        Soldier[] allSoldiers = FindObjectsByType<Soldier>();

        // Sort siblings by soldierDisplayPriority in ascending order
        System.Array.Sort(allSoldiers, (x, y) => x.soldierDisplayPriority.CompareTo(y.soldierDisplayPriority));

        // Set the sibling index of the soldiers and their linkedUI based on the sorted order
        for (int i = 0; i < allSoldiers.Length; i++)
        {
            allSoldiers[i].transform.SetSiblingIndex(i);
            allSoldiers[i].soldierUI.transform.SetSiblingIndex(i);
        }
    }
    public void LoadData(GameData data)
    {
        // Keep track of existing soldiers and their UI objects.
        Dictionary<string, Soldier> existingSoldiers = new Dictionary<string, Soldier>();

        foreach (Soldier soldier in FindObjectsByType<Soldier>())
        {
            if (soldier != null && !string.IsNullOrEmpty(soldier.id))
            {
                existingSoldiers[soldier.id] = soldier;
            }
        }

        allSoldierIds = data.allSoldiersIds;

        foreach (string id in allSoldierIds)
        {
            Soldier newSoldier;

            if (existingSoldiers.TryGetValue(id, out Soldier existingSoldier)
                && existingSoldier != null)
            {
                // Reuse the existing soldier.
                newSoldier = existingSoldier;
            }
            else
            {
                // Only create a soldier if one doesn't already exist.
                newSoldier = Instantiate(soldierPrefab);
                newSoldier.id = id;
            }

            newSoldier.LoadData(data);

            // Reuse its UI if it exists; otherwise LinkWithUI should create one.
            if (newSoldier.soldierUI == null)
            {
                if (newSoldier.IsOnturn())
                    newSoldier.LinkWithUI(friendlyDisplayColumn.transform);
                else
                    newSoldier.LinkWithUI(enemyDisplayColumn.transform);
            }
            else
            {
                // Move the existing UI to the appropriate team column.
                Transform targetColumn = newSoldier.IsOnturn()
                    ? friendlyDisplayColumn.transform
                    : enemyDisplayColumn.transform;

                newSoldier.soldierUI.transform.SetParent(targetColumn, false);
            }
        }

        RefreshSoldierList();
        isDataLoaded = true;
    }


    public void SaveData(ref GameData data)
    {
        // Ensure the collections exist.
        if (data.allSoldiersIds == null)
            data.allSoldiersIds = new List<string>();

        if (data.allSoldiersDetails == null)
            data.allSoldiersDetails = new Dictionary<string, Dictionary<string, object>>();

        // Find every soldier currently in the scene.
        Soldier[] soldiers = FindObjectsByType<Soldier>();

        foreach (Soldier soldier in soldiers)
        {
            if (soldier == null || string.IsNullOrEmpty(soldier.id))
                continue;

            // Register the soldier ID.
            if (!data.allSoldiersIds.Contains(soldier.id))
                data.allSoldiersIds.Add(soldier.id);

            // Save the soldier's individual details.
            soldier.SaveData(ref data);
        }

        // Update the manager's own list.
        allSoldierIds = new List<string>(data.allSoldiersIds);

        Debug.Log($"SoldierManager saved {soldiers.Length} soldiers.");
    }


    public void RefreshSoldierList()
    {
        allSoldiers = FindObjectsByType<Soldier>().ToList();
    }
    public Soldier FindSoldierByName(string name)
    {
        foreach (Soldier s in allSoldiers)
        {
            if (s.soldierName == name)
                return s;
        }
        return null;
    }
    public Soldier FindSoldierById(string id)
    {
        foreach (Soldier s in allSoldiers)
        {
            if (s.id == id)
                return s;
        }
        return null;
    }

    [SerializeField]
    private bool isDataLoaded;
    public bool IsDataLoaded { get { return isDataLoaded; } }
}
