using System;
using System.Collections;
using LunarAnomaly.UI;
using Unity.Cinemachine;
using UnityEngine;
	
namespace LunarAnomaly.Gameplay
{
	public class OutpostController : MonoBehaviour
	{	
		[Header("Animators")]
		[SerializeField] Animator powerBoxDoorAnim;
		[SerializeField] Animator powerSwitchesAnim;
		[SerializeField] Animator satelliteDishAnim;
		[SerializeField] Animator dishLeverAnim;
		[SerializeField] Animator bigButtonAnim;

		[Header("References")]
		[SerializeField] CinemachineImpulseSource outpostImpulseSource;
		[SerializeField] Renderer doorLight;
		[SerializeField] Renderer buttonLight;
		[SerializeField] Transform ladderTopPosition;
		[SerializeField] GameObject logCubeObj;
		[SerializeField] LightFlicker lightFlicker;
		DiscoveryZone discoveryZone;
		OutpostAirlock outpostAirlock;	
		OutpostUI outpostUI;

		// [SerializeField] bool debugIsPowered;
		public bool OutpostActive { get; private set; }
		bool isPowered;
		bool dishEnabled; 
		bool isRepaired; 
		bool powerBoxOpen;
		bool logViewed;

		// To OutpostUI - used in PipeValve
		public static Action<OutpostPrompt, bool> OnOutpostUIUpdate;
		public static event Action OnOutpostHideAllUI;
		// To OutpostTriggerZone - Used in PipeValve
		public static Action<OutpostPrompt, bool> OnTriggerZoneActive;
		// To PlayerState
		public static event Action<Transform> OnLadderUsed;
		// To OutpostRevealCinematic
		public static event Action OnCinematicSilhouetteSpawn;
		// To ObjectiveManager - Used in OutpostAirlock
		public static Action<ProgressionStage> OnOutpostAdvanced;

        void Awake()
        {
			discoveryZone = GetComponentInChildren<DiscoveryZone>();
            outpostAirlock = GetComponentInChildren<OutpostAirlock>();
			outpostUI = GetComponent<OutpostUI>();
        }

        void OnEnable()
        {
            //OutpostRepair.OnOutpostRepaired += HandleOutpostRepaired;
			OutpostTriggerZone.OnInteract += HandleInteract;
			OutpostRevealCinematic.OnDisableOutpost += DisableOutpost;
			ObjectiveManager.OnObjectiveProgressed += HandleObjectiveStage;
        }

        void OnDisable()
        {
            //OutpostRepair.OnOutpostRepaired -= HandleOutpostRepaired;
			OutpostTriggerZone.OnInteract -= HandleInteract;
			OutpostRevealCinematic.OnDisableOutpost -= DisableOutpost;
			ObjectiveManager.OnObjectiveProgressed -= HandleObjectiveStage;
        }

        // void Update()
        // {
        //     if (debugIsPowered && !isPowered)
        // 	{
        // 		HandleInteract(OutpostPrompt.TurnOnPower);
        // 	}
        // }

        void Start()
        {
            if (GameManager.Instance.CurrentSession.HasVisitedAnomaly)
			{
				DisableOutpost();
				return;
			}
        }

        void HandleObjectiveStage(ProgressionStage stage, int index)
		{
			if (stage != ProgressionStage.OutpostObjective) return;

			switch (index)
			{
				// Case 0 is not needed

				case 5:
					HandleOutpostRepaired();
					OnOutpostUIUpdate?.Invoke(OutpostPrompt.DishLever, true);
					OnTriggerZoneActive?.Invoke(OutpostPrompt.DishLever, true);
					break;
				
				case 6:
					HandleDishEnable();
					OnOutpostUIUpdate?.Invoke(OutpostPrompt.TurnOnPower, true);
					OnTriggerZoneActive?.Invoke(OutpostPrompt.TurnOnPower, true);
					break;
				
				case 7: 
					HandleOutpostStart();
					OnOutpostUIUpdate?.Invoke(OutpostPrompt.EnterOutpost, true);
					OnTriggerZoneActive?.Invoke(OutpostPrompt.EnterOutpost, true);
					break;
				
				case 11:
					OnOutpostUIUpdate?.Invoke(OutpostPrompt.ExitOutpost, true);
					OnTriggerZoneActive?.Invoke(OutpostPrompt.ExitOutpost, true);
					break;
			}
		}

        void HandleInteract(OutpostPrompt prompt)
		{
			switch (prompt)
			{
				case OutpostPrompt.PowerPanel:
					TryOpenPowerbox();
					break;

				case OutpostPrompt.TurnOnPower:
					TryEnablePower();
					break;
				
				case OutpostPrompt.EnterOutpost:
					TryEnterOutpost();
					break;
				
				case OutpostPrompt.ExitOutpost:
					TryExitOutpost();
					break;
				
				case OutpostPrompt.UseLadder:
					OnLadderUsed?.Invoke(ladderTopPosition);
					break;

				case OutpostPrompt.DishLever:
					TryDishLever();
					break;

				case OutpostPrompt.ActivateOutpost:
					TryActivateOutpost();
					break;
				
				case OutpostPrompt.ViewLog:
					TryViewLog();
					break;
				
				case OutpostPrompt.InvestigateHelmet:
					HandleHelmetDiscovery();
					break;
			}
		}

