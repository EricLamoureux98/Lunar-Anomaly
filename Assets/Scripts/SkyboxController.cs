using UnityEngine;

public class SkyboxController : MonoBehaviour
{
    [SerializeField] Material noStars;
    [SerializeField] Material milkyway;

    void OnEnable()
    {
        
    }

    void OnDisable()
    {
        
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
