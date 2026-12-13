using System;
using LunarAnomaly.Input;
using UnityEngine;

public class AnomalyTriggerZone : MonoBehaviour
{
    [SerializeField] CanvasGroup canvasGroup;

    bool playerInside;
    [SerializeField] bool triggerActive;

    // To AnomalyController
    public static event Action OnAnomalyInteract;

    void OnEnable()
    {
        InputHandler.OnInteractPressed += HandleInteract;
        AnomalyController.OnAnomalyTriggerZoneActive += HandleActive;
    }

    void OnDisable()
    {
        InputHandler.OnInteractPressed -= HandleInteract;
        AnomalyController.OnAnomalyTriggerZoneActive -= HandleActive;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
            if (canvasGroup != null) canvasGroup.alpha = 1f;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
            if (canvasGroup != null) canvasGroup.alpha = 0f;
        }
    }

    void HandleActive(bool active)
    {
        triggerActive = active;
    }

    void HandleInteract()
    {
        if (playerInside && triggerActive)
        {
            OnAnomalyInteract?.Invoke();
        }
    }
}

