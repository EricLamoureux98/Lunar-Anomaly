using System;
using LunarAnomaly.UI;
using UnityEngine;

namespace LunarAnomaly.Gameplay
{
    public class DiscoveryZone : MonoBehaviour
    {   
        [SerializeField] DiscoveryType discoveryType;
        
        bool triggerActive;

        // To HabitatController
        public static event Action OnHabitatZoneEntered; 
        // To AnomalyManager       
        public static event Action<DiscoveryType> OnAnomalyZoneEntered;

        void OnTriggerEnter(Collider other)
        {       
            if (!triggerActive || !other.CompareTag("Player")) return;
            
            switch (discoveryType)
            {
                case DiscoveryType.Habitat:
                    TerminalUI.OnRequestNotification?.Invoke(NotificationMessage.HabitatInRange);
                    OnHabitatZoneEntered?.Invoke();
                    HabitatController.OnUpdateWaypointActive?.Invoke(false);
                    triggerActive = false;
                    // Disable waypoint
                    break;
                
                case DiscoveryType.Outpost:
                    TerminalUI.OnRequestNotification?.Invoke(NotificationMessage.OutpostObjective);
                    OutpostRepair.OnOutpostProgress?.Invoke(ProgressionStage.OutpostObjective);
                    HabitatController.OnUpdateWaypointActive?.Invoke(false);
                    triggerActive = false;
                    break;

                case DiscoveryType.AnomalyDistant:
                    OnAnomalyZoneEntered?.Invoke(discoveryType);
                    triggerActive = false;
                    break;
                
                case DiscoveryType.AnomalyMiddle:
                    OnAnomalyZoneEntered?.Invoke(discoveryType);
                    triggerActive = false;
                    break;

                case DiscoveryType.AnomalyStructure:
                    OnAnomalyZoneEntered?.Invoke(discoveryType);
                    triggerActive = false;
                    break;

                case DiscoveryType.AnomalyActivate:
                    OnAnomalyZoneEntered?.Invoke(discoveryType);
                    triggerActive = false;
                    break;

                case DiscoveryType.AnomalyReaction:
                    OnAnomalyZoneEntered?.Invoke(discoveryType);
                    triggerActive = false;
                    break;
            }              
        }

        public void ChangeActive(bool active)
        {
            triggerActive = active;
        }
    }
}

public enum DiscoveryType 
{ 
    Habitat, 
    Outpost, 
    AnomalyDistant, 
    AnomalyMiddle,
    AnomalyStructure,
    AnomalyActivate,
    AnomalyReaction
}