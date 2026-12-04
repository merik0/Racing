using UnityEngine;

/// <summary>Creates a lightweight synthesized engine loop so the starter car has audio without external assets.</summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(AudioSource))]
public class VehicleEngineAudio : MonoBehaviour
{
    private static AudioClip sharedEngineClip;
    private AudioSource engineSource;
    private VehicleController vehicle;
    private DriveInputAggregator input;

    private void Awake()
    {
        vehicle = GetComponent<VehicleController>();
        input = GetComponent<DriveInputAggregator>();
        engineSource = GetComponent<AudioSource>();
        engineSource.clip = GetEngineClip();
        engineSource.loop = true;
        engineSource.playOnAwake = false;
        engineSource.spatialBlend = 0.82f;
        engineSource.minDistance = 4f;
        engineSource.maxDistance = 38f;
        engineSource.rolloffMode = AudioRolloffMode.Linear;
        engineSource.volume = 0.22f;
        engineSource.dopplerLevel = 0.15f;
        engineSource.Play();
    }

    private void Update()
    {
        if (!engineSource)
            return;

        // Pausing the race should also pause the synthesized engine loop.
        // Use unscaled playback state so the sound resumes cleanly afterwards.
        if (Time.timeScale <= 0f)
        {
            if (engineSource.isPlaying)
                engineSource.Pause();
            return;
        }

        if (!engineSource.isPlaying)
            engineSource.UnPause();

        if (!vehicle)
            return;

        float speed = Mathf.Clamp01(vehicle.SpeedKph / Mathf.Max(1f, vehicle.maxSpeedKph));
        float throttle = input ? input.ThrottleInput : 0f;
        float targetPitch = Mathf.Lerp(0.78f, 1.55f, speed);
        targetPitch += throttle * 0.12f;
        engineSource.pitch = Mathf.Lerp(engineSource.pitch, targetPitch,
            1f - Mathf.Exp(-4f * Time.deltaTime));
        engineSource.volume = Mathf.Lerp(0.14f, 0.28f, speed);
    }

    private static AudioClip GetEngineClip()
    {
        if (sharedEngineClip)
            return sharedEngineClip;

        const int sampleRate = 22050;
        const int sampleCount = sampleRate;
        float[] samples = new float[sampleCount];
        for (int i = 0; i < sampleCount; i++)
        {
            float phase = 2f * Mathf.PI * 92f * i / sampleRate;
            float sound = Mathf.Sin(phase) * 0.52f
                + Mathf.Sin(phase * 2f) * 0.24f
                + Mathf.Sin(phase * 3f) * 0.12f
                + Mathf.Sin(phase * 4f) * 0.06f;
            samples[i] = sound * 0.42f;
        }

        sharedEngineClip = AudioClip.Create("MRK Synth Engine Loop", sampleCount, 1, sampleRate, false);
        sharedEngineClip.SetData(samples, 0);
        return sharedEngineClip;
    }
}
