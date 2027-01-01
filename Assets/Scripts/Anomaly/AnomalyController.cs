using System;
using System.Collections;
using LunarAnomaly;
using LunarAnomaly.Gameplay;
using LunarAnomaly.UI;
using UnityEngine;

public class AnomalyController : MonoBehaviour
{
    [SerializeField] ScreenEffect screenEffect;
    [SerializeField] Animator anomalyAnim;

    [SerializeField] Transform anomalyLocation;
    [SerializeField] DiscoveryZone distantDiscoveryZone;
    [SerializeField] DiscoveryZone middleDiscoveryZone;
    [SerializeField] DiscoveryZone structureDiscoveryZone;
    [SerializeField] DiscoveryZone audioDiscoveryZone;

    [SerializeField] GameObject anomalyModels;
    // [SerializeField] GameObject anomalyCenterObject;

    Coroutine startAnomalyRoutine;
    Coroutine discoverAnomalyRoutine;
    Coroutine anomalyWakeupRoutine;
    Coroutine wardAudioRoutine;

    bool anomalyStructureActive;
    // bool anomalyInteriorActive;

    public bool AnomalyControllerActive { get; private set; }

    // To WaypointManager
    public static event Action<Transform> OnUpdateWaypointTarget;
    public static event Action<bool> OnUpdateWaypointActive;
    // To ObjectiveManager
    public static event Action<ProgressionStage> OnAnomalyProgress;
    // To AnomalyTriggerZone
    public static event Action<bool> OnAnomalyTriggerZoneActive;

    void OnEnable()
    {
        ObjectiveManager.OnBeginAnomalyObjective += BeginAnomalyObjective;
        DiscoveryZone.OnAnomalyZoneEntered += OnAnomalyZoneEntered;
        AnomalyTriggerZone.OnAnomalyInteract += AnomalyInteraction;
    }

    void OnDisable()
    {
        ObjectiveManager.OnBeginAnomalyObjective -= BeginAnomalyObjective;
        DiscoveryZone.OnAnomalyZoneEntered -= OnAnomalyZoneEntered;
        AnomalyTriggerZone.OnAnomalyInteract -= AnomalyInteraction;
    }

    void Start()
    {
        anomalyModels.SetActive(false);

        // if (GameManager.Instance.CurrentSession.HasVisitedAnomaly)
        // {
        //     // Initialize
        // }
    }

    void BeginAnomalyObjective()
    {     
        if (startAnomalyRoutine == null && !AnomalyControllerActive)
            startAnomalyRoutine = StartCoroutine(StartAnomalyObjectiveRoutine());
    }

    IEnumerator StartAnomalyObjectiveRoutine()
    {
        AnomalyControllerActive = true;

        TerminalUI.OnRequestNotification(NotificationMessage.PriorityUpdate);
        
        yield return new WaitForSeconds(4f);
        TerminalUI.OnRequestNotification(NotificationMessage.AnomalyDetected);
        
        yield return new WaitForSeconds(4f);
        TerminalUI.OnRequestNotification(NotificationMessage.InvestigateAnomaly);

        yield return new WaitForSeconds(4f);
        OnAnomalyProgress?.Invoke(ProgressionStage.Anomaly);
        OnUpdateWaypointTarget?.Invoke(anomalyLocation);
        OnUpdateWaypointActive?.Invoke(true);

        distantDiscoveryZone.ChangeActive(true);
        middleDiscoveryZone.ChangeActive(true);
        structureDiscoveryZone.ChangeActive(true);
        audioDiscoveryZone.ChangeActive(true);

        startAnomalyRoutine = null;        
    }

