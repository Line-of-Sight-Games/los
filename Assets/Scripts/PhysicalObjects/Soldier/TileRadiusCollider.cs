using UnityEngine;

public class TileRadiusCollider : SoldierTriggerCollider
{
    public void OnTriggerEnter(Collider colliderThatEntered)
    {
        if (IsValidBodyCollision(colliderThatEntered, out BaseBodyCollider bodyThatEntered))
        {
            if (TryGetComponent(out SoldierBodyCollider soldierThatEntered))
            {
                //print($"{soldierThatEntered.LinkedSoldier.soldierName} entered the TileRadiusCollider of {LinkedSoldier.soldierName} at {CollisionPoint(colliderThatEntered)}");
            }
            else if (TryGetComponent(out POIBodyCollider poiThatEntered))
            {
                print($"{poiThatEntered.LinkedPOI} ({poiThatEntered.LinkedPOI.X},{poiThatEntered.LinkedPOI.Y},{poiThatEntered.LinkedPOI.Z}) entered the TileRadiusCollider of {LinkedSoldier.soldierName} at {CollisionPoint(colliderThatEntered)}");
            }
        }
    }
    public void OnTriggerExit(Collider colliderThatEntered)
    {
        if (IsValidBodyCollision(colliderThatEntered, out BaseBodyCollider bodyThatEntered))
        {
            if (TryGetComponent(out SoldierBodyCollider soldierThatEntered))
            {
                //print($"{soldierThatEntered.LinkedSoldier.soldierName} exited the TileRadiusCollider of {LinkedSoldier.soldierName} at {CollisionPoint(colliderThatEntered)}");
            }
            else if (TryGetComponent(out POIBodyCollider poiThatEntered))
            {
                print($"{poiThatEntered.LinkedPOI} ({poiThatEntered.LinkedPOI.X},{poiThatEntered.LinkedPOI.Y},{poiThatEntered.LinkedPOI.Z}) exited the TileRadiusCollider of {LinkedSoldier.soldierName} at {CollisionPoint(colliderThatEntered)}");
            }
        }
    }
}
