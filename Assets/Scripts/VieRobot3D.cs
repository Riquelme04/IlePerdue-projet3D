using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class VieRobot3D : MonoBehaviour
{
    // Point de réapparition par défaut.
    [SerializeField] private Transform pointReapparition;

    // Durée pendant laquelle le robot ne peut plus subir de dégâts.
    [SerializeField] private float dureeInvincibilite = 1.5f;

    private Rigidbody corps;
    private bool invincible;

    private void Awake()
    {
        corps = GetComponent<Rigidbody>();
    }

    // pointOverride : point imposé par la source des dégâts (ex. : sable
    // mouvant). S'il est null, on utilise le point par défaut.
    public void SubirDegats(int dommages, Transform pointOverride = null)
    {
        if (invincible) return;

        if (GestionJeu.Instance == null)
        {
            Debug.LogError("Aucun GestionJeu dans la scène !");
            return;
        }

        if (GestionJeu.Instance.PartieTerminee) return;

        for (int i = 0; i < dommages; i++)
            GestionJeu.Instance.PerdreVie();

        // Dernière vie perdue : on bloque les commandes du robot.
        if (GestionJeu.Instance.PartieTerminee)
        {
            ControleurPersonnageAnime3D controleur =
                GetComponent<ControleurPersonnageAnime3D>();

            if (controleur != null)
                controleur.enabled = false;

            return;
        }

        Transform destination =
            pointOverride != null ? pointOverride : pointReapparition;

        if (destination != null)
            Reapparaitre(destination);

        StartCoroutine(InvincibiliteTemporaire());
    }

    private void Reapparaitre(Transform destination)
    {
        corps.position = destination.position;
        corps.linearVelocity = Vector3.zero;
        corps.angularVelocity = Vector3.zero;
    }

    private IEnumerator InvincibiliteTemporaire()
    {
        invincible = true;
        yield return new WaitForSeconds(dureeInvincibilite);
        invincible = false;
    }
}