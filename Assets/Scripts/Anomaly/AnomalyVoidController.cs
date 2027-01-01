using System;
using System.Collections;
using LunarAnomaly;
using LunarAnomaly.UI;
using UnityEngine;

public class AnomalyVoidController : MonoBehaviour
{
    [SerializeField] Animator silhouetteAnim;
    [SerializeField] Material silhouetteEyeMat;
    [SerializeField] GameObject helmetObj;
    [SerializeField] MeshRenderer groundMesh;
    [SerializeField] ScreenEffect screenEffect;
    
    // To PlayerLook
    public static event Action<bool> OnLockMouse;
    // To AnomalySilhouetteBehavior
    public static event Action OnTurnToPlayer;
    public static event Action OnDisableSpectators;
    // To SkyboxController
    public static event Action OnSetMilkyway;

    void Start()
    {
        helmetObj.SetActive(false);
        OnLockMouse?.Invoke(true);
        SetSilhouetteEyeBrightness(-10);
        StartCoroutine(SilhouetteCutscene());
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

    void LiftUpAnimation()
    {
        if (silhouetteAnim == null) return;

        silhouetteAnim.SetBool("LiftUp", true);
    }

    void SetSilhouetteEyeBrightness(float intensity)
    {
        Color newColor = Color.white * intensity;
        silhouetteEyeMat.SetColor("_EmissionColor", newColor);
    }
    
    IEnumerator SilhouetteCutscene()
    {
        yield return new WaitForSeconds(5f);    

        HelmetDropAnimation();
        yield return new WaitForSeconds(0.1f);
        helmetObj.SetActive(true);   

        // yield return new WaitUntil(() => silhouetteAnim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1.0f && !silhouetteAnim.IsInTransition(0));

        yield return new WaitForSeconds(5.5f);

        SetSilhouetteEyeBrightness(2.5f);
        OnTurnToPlayer?.Invoke();

        yield return new WaitForSeconds(1.25f);
        screenEffect.PlayScreenEffect(ScreenEffectType.LongToWhite);

        groundMesh.enabled = false;
        OnDisableSpectators?.Invoke();
        OnSetMilkyway?.Invoke();

        // yield return new WaitForSeconds(0.15f);

        ReachUpAnimation();

        yield return new WaitForSeconds(3f);

        LiftUpAnimation();

        yield return new WaitForSeconds(5.5f);
        screenEffect.PlayScreenEffect(ScreenEffectType.StayBlack);

        yield return new WaitForSeconds(2f);
        GameManager.Instance.CurrentSession.UpdateVisitedAnomaly(true);
        GameManager.Instance.LoadGameLevelScene();
    }
}
