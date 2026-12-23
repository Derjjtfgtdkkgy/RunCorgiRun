using System.Collections;
using UnityEngine;

public class BeerPlacer : TimedObjectPlacer
{
    public void Start()
    {
        maximumSecondsToWait = GameParameters.BeerMaximumSecondsToWait;
        minimumSecondsToWait = GameParameters.BeerMinimumSecondsToWait;
    }
}
