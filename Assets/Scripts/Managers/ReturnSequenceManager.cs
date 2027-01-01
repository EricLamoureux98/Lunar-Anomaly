using System.Collections;
using LunarAnomaly;
using UnityEngine;

public class ReturnSequenceManager : MonoBehaviour
{


    void Start()
    {
        if (GameManager.Instance.CurrentSession.HasVisitedAnomaly)
        {
            StartCoroutine(ReturnRoutine());
        }
    }

    IEnumerator ReturnRoutine()
    {        
        yield return new WaitForSeconds(5f);

        // turn on HUD
        // notify flashlight available
        // on screen notification
        // update objective
    }
}
