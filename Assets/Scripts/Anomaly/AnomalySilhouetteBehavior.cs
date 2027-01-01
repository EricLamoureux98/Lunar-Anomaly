using System.Collections;
using UnityEngine;

public class AnomalySilhouetteBehavior : MonoBehaviour
{
    [SerializeField] Transform silhouettePos;
    [SerializeField] Transform playerPos;
    SpriteRenderer spriteRenderer;
    // [SerializeField] Animator anim;

    [SerializeField] float rotationSpeed = 25f;

    Transform currentTarget;

    void OnEnable()
    {
        AnomalyVoidController.OnTurnToPlayer += StartLookAtPlayer;
        AnomalyVoidController.OnDisableSpectators += DisableSpectator;
    }

    void OnDisable()
    {
        AnomalyVoidController.OnTurnToPlayer -= StartLookAtPlayer;
        AnomalyVoidController.OnDisableSpectators -= DisableSpectator;
    }

    void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }
    void Start()
    {        
        currentTarget = silhouettePos;
        LookAtObject(silhouettePos);  
        StartCoroutine(RandomFadeIn());
    }

    IEnumerator RandomFadeIn()
    {
        float waitTime = Random.Range(2.5f, 5f);

        yield return new WaitForSeconds(waitTime);

        if (spriteRenderer != null) 
            StartCoroutine(FadeInSilhouetteRoutine()); 
    }

    IEnumerator FadeInSilhouetteRoutine()
    {
        Color notVisible = spriteRenderer.color;
        Color visible = notVisible;
        visible.a = 1f;

        float duration = 1.5f;
        float timer = 0f;
        
        while (timer < duration)
        {
            timer += Time.deltaTime;
            spriteRenderer.color = Color.Lerp(notVisible, visible, timer);
            yield return null;				
        }

        yield break;
    }

    void LookAtObject(Transform target)
    {
        if (target == null) return;
        
        currentTarget = target;
        transform.LookAt(currentTarget);
    }

    void StartLookAtPlayer()
    {
        StartCoroutine(LookAtNewObject(playerPos));
    }

    IEnumerator LookAtNewObject(Transform target)
    {
        if (target == null) yield break;

        Vector3 direction = target.position - transform.position;
        Quaternion targetRotation = Quaternion.LookRotation(direction);

        while (Quaternion.Angle(transform.rotation, targetRotation) > 0.1f)
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            yield return null;
        }

        currentTarget = playerPos;
    }

    void DisableSpectator()
    {
        gameObject.SetActive(false);
    }
}
