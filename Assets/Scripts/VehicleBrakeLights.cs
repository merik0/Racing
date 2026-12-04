using UnityEngine;

/// <summary>Brightens the rear lamps while the driver is pressing the brake.</summary>
[DisallowMultipleComponent]
public class VehicleBrakeLights : MonoBehaviour
{
    private VehicleController vehicle;
    private Renderer[] rearLamps;
    private MaterialPropertyBlock properties;
    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
    private float refreshAt;

    private void Awake()
    {
        vehicle = GetComponent<VehicleController>();
        properties = new MaterialPropertyBlock();
        Renderer[] allRenderers = GetComponentsInChildren<Renderer>(true);
        var matches = new System.Collections.Generic.List<Renderer>();
        foreach (Renderer candidate in allRenderers)
        {
            if (candidate && candidate.name.Contains("Tail Lamp"))
                matches.Add(candidate);
        }
        rearLamps = matches.ToArray();
        ApplyBrakeGlow(false);
    }

    private void Update()
    {
        if (Time.unscaledTime < refreshAt)
            return;
        refreshAt = Time.unscaledTime + 0.04f;
        ApplyBrakeGlow(vehicle && vehicle.BrakeInput > 0.05f);
    }

    private void ApplyBrakeGlow(bool braking)
    {
        if (rearLamps == null)
            return;

        Color glow = braking ? new Color(3.5f, 0.025f, 0.015f) : new Color(0.35f, 0.008f, 0.004f);
        foreach (Renderer lamp in rearLamps)
        {
            if (!lamp)
                continue;
            lamp.GetPropertyBlock(properties);
            properties.SetColor(EmissionColorId, glow);
            lamp.SetPropertyBlock(properties);
        }
    }
}
