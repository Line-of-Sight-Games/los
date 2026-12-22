using System;
using TMPro;
using UnityEngine;

public class Claymore : POI, IExplosive, IAmDisarmable
{
    public bool triggered;
    public bool exploded;
    public int facingX, facingY;

    private void Update()
    {
        if (Exploded)
            POIManager.Instance.DeactivatePOI(this);
    }
    public Claymore Init(Vector3 location, Tuple<int, int, int, bool, string> otherDetails)
    {
        id = GenerateGuid();
        poiType = "claymore";
        x = (int)location.x;
        y = (int)location.y;
        z = (int)location.z;
        c = otherDetails.Item1;
        facingX = otherDetails.Item2;
        facingY = otherDetails.Item3;
        triggered = otherDetails.Item4;
        placedById = otherDetails.Item5;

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
            facingX = Convert.ToInt32(details["facingX"]);
            facingY = Convert.ToInt32(details["facingY"]);

            //dynamic loading
            MapPhysicalPosition(x, y, z);
            poiPortrait = LoadPortrait(poiType);
            placedBy = SoldierManager.Instance.FindSoldierById(placedById);
        }

        isDataLoaded = true;
    }

    public override void SaveData(ref GameData data)
    {
        Debug.Log($"DERIVED SAVE CALLED: {poiType} | {id}");

        base.SaveData(ref data);

        details.Add("facingX", facingX);
        details.Add("facingY", facingY);

        data.allPOIDetails[id] = details;

        Debug.Log($"FINAL POI SAVE: {details["isDestroyed"]}");
    }
    public bool CheckClaymoreTriggered(Soldier triggeringSoldier)
    {
        if (triggeringSoldier.IsAlive())
        {
            Vector2 centreLine = new(facingX - X, facingY - Y);
            Vector2 targetLine = new(triggeringSoldier.X - X, triggeringSoldier.Y - Y);
            centreLine.Normalize();
            targetLine.Normalize();

            if (Vector2.Angle(centreLine, targetLine) <= 30f)
            {
                triggered = true;
                return true;
            }
        }

        return false;
    }
    public void CheckExplosionClaymore(Soldier explodedBy, bool exploded)
    {
        //play explosion sfx
        SoundManager.Instance.PlayExplosion();

        GameObject explosionList = Instantiate(MenuManager.Instance.explosionListPrefab, MenuManager.Instance.explosionUI.transform).GetComponent<ExplosionList>().Init($"Claymore : {X},{Y},{Z}", new(X, Y, Z)).gameObject;
        explosionList.transform.Find("ExplodedBy").GetComponent<TextMeshProUGUI>().text = explodedBy.id;

        float arc;
        if (exploded)
            arc = 360f;
        else
            arc = 60f;

        foreach (PhysicalObject obj in FindObjectsByType<PhysicalObject>())
        {
            if (PhysicalObjectWithinClaymoreCone(obj, arc))
            {
                if (obj is Item hitItem)
                    MenuManager.Instance.AddExplosionAlertItem(explosionList, hitItem, new(X, Y, Z), explodedBy, 8);
                else if (obj is POI hitPoi && hitPoi != this)
                    MenuManager.Instance.AddExplosionAlertPOI(explosionList, hitPoi, explodedBy, 8);
                else if (obj is Soldier hitSoldier)
                    MenuManager.Instance.AddExplosionAlert(explosionList, hitSoldier, new(X, Y, Z), explodedBy, 8, 0);
            }
        }

        //show explosion ui
        MenuManager.Instance.OpenExplosionUI();

        Exploded = true;
    }
    public bool PhysicalObjectWithinClaymoreCone(PhysicalObject obj, float radius)
    {
        if (obj.PhysicalObjectWithinRadius(this, 3))
        {
            Vector2 centreLine = new(facingX - X, facingY - Y);
            Vector2 targetLine = new(obj.X - X, obj.Y - Y);
            centreLine.Normalize();
            targetLine.Normalize();

            if (Vector2.Angle(centreLine, targetLine) <= radius / 2.0f)
                return true;
        }
        return false;
    }

    public bool Triggered 
    { get { return triggered; } set { triggered = value; } }
    public bool Exploded
    { get { return exploded; } set { exploded = value; } }
    public Sprite DisarmImage { get { return poiPortrait; } }

    [SerializeField]
    private bool isDataLoaded;
    public override bool IsDataLoaded { get { return isDataLoaded; } }

    public override Soldier PlacedBy => placedBy;
}
