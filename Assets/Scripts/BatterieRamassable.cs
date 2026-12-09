using UnityEngine;

public class BatterieRamassable : MonoBehaviour
{
    // Objet entier à faire disparaître (racine de Piece_Radio_01).
    // S'il est vide, seul cet objet est détruit.
    [SerializeField] private GameObject objetADetruire;

    private bool ramassee;

    private void OnTriggerEnter(Collider autre)
    {
        if (ramassee) return;

        // "autre" = ce qui entre dans le trigger : ici, le joueur.
        if (autre.GetComponentInParent<VieRobot3D>() == null) return;

        GestionJeu jeu = GestionJeu.Instance;
        if (jeu == null || jeu.PartieTerminee) return;

        ramassee = true;
        jeu.AjouterBatterie();

        Destroy(objetADetruire != null ? objetADetruire : gameObject);
    }
}