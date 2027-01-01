using System;
using System.Collections;
using LunarAnomaly;
using LunarAnomaly.Gameplay;
using LunarAnomaly.UI;
using UnityEngine;

public class HabitatSilhouetteAirlockCinematic : MonoBehaviour
{
    [SerializeField] AnomalyController anomalyController;
    [SerializeField] ScreenEffect screenEffect;
    [SerializeField] GameObject silhouetteObj;
    // [SerializeField] float rotationTime = 2f;
    
    Coroutine blinkSilhouetteRoutine;

    // To PlayerState - Not currently used
    // public static event Action OnPlayerInactive;

    void OnEnable()
    {
        HabitatAirlock.OnAirlockDoorClose += TryShowSilhouette;
    }

    void OnDisable()
    {
        HabitatAirlock.OnAirlockDoorClose -= TryShowSilhouette;
    }

    void TryShowSilhouette()
    {
        if (anomalyController.AnomalyControllerActive && blinkSilhouetteRoutine == null)
        {
            blinkSilhouetteRoutine = StartCoroutine(BlinkSilhouetteRoutine());
        }
    }

    // OLD
    // IEnumerator RotateSilhouetteRoutine()
    // {
    //     Quaternion startRotation = silhouette.transform.rotation;
    //     Quaternion targetRotation = startRotation * Quaternion.Euler(0, 90, 0);
    //     float elapsed = 0f;

    //     silhouette.SetActive(true);

    //     while (elapsed < rotationTime)
    //     {
    //         elapsed += Time.deltaTime;
    //         float t = elapsed / rotationTime;

    //         silhouette.transform.rotation = Quaternion.Slerp(startRotation, targetRotation, t);

    //         yield return null;
    //     }

    //     silhouette.transform.rotation = targetRotation;

    //     yield return new WaitForSeconds(1f);

    //     screenEffect.PlayScreenEffect(ScreenEffectType.ToBlack);

    //     OnPlayerInactive?.Invoke();

    //     TerminalUI.OnRequestNotificationDelayed?.Invoke(NotificationMessage.EndOfDemo, 1f);

    //     yield return new WaitForSeconds(10f);

    //     GameManager.Instance.ReturnToMainMenu();

    //     rotateSilhouetteRoutine = null;
    // }

    IEnumerator BlinkSilhouetteRoutine()
    {
        screenEffect.PlayScreenEffect(ScreenEffectType.ShortBlink);

        // Temp fix
        Quaternion startRotation = silhouetteObj.transform.rotation;
        Quaternion targetRotation = startRotation * Quaternion.Euler(0, 90, 0);
        silhouetteObj.transform.rotation = targetRotation;

        yield return new WaitForSeconds(0.1f);

        silhouetteObj.SetActive(true);

        yield return new WaitForSeconds(2.5f);

        SoundManager.PlaySound(SoundType.AlienClick, 2f);

        screenEffect.PlayScreenEffect(ScreenEffectType.Cinematic);

        silhouetteObj.SetActive(false);

        // Old Demo Code
        // screenEffect.PlayScreenEffect(ScreenEffectType.ToBlack);
        // OnPlayerInactive?.Invoke();
        // TerminalUI.OnRequestNotificationDelayed?.Invoke(NotificationMessage.EndOfDemo, 1f);
        // yield return new WaitForSeconds(8f);
        // GameManager.Instance.ReturnToMainMenu();

        blinkSilhouetteRoutine = null;
    }
}
