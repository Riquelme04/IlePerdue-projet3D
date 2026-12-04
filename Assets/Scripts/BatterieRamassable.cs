using UnityEngine;

public class BatterieRamassable : MonoBehaviour
{
    // Objet entier à faire disparaître (ex. : Piece_Radio_01 avec antenne,
    // voyant, etc.). S'il est vide, seul cet objet est détruit.
    [SerializeField] private GameObject objetADetruire;

    private bool ramassee;

    private void OnTriggerEnter(Collider autre)
    {
        if (ramassee) return;

        // "autre" = ce qui entre dans le trigger : ici, le joueur.
        // On cherche VieRobot3D sur l'objet ou ses parents, ce qui marche
        // même si le collider est sur un enfant du robot.
        if (autre.GetComponentInParent<VieRobot3D>() == null) return;

        GestionJeu jeu = GestionJeu.Instance;
        if (jeu == null || jeu.PartieTerminee) return;

        ramassee = true; // évite de compter la batterie deux fois
        jeu.AjouterBatterie();

        Destroy(objetADetruire != null ? objetADetruire : gameObject);
    }
}