using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class TimedObjectPlacer : MonoBehaviour
{
    public GameObject Prefab;
    public float minimumSecondsToWait;
    public float maximumSecondsToWait;
    
    private bool isOkToCreate = true;
    private bool isActive = false;
    private Coroutine countdownCoroutine;
    public void Update()
    {
        if (!isActive)
        {
            return;
        }
        if (isOkToCreate)
        {
            countdownCoroutine = StartCoroutine(CountdownUntilCreation());
        }
    }

    public void StartPlacing()
    {
      
        isOkToCreate = true;
        isActive = true;
    }
    
    public void StopPlacing()
    {
      
        isOkToCreate = false;
        isActive = false;

        if (countdownCoroutine != null)
        {
            StopCoroutine(countdownCoroutine);
        }

        CleanupPlacedObjects();
    }

    private void CleanupPlacedObjects()
    {
        List<GameObject> placedObjects = GameObject.FindGameObjectsWithTag(Prefab.tag).ToList();

        for (int i = 0; i < placedObjects.Count; i++)
        {
            Destroy(placedObjects[i]);
        }
    }

    IEnumerator CountdownUntilCreation()
    {
        isOkToCreate = false;

        float secondsToWait = Random.Range(minimumSecondsToWait, maximumSecondsToWait);
        
        yield return new WaitForSeconds(secondsToWait);
        Place();
        
        isOkToCreate = true;
    }
    protected virtual void Place()
    {
        Instantiate(Prefab, SpawnTools.RandomLocationWorldSpace(), Quaternion.identity);
    }

}
