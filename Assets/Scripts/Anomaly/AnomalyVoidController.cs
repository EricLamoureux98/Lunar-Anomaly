using System;
using System.Collections;
using UnityEngine;

public class AnomalyVoidController : MonoBehaviour
{
    [SerializeField] Animator silhouetteAnim;
    [SerializeField] Material silhouetteEyeMat;
    
    public static event Action<bool> OnLockMouse;

    void Start()
    {
        OnLockMouse?.Invoke(true);
        SetSilhouetteEyeBrightness(-10);
        StartCoroutine(SilhouetteCutscene());

        // if (silhouetteAnim != null) silhouetteAnim.SetBool("EyesClosed", true);
        // Invoke(nameof(HelmetDropAnimation), 2f); // Temp
    }

    void HelmetDropAnimation()
    {
        if (silhouetteAnim == null) return;

        silhouetteAnim.SetBool("HelmetDrop", true);
    }

    void ReachUpAnimation()
    {
        if (silhouetteAnim == null) return;

        silhouetteAnim.SetBool("ReachUp", true);
    }

    void SetSilhouetteEyeBrightness(float intensity)
    {
        Color newColor = Color.white * intensity;
        silhouetteEyeMat.SetColor("_EmissionColor", newColor);
    }
    
    IEnumerator SilhouetteCutscene()
    {
        HelmetDropAnimation();

        yield return new WaitUntil(() => silhouetteAnim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1.0f && !silhouetteAnim.IsInTransition(0));

        Debug.Log("Animation Finished");

        yield return new WaitForSeconds(1.5f);

        SetSilhouetteEyeBrightness(2.5f);

        ReachUpAnimation();
    }
}
