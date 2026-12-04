using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Forwards pointer hold state from a UI control to the drive input aggregator.</summary>
public class HoldDriveInput : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public enum InputType { Left, Right, Throttle, Brake }

    public InputType inputType;
    public DriveInputAggregator input;

    private bool isHeld;

    private void Awake()
    {
        FindInput();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        SetHeld(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        SetHeld(false);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        SetHeld(false);
    }

    private void OnDisable()
    {
        SetHeld(false);
    }

    private void FindInput()
    {
        if (!input)
            input = Object.FindFirstObjectByType<DriveInputAggregator>();
    }

    private void SetHeld(bool held)
    {
        isHeld = held;
        if (!input)
            FindInput();

        if (input)
            input.SetButton(inputType, isHeld);
    }
}
