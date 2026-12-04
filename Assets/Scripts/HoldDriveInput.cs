using UnityEngine;
using UnityEngine.EventSystems;

public class HoldDriveInput : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public enum InputType { Left, Right, Throttle, Brake }
    public InputType inputType;
    private DriveInputAggregator input;

    private void Awake() => input = FindObjectOfType<DriveInputAggregator>();
    public void OnPointerDown(PointerEventData eventData) => Apply(true);
    public void OnPointerUp(PointerEventData eventData) => Apply(false);
    public void OnPointerExit(PointerEventData eventData) => Apply(false);

    private void Update()
    {
        if (!Input.GetMouseButton(0) && !Input.touchCount.Equals(0)) return;
        if (input == null) input = FindObjectOfType<DriveInputAggregator>();
    }

    private void Apply(bool pressed)
    {
        if (input == null) return;
        float value = pressed ? 1f : 0f;
        switch (inputType)
        {
            case InputType.Left: input.SetSteering(-value); break;
            case InputType.Right: input.SetSteering(value); break;
            case InputType.Throttle: input.SetThrottle(value); break;
            case InputType.Brake: input.SetBrake(value); break;
        }
    }
}
