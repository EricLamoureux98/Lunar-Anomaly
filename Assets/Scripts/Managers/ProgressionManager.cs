using System;
using LunarAnomaly.UI;
using UnityEngine;

	
namespace LunarAnomaly.Gameplay
{
	public class ProgressionManager : MonoBehaviour
	{
		public ProgressionStage CurrentStage; // { get; private set; }

		// To ObjectiveManager
		public static event Action<ProgressionStage> OnStageChanged;
		// To TerminalInterfacePanel
		public static event Action<bool> OnTerminalInterfaceLock;

		[SerializeField] bool startWithAnomalyStage;

        void OnEnable()
        {
            TerminalInterfacePanel.OnPlayerProgressed += HandleConfirmed;
			OutpostRevealCinematic.OnOutpostMissionComplete += HandleConfirmed;
			ObjectiveManager.OnMiningObjectiveComplete += HandleConfirmed;
        }

        void OnDisable()
        {
            TerminalInterfacePanel.OnPlayerProgressed -= HandleConfirmed;
			OutpostRevealCinematic.OnOutpostMissionComplete -= HandleConfirmed;
			ObjectiveManager.OnMiningObjectiveComplete -= HandleConfirmed;
        }

        void Start()
        {
			// For skipping to anomaly stage objective
			DebugAnomalyStage();

			if (GameManager.Instance.CurrentSession.HasVisitedAnomaly)
			{
				AdvanceStage(ProgressionStage.Outro);
				return;
			}

			// Dec 26 - not sure if this is needed
            // AdvanceStage(ProgressionStage.Intro);

			if (CurrentStage == ProgressionStage.Intro) 
				OnTerminalInterfaceLock?.Invoke(true);
        }

		void DebugAnomalyStage()
		{
			if (startWithAnomalyStage)
			{
				AdvanceStage(ProgressionStage.Anomaly);
				HabitatController.OnTriggerZoneActive?.Invoke(HabitatPrompt.ExitHabitat, true);
                HabitatController.OnHabitatUIUpdate?.Invoke(HabitatPrompt.ExitHabitat, true);
				return;
			}
		}

		void HandleConfirmed()
		{
			AdvanceStage(GetNextStage(CurrentStage));
		}

		ProgressionStage GetNextStage(ProgressionStage stage)
		{
			switch (stage)
			{
				case ProgressionStage.Intro:
					return ProgressionStage.OutpostObjective; // New stage

				case ProgressionStage.OutpostObjective:
					return ProgressionStage.SampleObjective;

				case ProgressionStage.SampleObjective:
					return ProgressionStage.Anomaly;

				case ProgressionStage.Anomaly:
					return ProgressionStage.Outro;
				
				case ProgressionStage.Outro:
					return stage;

				default:
					return stage;
			}
		}

		void AdvanceStage(ProgressionStage newStage)
		{
			if (newStage == CurrentStage) return;

			CurrentStage = newStage;
			OnStageChanged?.Invoke(CurrentStage);

			if (newStage != ProgressionStage.NoObjective)
				OnTerminalInterfaceLock?.Invoke(false);
		}
    }
}

public enum ProgressionStage
{
	Intro,
	SampleObjective,
	OutpostObjective,
	Outro,
	NoObjective,
	Anomaly
}
