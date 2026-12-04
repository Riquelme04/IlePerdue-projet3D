using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Animator))]
public class ControleurPersonnageAnime3D : MonoBehaviour
{
    [Header("Déplacement")]
    [SerializeField] private float vitesseMarche = 2.5f;
    [SerializeField] private float vitesseCourse = 5f;
    [SerializeField] private float vitesseRotation = 10f;

    private Rigidbody corps;
    private Animator animator;
    private Vector3 direction;
    private float vitesseAnimation;

    private void Awake()
    {
        corps = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();

        corps.interpolation = RigidbodyInterpolation.Interpolate;
        corps.constraints =
            RigidbodyConstraints.FreezeRotationX |
            RigidbodyConstraints.FreezeRotationZ;
    }

    private void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        direction = new Vector3(horizontal, 0f, vertical).normalized;

        bool court = Input.GetKey(KeyCode.LeftShift);

        if (direction.sqrMagnitude <= 0.01f)
            vitesseAnimation = 0f;
        else
            vitesseAnimation = court ? 1f : 0.5f;

        animator.SetFloat(
            "Vitesse",
            vitesseAnimation,
            0.1f,
            Time.deltaTime
        );
    }

    private void FixedUpdate()
    {
        if (direction.sqrMagnitude <= 0.01f)
            return;

        bool court = Input.GetKey(KeyCode.LeftShift);
        float vitesse = court ? vitesseCourse : vitesseMarche;

        Vector3 nouvellePosition =
            corps.position +
            direction * vitesse * Time.fixedDeltaTime;

        corps.MovePosition(nouvellePosition);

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
}
