using LunarAnomaly;
using LunarAnomaly.Input;
using UnityEngine;

public class Flashlight : MonoBehaviour
{
    [SerializeField] GameObject flashlightObj;
    InputHandler inputHandler;

    bool flashlightAvailable;
    bool flashlightEnabled;

    void OnEnable()
    {
        InputHandler.OnFlashlightPressed += UpdateFlashlightVisible;
    }

    void OnDisable()
    {
        InputHandler.OnFlashlightPressed -= UpdateFlashlightVisible;
    }

    void Awake()
    {
        inputHandler = GetComponentInParent<InputHandler>();
        if (inputHandler == null) Debug.Log("InputHandler not found!");
    }

    void UpdateFlashlightVisible()
    {
        if (!flashlightAvailable) return;
        if (!GameManager.Instance.CurrentSession.HasVisitedAnomaly) return;

        flashlightEnabled = !flashlightEnabled;
        flashlightObj.SetActive(flashlightEnabled);
    }

    void UpdateFlashlightAvilable(bool available)
    {
        flashlightAvailable = available;
    }
}
