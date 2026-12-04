using UnityEngine;
using TMPro;

/// <summary>Lightweight HUD presenter with automatic vehicle binding.</summary>
public class RaceHUD : MonoBehaviour
{
    [SerializeField] private VehicleController vehicle;
    [SerializeField] private TMP_Text speedText;
    [SerializeField] private TMP_Text gearText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField, Range(1f, 10f)] private float refreshRate = 5f;
    [SerializeField] private string speedSuffix = "KM/H";

    private float nextRefresh;
    private int displayedGear = 1;
    private bool missingVehicleReported;

    private void Awake()
    {
        TryFindVehicle();
    }

    private void Update()
    {
        if (!vehicle)
            TryFindVehicle();

        float safeRefreshRate = Mathf.Max(1f, refreshRate);
        if (Time.unscaledTime < nextRefresh)
            return;

        nextRefresh = Time.unscaledTime + 1f / safeRefreshRate;

        if (vehicle && speedText)
            speedText.text = Mathf.RoundToInt(vehicle.SpeedKph).ToString("000") + "\n" + speedSuffix;

        if (gearText)
            gearText.text = displayedGear.ToString();

        if (statusText && !vehicle)
            statusText.text = "WAITING FOR VEHICLE";
        else if (statusText && vehicle && statusText.text == "WAITING FOR VEHICLE")
            statusText.text = "READY";
    }

    private void TryFindVehicle()
    {
        vehicle = Object.FindFirstObjectByType<VehicleController>();
        if (!vehicle && !missingVehicleReported)
        {
            missingVehicleReported = true;
            Debug.LogWarning("MRK Racing: RaceHUD is waiting for a VehicleController in the scene.", this);
        }
        else if (vehicle)
        {
            missingVehicleReported = false;
        }
    }

    public void SetGear(int gear)
    {
        displayedGear = Mathf.Clamp(gear, 1, 8);
    }

    public void SetStatus(string message)
    {
        if (statusText)
            statusText.text = message;
    }
}
