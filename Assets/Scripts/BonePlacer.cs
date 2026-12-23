using UnityEngine;

public class BonePlacer : TimedObjectPlacer
{
    public void Start()
    {
        maximumSecondsToWait = GameParameters.BoneMaximumSecondsToWait;
        minimumSecondsToWait = GameParameters.BoneMinimumSecondsToWait;
    }
}
