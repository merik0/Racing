using UnityEngine;

/// <summary>Trigger volume that reports a checkpoint or finish-line crossing.</summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(BoxCollider))]
public class RaceCheckpoint : MonoBehaviour
{
    [Min(0)] public int checkpointIndex;
    public bool finishLine;
    [SerializeField] private RaceProgress raceProgress;

    private void Reset()
    {
        BoxCollider trigger = GetComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(roadWidth: 14f, 4f, 5f);
    }

    private void Awake()
    {
        GetComponent<BoxCollider>().isTrigger = true;
        if (!raceProgress)
            raceProgress = Object.FindFirstObjectByType<RaceProgress>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!raceProgress || !other.GetComponentInParent<VehicleController>())
            return;

        raceProgress.RegisterCheckpoint(checkpointIndex, finishLine);
    }
}
