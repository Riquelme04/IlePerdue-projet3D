
using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance { get; private set; }

    [Header("Point de depart initial")]
    [SerializeField] private Transform spawnPoint;

    private Transform checkpointActuel;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Au debut, le joueur reapparait au point initial
        checkpointActuel = spawnPoint;
    }

    public void SetCheckpoint(Transform nouveauCheckpoint)
    {
        if (nouveauCheckpoint == null)
            return;

        checkpointActuel = nouveauCheckpoint;

        Debug.Log("Checkpoint active : " 
            + nouveauCheckpoint.name);
    }

    public Transform GetCheckpoint()
    {
        return checkpointActuel;
    }
}
