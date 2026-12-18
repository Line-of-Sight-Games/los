using UnityEngine;

public class POIBodyCollider : BaseBodyCollider
{
    public POI linkedPOI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        linkedBody = linkedPOI;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public POI LinkedPOI 
    { 
        get { return linkedPOI; } 
        set { linkedPOI = value; } 
    }
}
