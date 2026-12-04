using UnityEngine;
using TMPro;

/// <summary>Tracks ordered checkpoints, completed laps and elapsed race time.</summary>
public class RaceProgress : MonoBehaviour
{
    [Min(1)] public int totalLaps = 3;
    [SerializeField] private TMP_Text raceStatusText;

    private int nextCheckpoint;
    private int completedLaps;
    private float raceTime;
    private bool raceFinished;
    private bool raceStarted;

    public int CompletedLaps => completedLaps;
    public int TotalLaps => totalLaps;
    public float RaceTime => raceTime;
    public bool RaceFinished => raceFinished;
    public int CurrentLap => Mathf.Min(completedLaps + 1, Mathf.Max(1, totalLaps));
    public int NextCheckpointIndex => nextCheckpoint;
    public string StatusMessage => statusMessage;

    private string statusMessage = "RACE READY";

    private void Update()
    {
        if (!raceFinished && !raceStarted && Object.FindFirstObjectByType<VehicleController>())
            raceStarted = true;

        if (raceStarted && !raceFinished)
            raceTime += Time.deltaTime;
    }

    public void RegisterCheckpoint(int checkpointIndex, bool finishLine)
    {
        if (raceFinished)
            return;

        if (!raceStarted)
            return;

        if (!finishLine)
        {
            if (checkpointIndex != nextCheckpoint)
                return;

            nextCheckpoint++;
            SetStatus("CHECKPOINT " + nextCheckpoint + "/3");
            return;
        }

        if (nextCheckpoint < 3)
            return;

        completedLaps++;
        nextCheckpoint = 0;

        if (completedLaps >= Mathf.Max(1, totalLaps))
        {
            raceFinished = true;
            SetStatus("FINISH!  " + FormatTime(raceTime));
            Debug.Log("MRK Racing: Race completed in " + FormatTime(raceTime));
        }
        else
        {
            SetStatus("LAP " + completedLaps + "/" + totalLaps);
        }
    }

    private void SetStatus(string message)
    {
        statusMessage = message;
        if (raceStatusText)
            raceStatusText.text = message;

        Debug.Log("MRK Racing: " + message);
    }

    private string FormatTime(float seconds)
    {
        int minutes = Mathf.FloorToInt(seconds / 60f);
        float remaining = seconds - minutes * 60f;
        return minutes.ToString("00") + ":" + remaining.ToString("00.00");
    }
}
