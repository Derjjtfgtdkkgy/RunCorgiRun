using UnityEngine;

public class MoonshinePlacer : TimedObjectPlacer
{
    public Sounds Sounds;
    public void Start()
    {
        maximumSecondsToWait = GameParameters.MoonshineMaximumSecondsToWait;
        minimumSecondsToWait = GameParameters.MoonshineMinimumSecondsToWait;
    }
    
    protected override void Place()
    {
        Instantiate(Prefab, SpawnTools.RandomTopOfScreenLocationWorldSpace(), Quaternion.identity);
        Sounds.PlayFallingSound();
    }
}