    public void OnAnomalyZoneEntered(DiscoveryType zone)
    {
        if (!AnomalyControllerActive) return;

        switch (zone)
        {
            case DiscoveryType.AnomalyDistant:
                // Debug.Log("Entering Outer Anomaly Zone");
                TerminalUI.OnRequestNotification(NotificationMessage.AnomalySignalIncrease);
                TerminalUI.OnRequestNotificationDelayed(NotificationMessage.InterferenceDetected, 10f);
                break;
            
            case DiscoveryType.AnomalyMiddle:
                // Debug.Log("Entering Middle Anomaly Zone");
                TerminalUI.OnRequestNotification(NotificationMessage.SignalOrigin);
                TerminalUI.OnRequestNotificationDelayed(NotificationMessage.WeHaveBeenWaiting, 4f);
                TerminalUI.OnRequestNotificationDelayed(NotificationMessage.CommunicationLost, 15f);
                break;
            
            case DiscoveryType.AnomalyStructure:
                // Debug.Log("Entering Inner Anomaly Zone");
                if (discoverAnomalyRoutine == null)
                    startAnomalyRoutine = StartCoroutine(AnomalyStructureDiscovery());
                break;

            case DiscoveryType.AnomalyActivate:
                // Debug.Log("Entering Audio Zone");
                if (anomalyWakeupRoutine == null)
                    anomalyWakeupRoutine = StartCoroutine(AnomalyWakeUp());
                // if (wardAudioRoutine == null)
                //     wardAudioRoutine = StartCoroutine(AnomalyWardAudio());
                break;
        }
    }

    IEnumerator AnomalyStructureDiscovery()
    {
        // yield return new WaitForSeconds(1f);        

        // Glimpse of Anomaly
        yield return new WaitForSeconds(3.5f);
        OnUpdateWaypointActive?.Invoke(false); // <-- Hide waypoint
        screenEffect.PlayScreenEffect(ScreenEffectType.ShortToWhite);
        SoundManager.PlaySound(SoundType.AnomalyHighPitchShort);
        yield return new WaitForSeconds(0.15f);
        anomalyModels.SetActive(true);

        // Anomaly gone
        yield return new WaitForSeconds(0.3f);
        screenEffect.PlayScreenEffect(ScreenEffectType.ShortBlink);
        yield return new WaitForSeconds(0.15f);
        anomalyModels.SetActive(false);

        // Second Glimpse of Anomaly
        // yield return new WaitForSeconds(4.5f);
        // screenEffect.PlayScreenEffect(ScreenEffectType.ShortToWhite);
        // yield return new WaitForSeconds(0.15f);
        // anomalyObject.SetActive(true);

        // Anomaly gone
        // yield return new WaitForSeconds(1.25f);
        // screenEffect.PlayScreenEffect(ScreenEffectType.ShortBlink);
        // yield return new WaitForSeconds(0.15f);
        // anomalyObject.SetActive(false);

        // Anomaly is back
        yield return new WaitForSeconds(6f);
        screenEffect.PlayScreenEffect(ScreenEffectType.LongToWhite);
        SoundManager.PlaySound(SoundType.AnomalyHighPitchLong);        
        yield return new WaitForSeconds(0.25f);
        anomalyModels.SetActive(true);

        yield return new WaitForSeconds(1f);
        SoundManager.PlaySound(SoundType.Voices, 0.2f);

        anomalyStructureActive = true;
        OnAnomalyTriggerZoneActive?.Invoke(true);
    }

    IEnumerator AnomalyWakeUp()
    {
        if (!anomalyStructureActive) Debug.Log("Anomaly structure not ready");
        yield return new WaitUntil(() => anomalyStructureActive); // <-- Make this smarter

        // SoundManager.PlaySound(SoundType.Voices, 0.2f);

        SoundManager.PlaySound(SoundType.AnomalayStartHum);
        yield return new WaitForSeconds (1f);
        anomalyAnim.SetBool("IsAwake", true);

        
        yield return new WaitForSeconds(4f);

        if (wardAudioRoutine == null)
            wardAudioRoutine = StartCoroutine(AnomalyWardAudio());

    }

    IEnumerator AnomalyWardAudio()
    {       
        SoundManager.PlaySound(SoundType.WardNothingHere, 0.02f);

        Debug.Log("Audio playing");

        yield return new WaitForSeconds(9f);
        
        SoundManager.PlaySound(SoundType.WardNothingHere, 0.07f);

        yield return new WaitForSeconds(9f);

        SoundManager.PlaySound(SoundType.WardLetItSeeYou, 0.15f);
    }

    void AnomalyInteraction()
    {
        GameManager.Instance.LoadAnomalyVoidScene();
    }
}
