using UnityEngine;

// Zone dangereuse en 3D : retire des vies au joueur
// et le téléporte au point de réapparition.
public class ZoneDangereuse3D : MonoBehaviour
{
    // Point où le joueur réapparaît (peut rester vide :
    // VieRobot3D utilisera alors son propre point par défaut).
    [SerializeField] private Transform pointReapparition;

    // Nombre de vies retirées à chaque passage.
    [SerializeField] private int dommages = 1;

    // Permet de définir le point de réapparition par programmation.
    public void Configurer(Transform point)
    {
        pointReapparition = point;
    }

    // Appelée à chaque frame physique tant qu'un Collider est dans la zone.
    private void OnTriggerStay(Collider autre)
    {
        // Cherche VieRobot3D sur l'objet ou ses parents :
        // fonctionne même si le collider est sur un enfant du robot.
        VieRobot3D vie = autre.GetComponentInParent<VieRobot3D>();

        if (vie == null)
            return;

        // VieRobot3D s'occupe de tout : vie retirée dans GestionJeu,
        // invincibilité, téléportation (vitesses remises à zéro)
        // et défaite si c'était la dernière vie.
        vie.SubirDegats(dommages, pointReapparition);
    }
}