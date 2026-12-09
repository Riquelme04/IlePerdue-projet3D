using UnityEngine;

public class ZoneVictoire : MonoBehaviour
{
    private void OnTriggerStay(Collider autre)
    {
        // Seul le robot (avec VieRobot3D) déclenche la victoire.
        if (autre.GetComponentInParent<VieRobot3D>() == null) return;

        if (GestionJeu.Instance == null) return;

        // Refusée automatiquement si les 3 pièces ne sont pas collectées.
        GestionJeu.Instance.DeclencherVictoire();
    }
}