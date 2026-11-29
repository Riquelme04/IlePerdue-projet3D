
using UnityEngine;

public class WaterRespawn : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        CharacterController controller =
            other.GetComponentInParent<CharacterController>();

        Rigidbody rb = other.attachedRigidbody;

        Transform player = controller != null
            ? controller.transform
            : rb != null ? rb.transform : other.transform;

        if (!player.CompareTag("Player"))
            return;

        if (CheckpointManager.Instance == null)
            return;

        // Recuperer le dernier checkpoint active
        Transform checkpoint =
            CheckpointManager.Instance.GetCheckpoint();

        if (checkpoint == null)
            return;

        if (controller != null)
            controller.enabled = false;

        if (rb != null && !rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        // Teleporter au dernier checkpoint
        player.SetPositionAndRotation(
            checkpoint.position,
            checkpoint.rotation
        );

        if (controller != null)
            controller.enabled = true;

        Debug.Log("Respawn : " + checkpoint.name);
    }
}