		void HandleHelmetDiscovery()
		{
			OnOutpostAdvanced?.Invoke(ProgressionStage.OutpostObjective);
			OnOutpostUIUpdate?.Invoke(OutpostPrompt.InvestigateHelmet, false);
			OnTriggerZoneActive?.Invoke(OutpostPrompt.InvestigateHelmet, false);
			TerminalUI.OnRequestNotification?.Invoke(NotificationMessage.HelmetDiscovered1);
            TerminalUI.OnRequestNotificationDelayed?.Invoke(NotificationMessage.HelmetDiscovered2, 6f);
			discoveryZone.ChangeActive(true);
			HabitatController.OnUpdateWaypointTarget?.Invoke(this.transform);
            HabitatController.OnUpdateWaypointActive?.Invoke(true);
		}

		void HandleOutpostRepaired()
		{
			if (isRepaired) return; 

			isRepaired = true;
		}

		void TryOpenPowerbox()
		{
			if (powerBoxOpen) return;

			powerSwitchesAnim.SetBool("IsPowered", false);
			//OutpostDoorAnim.SetBool("IsOpen", false);
			//outpostAirlock.HandleDoorOpen(false);
			powerBoxOpen = true;
			powerBoxDoorAnim.SetBool("IsOpen", true);
			SoundManager.PlaySound(SoundType.OutpostSqueak, 1f);			
			OnOutpostUIUpdate?.Invoke(OutpostPrompt.PowerPanel, false);
		}

		// Called from door animation
		public void HandlePowerboxOpen()
		{
			if (!powerBoxOpen) return;

			SoundManager.PlaySound(SoundType.OutpostBang, 1f);
			CameraShakeManager.Instance.CameraShake(outpostImpulseSource, 0.03f);
			OnOutpostUIUpdate?.Invoke(OutpostPrompt.TurnOnPower, true);
			OnTriggerZoneActive?.Invoke(OutpostPrompt.TurnOnPower, true);
		}
		
		void TryDishLever()
		{
			if (dishEnabled) return;

			OnOutpostUIUpdate?.Invoke(OutpostPrompt.DishLever, false);
			dishLeverAnim.SetBool("LeverEnabled", true);
		}

		public void HandleDishEnable()
		{
			if (dishEnabled) return;

			SoundManager.PlaySound(SoundType.LeverPull, 1.5f);
			dishEnabled = true;
		}

        void TryEnablePower()
		{
			if (isRepaired && dishEnabled && !isPowered)
			{
				powerSwitchesAnim.SetBool("IsPowered", true);

				OnOutpostUIUpdate?.Invoke(OutpostPrompt.TurnOnPower, false);
				OnTriggerZoneActive?.Invoke(OutpostPrompt.TurnOnPower, false);

				doorLight.material.SetColor("_BaseColor", Color.green);
				doorLight.material.SetColor("_EmissionColor", Color.green);

				buttonLight.material.SetColor("_BaseColor", Color.red);
				buttonLight.material.SetColor("_EmissionColor", Color.red * 2.5f);
			}
			else
			{
				powerSwitchesAnim.SetTrigger("IsNotReady");
			}
		}

		// Called from switch animation
		public void HandlePowerSwitchSound()
		{
			SoundManager.PlaySound(SoundType.SwitchFlip, 2f);
		}

		void HandleOutpostStart()
		{
			isPowered = true;
			SoundManager.PlaySound(SoundType.MachineStart, 2f);
			satelliteDishAnim.SetBool("IsPowered", true);
		}

		void TryActivateOutpost()
		{
			if (isPowered && !OutpostActive)
			{
				SoundManager.PlaySound(SoundType.OutpostButton, 1f);
				lightFlicker.StartFlicker(1.5f);

				OnOutpostAdvanced?.Invoke(ProgressionStage.OutpostObjective);
				OutpostActive = true;
				bigButtonAnim.SetBool("IsPressed", true);
				OnOutpostUIUpdate?.Invoke(OutpostPrompt.ActivateOutpost, false);

				logCubeObj.SetActive(true);
				OnTriggerZoneActive?.Invoke(OutpostPrompt.ViewLog, true);
				OnOutpostUIUpdate?.Invoke(OutpostPrompt.ViewLog, true);
				OnCinematicSilhouetteSpawn?.Invoke();
			}
		}

		void DisableOutpost()
		{
			OutpostActive = false;
			isPowered = false;

			OnOutpostHideAllUI?.Invoke();

			doorLight.material.SetColor("_BaseColor", Color.red);
			doorLight.material.SetColor("_EmissionColor", Color.red);
		}

		void TryViewLog()
		{
			outpostUI.ShowLog();

			if (!logViewed)
				OnOutpostAdvanced?.Invoke(ProgressionStage.OutpostObjective);
				
			logViewed = true;
		}

		void TryEnterOutpost()
		{
			if (isPowered)
			{
				outpostAirlock.HandleDoorOpen(true);
				SoundManager.PlaySound(SoundType.DoorOpen, 0.5f);
			}
		}

		void TryExitOutpost()
		{
			if (isPowered)
			{
				outpostAirlock.TryExitOutpost();
			}
		}
    }
}


// Give the player a reason to repair the outpost. "Something caused it to break down" 

// Player repairs Outpost exterior - done
// Power box can be used - done
// Player enables power - done
// Door becomes active and can be opened - done
// Player enters - done
// Outpost pressurizes and door closes - done
// Player can activate Outpost - done
// Player presses activate button - done
// Power flickers and sounds of powering up - done
// "Log downloaded" - voice clip starts to play - sorta done
// Player goes to exit and open door - done
// Door opens and a silhouette is seen for a short moment - done
// Cut to black and play insanity sounds. Silhouette is gone - done
// Insanity system starts 0 - 100%
// Return to base
