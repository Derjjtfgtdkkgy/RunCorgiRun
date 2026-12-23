using UnityEngine;

public class PillPlacer : TimedObjectPlacer
{
    public void Start()
    {
        maximumSecondsToWait = GameParameters.PillMaximumSecondsToWait;
        minimumSecondsToWait = GameParameters.PillMinimumSecondsToWait;
    }
}
