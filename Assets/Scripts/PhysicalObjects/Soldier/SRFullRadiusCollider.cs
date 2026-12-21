using System.Linq;
using System.Reflection.Emit;
using UnityEngine;

public class SRFullRadiusCollider : SoldierTriggerCollider
{
    public SRHalfRadiusCollider halfCollider;
    public SRMinRadiusCollider minCollider;
    public int ActivePMultiplier(Soldier detectee)
    {
        int pMultiplier = 1;
        if (halfCollider.soldiersWithinHalfSR.Contains(detectee.Id))
            pMultiplier = 2;
        if (minCollider.soldiersWithinMinSR.Contains(detectee.Id))
            pMultiplier = 3;

        return pMultiplier;
    }
    public string DetermineDetecteeLabel(Soldier detector, Soldier detectee)
    {
        if (detectee.ActiveC > detector.ActivePForDetection(ActivePMultiplier(detectee)))
            return "AVOID";
        else if (detector.IsOnOverwatch())
        {
            if (detectee.causeOfLosCheck.Contains("move") || (detectee.causeOfLosCheck.Contains("Overwatch")))
                return "OVERWATCH";
            else
                return "DETECT";
        }
        else
            return "DETECT";
    }
    public void OnTriggerEnter(Collider colliderThatEntered)
    {
        if (LinkedSoldier.IsConscious())
        {
            if (!LinkedSoldier.IsUsingBinoculars()) //only use SR collider if soldier is not using binoculars
            {
                if (IsValidBodyCollision(colliderThatEntered, out BaseBodyCollider bodyThatEntered))
                {
                    if (bodyThatEntered.TryGetComponent(out SoldierBodyCollider soldierThatEntered))
                    {
                        Soldier detector = LinkedSoldier;
                        Soldier detectee = soldierThatEntered.LinkedSoldier;

                        if (detectee.IsAlive() && detector.IsOppositeTeamAs(detectee))
                        {
                            //flag that the soldier is within the collider
                            if (!detector.soldiersWithinAnyCollider.Contains(detectee.Id))
                                detector.soldiersWithinAnyCollider.Add(detectee.Id);

                            if (detector.losCheck || detectee.losCheck) //only trigger if a change has happened
                            {
                                MenuManager.Instance.detectionUI.LOSAlertSoldierSoldierStart(detector, detectee, DetermineDetecteeLabel(detector, detectee));
                                //print($"{soldierThatEntered.LinkedSoldier.soldierName} entered the SRFullRadiusCollider of {LinkedSoldier.soldierName} at {CollisionPoint(colliderThatEntered)}");
                            }
                        }
                    }
                    else if (bodyThatEntered.TryGetComponent(out POIBodyCollider poiThatEntered))
                    {
                        Soldier detector = LinkedSoldier;
                        POI poi = poiThatEntered.LinkedPOI;

                        bool isRevealed = detector.soldierTeam.Equals(1) ? poi.revealedTeam1 : poi.revealedTeam2;
                        if (isRevealed)
                            return;

                        if (poi.placedBy == null || detector.IsOppositeTeamAs(poi.placedBy))
                        {
                            if (detector.stats.P.Val > poi.ActiveC)
                            {
                                MenuManager.Instance.detectionUI.LOSAlertSoldierPOI(detector, poi);
                                print($"{poiThatEntered.LinkedPOI} ({poiThatEntered.LinkedPOI.X},{poiThatEntered.LinkedPOI.Y},{poiThatEntered.LinkedPOI.Z}) entered the SRFullRadiusCollider of {LinkedSoldier.soldierName} at {CollisionPoint(colliderThatEntered)}");
                            }
                        }
                    }
                }
            }
        }
    }
    public void OnTriggerStay(Collider colliderThatStayed)
    {
        if (LinkedSoldier.IsConscious())
        {
            if (!LinkedSoldier.IsUsingBinoculars()) //only use SR collider if soldier is not using binoculars
            {
                if (IsValidBodyCollision(colliderThatStayed, out BaseBodyCollider bodyThatStayed))
                {
                    if (bodyThatStayed.TryGetComponent(out SoldierBodyCollider soldierThatStayed))
                    {
                        Soldier detector = LinkedSoldier;
                        Soldier detectee = soldierThatStayed.LinkedSoldier;

                        if (detectee.IsAlive() && detector.IsOppositeTeamAs(detectee))
                        {
                            //flag that the soldier is within the collider
                            if (!detector.soldiersWithinAnyCollider.Contains(detectee.Id))
                                detector.soldiersWithinAnyCollider.Add(detectee.Id);

                            if (detector.losCheck || detectee.losCheck) //only trigger if a change has happened
                            {
                                MenuManager.Instance.detectionUI.LOSAlertSoldierSoldierStay(detector, detectee, DetermineDetecteeLabel(detector, detectee));
                                //print($"{soldierThatStayed.LinkedSoldier.soldierName} stayed in the SRFullRadiusCollider of {LinkedSoldier.soldierName} at {CollisionPoint(colliderThatStayed)}");
                            }
                        }
                    }
                    else if (bodyThatStayed.TryGetComponent(out POIBodyCollider poiThatStayed))
                    {
                        Soldier detector = LinkedSoldier;
                        POI poi = poiThatStayed.LinkedPOI;

                        bool isRevealed = detector.soldierTeam.Equals(1) ? poi.revealedTeam1 : poi.revealedTeam2;
                        if (isRevealed)
                            return;

                        if (poi.placedBy == null || detector.IsOppositeTeamAs(poi.placedBy))
                        {
                            if (detector.stats.P.Val > poi.ActiveC)
                            {
                                MenuManager.Instance.detectionUI.LOSAlertSoldierPOI(detector, poi);
                                print($"{poiThatStayed.LinkedPOI} ({poiThatStayed.LinkedPOI.X},{poiThatStayed.LinkedPOI.Y},{poiThatStayed.LinkedPOI.Z}) stayed in the SRFullRadiusCollider of {LinkedSoldier.soldierName} at {CollisionPoint(colliderThatStayed)}");
                            }
                        }
                    }
                }
            }
        }
    }
    public void OnTriggerExit(Collider colliderThatExited)
    {
        if (LinkedSoldier.IsConscious())
        {
            if (!LinkedSoldier.IsUsingBinoculars()) //only use SR collider if soldier is not using binoculars
            {
                if (IsValidBodyCollision(colliderThatExited, out BaseBodyCollider bodyThatExited))
                {
                    if (bodyThatExited.TryGetComponent(out SoldierBodyCollider soldierThatExited))
                    {
                        Soldier detector = LinkedSoldier;
                        Soldier detectee = soldierThatExited.LinkedSoldier;

                        if (detectee.IsAlive() && detector.IsOppositeTeamAs(detectee))
                        {
                            if (detector.soldiersWithinAnyCollider.Contains(detectee.Id))
                            {
                                detector.soldiersWithinAnyCollider.Remove(detectee.Id); //flag that the soldier has left the collider

                                if (detector.losCheck || detectee.losCheck) //only trigger if a change has happened
                                {
                                    MenuManager.Instance.detectionUI.LOSAlertSoldierSoldierEnd(detector, detectee, DetermineDetecteeLabel(detector, detectee));
                                    //print($"{soldierThatExited.LinkedSoldier.soldierName} exited the SRFullRadiusCollider of {LinkedSoldier.soldierName} at {CollisionPoint(colliderThatExited)}");
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}
