using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Animator))]
public class ControleurPersonnageAnime3D : MonoBehaviour
{
    [Header("Déplacement")]
    [SerializeField] private float vitesseMarche = 2.5f;
    [SerializeField] private float vitesseCourse = 5f;
    [SerializeField] private float vitesseRotation = 10f;

    // Convertir le nom du paramètre en identifiant une seule fois
    // est plus rapide que d'utiliser le texte "Vitesse" à chaque frame.
    private static readonly int HashVitesse = Animator.StringToHash("Vitesse");

    private Rigidbody corps;
    private Animator animator;
    private Vector3 direction;
    private bool court;
    private float vitesseAnimation;

    private void Awake()
    {
        corps = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();

        // Le script pilote déjà le déplacement : l'animation ne doit pas
        // déplacer le personnage en plus (cause fréquente de saccades
        // avec les animations Mixamo).
        animator.applyRootMotion = false;

        corps.interpolation = RigidbodyInterpolation.Interpolate;

        // Évite de traverser les colliders fins (ex. : la porte) à grande vitesse.
        corps.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        corps.constraints =
            RigidbodyConstraints.FreezeRotationX |
            RigidbodyConstraints.FreezeRotationZ;
    }

    private void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        direction = new Vector3(horizontal, 0f, vertical).normalized;

        // Lu une seule fois ici, réutilisé dans FixedUpdate.
        court = Input.GetKey(KeyCode.LeftShift);

        if (direction.sqrMagnitude <= 0.01f)
            vitesseAnimation = 0f;
        else
            vitesseAnimation = court ? 1f : 0.5f;

        animator.SetFloat(
            HashVitesse,
            vitesseAnimation,
            0.1f,
            Time.deltaTime
        );
    }

    private void FixedUpdate()
    {
        Vector3 vitesseActuelle = corps.linearVelocity;

        if (direction.sqrMagnitude <= 0.01f)
        {
            // Arrêt net à l'horizontale ; la gravité (axe Y) continue d'agir.
            corps.linearVelocity = new Vector3(0f, vitesseActuelle.y, 0f);
            return;
        }

        float vitesse = court ? vitesseCourse : vitesseMarche;
        Vector3 vitesseCible = direction * vitesse;

        // On applique une vitesse au lieu de téléporter avec MovePosition :
        // le moteur physique gère mieux les pentes du terrain et les
        // collisions, et la gravité n'est plus écrasée à chaque pas.
        corps.linearVelocity = new Vector3(
            vitesseCible.x,
            vitesseActuelle.y,
            vitesseCible.z
        );

        Quaternion rotationCible =
            Quaternion.LookRotation(direction, Vector3.up);

        Quaternion nouvelleRotation =
            Quaternion.Slerp(
                corps.rotation,
                rotationCible,
                vitesseRotation * Time.fixedDeltaTime
            );

        corps.MoveRotation(nouvelleRotation);
    }

    // GestionJeu désactive ce script à la fin de la partie : on arrête
    // alors le personnage et son animation au lieu de le laisser glisser.
    private void OnDisable()
    {
        if (corps != null)
        {
            Vector3 v = corps.linearVelocity;
            corps.linearVelocity = new Vector3(0f, v.y, 0f);
        }

        if (animator != null)
            animator.SetFloat(HashVitesse, 0f);
    }

}