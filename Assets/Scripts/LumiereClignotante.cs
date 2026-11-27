
using UnityEngine;

public class LumiereClignotante : MonoBehaviour
{
    [SerializeField] private float intervalle = 0.8f;

    private Light lumiere;
    private Renderer balise;
    private float compteur;
    private bool allumee = true;

    private void Start()
    {
        lumiere = GetComponentInChildren<Light>();
        balise = GetComponent<Renderer>();
    }

    private void Update()
    {
        // Compter le temps écoulé
        compteur += Time.deltaTime;

        if (compteur >= intervalle)
        {
            // Inverser l'état de la lumière
            allumee = !allumee;

            if (lumiere != null)
                lumiere.enabled = allumee;

            if (balise != null)
                balise.enabled = allumee;

            compteur = 0f;
        }
    }
}
