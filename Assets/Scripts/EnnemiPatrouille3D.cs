using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(AudioSource))]
public class EnnemiPatrouille3D : MonoBehaviour
{
    private enum EtatEnnemi
    {
        Patrouille,
        Poursuite,
        Retour
    }

    [Header("Patrouille")]
    [SerializeField] private Transform[] pointsPatrouille;
    [SerializeField] private float vitessePatrouille = 2f;
    [SerializeField] private float distanceChangementPoint = 0.25f;

    [Header("Poursuite")]
    [SerializeField] private Transform joueur;
    [SerializeField] private float vitessePoursuite = 3.5f;
    [SerializeField] private float distanceDetection = 6f;
    [SerializeField] private float distanceAbandon = 9f;

    [Header("Rotation")]
    [SerializeField] private float vitesseRotation = 8f;

    [Header("Audio")]
    [SerializeField] private AudioClip sonPoursuite; // Ton extrait audio de 3 sec

    private Rigidbody corps;
    private Animator animator;
    private AudioSource audioSource;

    private EtatEnnemi etat = EtatEnnemi.Patrouille;
    private int indexPoint;

    public void Configurer(Transform cible, Transform[] points)
    {
        joueur = cible;
        pointsPatrouille = points;
    }

    private void Awake()
    {
        corps = GetComponent<Rigidbody>();
        corps.isKinematic = false;
        corps.interpolation = RigidbodyInterpolation.Interpolate;

        animator = GetComponentInChildren<Animator>();

        audioSource = GetComponent<AudioSource>();
        audioSource.clip = sonPoursuite;
        audioSource.loop = true;         // Joue en boucle tant qu'il est actif
        audioSource.playOnAwake = false; // Ne joue pas au lancement du jeu
        audioSource.spatialBlend = 1f;   // Son 3D selon la distance du joueur
    }

    private void FixedUpdate()
    {
        if (joueur == null ||
            pointsPatrouille == null ||
            pointsPatrouille.Length == 0)
        {
            return;
        }

        float distanceJoueur = Vector3.Distance(
            transform.position,
            joueur.position
        );

        if (distanceJoueur <= distanceDetection)
        {
            etat = EtatEnnemi.Poursuite;
        }
        else if (
            etat == EtatEnnemi.Poursuite &&
            distanceJoueur >= distanceAbandon
        )
        {
            etat = EtatEnnemi.Retour;
        }

        // Animation : Run en poursuite, Walk sinon
        if (animator != null)
        {
            animator.SetBool("EstEnPoursuite", etat == EtatEnnemi.Poursuite);
        }

        // Audio : joue en boucle uniquement pendant la poursuite
        if (audioSource != null && sonPoursuite != null)
        {
            if (etat == EtatEnnemi.Poursuite && !audioSource.isPlaying)
            {
                audioSource.Play();
            }
            else if (etat != EtatEnnemi.Poursuite && audioSource.isPlaying)
            {
                audioSource.Stop();
            }
        }

        if (etat == EtatEnnemi.Poursuite)
        {
            DeplacerVers(joueur.position, vitessePoursuite);
        }
        else
        {
            Patrouiller();
        }
    }

    private void Patrouiller()
    {
        Transform pointCible = pointsPatrouille[indexPoint];
        DeplacerVers(pointCible.position, vitessePatrouille);

        Vector3 ecartPoint = pointCible.position - transform.position;
        ecartPoint.y = 0f;
        float distancePoint = ecartPoint.magnitude;

        if (distancePoint > distanceChangementPoint)
        {
            return;
        }

        indexPoint = (indexPoint + 1) % pointsPatrouille.Length;
        etat = EtatEnnemi.Patrouille;
    }

    private void DeplacerVers(Vector3 destination, float vitesse)
    {
        Vector3 direction = destination - corps.position;
        direction.y = 0f;

        if (direction.sqrMagnitude <= 0.001f)
        {
            return;
        }

        Vector3 nouvellePosition =
            corps.position
            + direction.normalized
            * vitesse
            * Time.fixedDeltaTime;

        corps.MovePosition(nouvellePosition);

        Quaternion rotationCible = Quaternion.LookRotation(
            direction.normalized,
            Vector3.up
        );

        Quaternion nouvelleRotation = Quaternion.Slerp(
            corps.rotation,
            rotationCible,
            vitesseRotation * Time.fixedDeltaTime
        );

        corps.MoveRotation(nouvelleRotation);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, distanceDetection);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, distanceAbandon);
    }
}