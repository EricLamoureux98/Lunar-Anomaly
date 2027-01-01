using LunarAnomaly;
using UnityEngine;

public class SkyboxController : MonoBehaviour
{
    [SerializeField] Material noStars;
    [SerializeField] Material milkyway;
    [SerializeField] Light skyLight;
    [SerializeField] GameObject earthObj;
    [SerializeField] GameObject sunObj;

    void OnEnable()
    {
        AnomalyVoidController.OnSetMilkyway += SetMilkyway;
    }

    void OnDisable()
    {
        AnomalyVoidController.OnSetMilkyway -= SetMilkyway;
    }

    void Start()
    {
        if (GameManager.Instance.CurrentSession.HasVisitedAnomaly)
        {
            SetMilkyway();
            skyLight.intensity = 0.15f;
            earthObj.SetActive(false);
            sunObj.SetActive(false);
        }
    }

    void SetNoStars()
    {
        ChangeSkybox(noStars);
    }

    void SetMilkyway()
    {
        ChangeSkybox(milkyway);
    }

    void ChangeSkybox(Material newSkybox)
    {
        if (newSkybox == null) return;

        RenderSettings.skybox = newSkybox;

        // Update GI and reflections
        DynamicGI.UpdateEnvironment();
    }
}
