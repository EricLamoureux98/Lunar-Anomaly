using System.Collections;
using UnityEngine;

public class AnomalySilhouetteBehavior : MonoBehaviour
{

    [SerializeField] Transform helmetPos;
    [SerializeField] Transform playerPos;
    // [SerializeField] Animator anim;

    [SerializeField] float rotationSpeed = 25f;

    Transform currentTarget;
    public bool LookAtPlayer; // For Debugging
    public bool LookAtHelmet;
    

    void Start()
    {        
        currentTarget = helmetPos;
        LookAtObject(helmetPos);        
    }

    void Update()
    {
        // This shoud not be in update
        if (LookAtPlayer)
        {
            StartCoroutine(LookAtNewObject(playerPos));
            LookAtPlayer = false;
        }

        // if (LookAtHelmet)
        // {
        //     LookAtObject(helmetPos);
        // }
    }

    

    // Add a lerp for look change
    // Maybe Coroutine
    void LookAtObject(Transform target)
    {
        if (target == null) return;
        
        currentTarget = target;
        transform.LookAt(currentTarget);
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

    // void LookAtNewObject(Transform target)
    // {
    //     if (target == null) return;

    //     Vector3 direction = target.position - currentTarget.position;
    //     Quaternion targetRotation = Quaternion.LookRotation(direction);

    //     transform.rotation = Quaternion.RotateTowards(currentTarget.rotation, targetRotation, 90f * Time.deltaTime);

    //     currentTarget = playerPos;
    // }
}
