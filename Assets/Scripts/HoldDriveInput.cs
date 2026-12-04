using UnityEngine;
using UnityEngine.EventSystems;

public class HoldDriveInput : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public enum InputType { Left, Right, Throttle, Brake }
    public InputType inputType;
    public DriveInputAggregator input;

    void Awake()
    {
        if (!input) input = FindObjectOfType<DriveInputAggregator>();
    }

    public void OnPointerDown(PointerEventData eventData) => SetHeld(true);
    public void OnPointerUp(PointerEventData eventData) => SetHeld(false);
    public void OnPointerExit(PointerEventData eventData) => SetHeld(false);

    void OnDisable() => SetHeld(false);

    void SetHeld(bool held)
    {
        if (!input) input = FindObjectOfType<DriveInputAggregator>();
        if (input) input.SetButton(inputType, held);
    }
}