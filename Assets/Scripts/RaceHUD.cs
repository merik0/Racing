using UnityEngine;
using TMPro;

/// <summary>
/// Lightweight HUD presenter. Assign the TMP fields in the Inspector.
/// </summary>
public class RaceHUD : MonoBehaviour
{
    [SerializeField] VehicleController vehicle;
    [SerializeField] TMP_Text speedText;
    [SerializeField] TMP_Text gearText;
    [SerializeField] TMP_Text statusText;
    [SerializeField, Range(1f, 10f)] float refreshRate = 5f;
    [SerializeField] string speedSuffix = "KM/H";

    float nextRefresh;
    int displayedGear = 1;

    void Update()
    {
        if (Time.unscaledTime < nextRefresh) return;
        nextRefresh = Time.unscaledTime + 1f / refreshRate;
        if (vehicle != null && speedText != null)
            speedText.text = Mathf.RoundToInt(vehicle.SpeedKph).ToString("000") + "\n" + speedSuffix;
        if (gearText != null) gearText.text = displayedGear.ToString();
        if (statusText != null && vehicle == null) statusText.text = "VEHICLE NOT ASSIGNED";
    }

    public void SetGear(int gear) { displayedGear = Mathf.Clamp(gear, 1, 8); }
    public void SetStatus(string message) { if (statusText != null) statusText.text = message; }
}