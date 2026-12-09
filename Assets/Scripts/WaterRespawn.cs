using UnityEngine;

public class WaterRespawn : MonoBehaviour
{
    // Utilisé si aucun checkpoint n'a encore été activé (ex. : ZoneReaparition).
    [SerializeField] private Transform pointParDefaut;

    // Vies retirées au contact de l'eau (0 = simple respawn).
    [SerializeField] private int dommages = 0;

    // Évite les téléportations multiples (plusieurs colliders sur le joueur).
    [SerializeField] private float delaiEntreRespawns = 0.5f;

    private float dernierRespawn = -999f;

    private void OnTriggerEnter(Collider other)
    {
        CharacterController controller =
            other.GetComponentInParent<CharacterController>();

        Rigidbody rb = other.attachedRigidbody;

        Transform joueur = controller != null
            ? controller.transform
            : rb != null ? rb.transform : other.transform;

        if (!joueur.CompareTag("Player"))
            return;

        if (Time.time - dernierRespawn < delaiEntreRespawns)
            return;

        // Dernier checkpoint activé, sinon le point par défaut.
        Transform destination = null;

        if (CheckpointManager.Instance != null)
            destination = CheckpointManager.Instance.GetCheckpoint();

        if (destination == null)
            destination = pointParDefaut;

        if (destination == null)
        {
            Debug.LogWarning("WaterRespawn : aucun checkpoint ni point par défaut !");
            return;
        }

        dernierRespawn = Time.time;

        if (dommages > 0 && GestionJeu.Instance != null)
        {
            for (int i = 0; i < dommages; i++)
                GestionJeu.Instance.PerdreVie();
        }

        if (controller != null)
            controller.enabled = false;

        if (rb != null && !rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.position = destination.position;
            rb.rotation = destination.rotation;
        }
        else
        {
            joueur.SetPositionAndRotation(
                destination.position, destination.rotation);
        }

        if (controller != null)
            controller.enabled = true;

        Debug.Log("Respawn : " + destination.name);
    }
}