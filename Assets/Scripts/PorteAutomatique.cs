
using UnityEngine;

public class PorteAutomatique : MonoBehaviour
{
    [Header("Configuration de la porte")]
    [SerializeField] private float hauteurOuverture = 4.2f;
    [SerializeField] private float vitesseOuverture = 1.5f;

    [Header("Voyants")]
    [SerializeField] private GameObject voyantRouge;
    [SerializeField] private GameObject voyantVert;

    [Header("Test dans Unity")]
    [SerializeField] private bool testOuverture = false;

    private Vector3 positionFermee;
    private Vector3 positionOuverte;
    private bool estOuverte = false;

    private void Start()
    {
        // Enregistrer les positions de la porte
        positionFermee = transform.localPosition;

        positionOuverte = positionFermee
            + Vector3.up * hauteurOuverture;

        // Etat initial des voyants
        if (voyantRouge != null)
            voyantRouge.SetActive(true);

        if (voyantVert != null)
            voyantVert.SetActive(false);
    }

    private void Update()
    {
        // Permet de tester sans collecter les pieces
        if (testOuverture)
        {
            OuvrirPorte();
        }

        // Deplacement progressif de la porte
        if (estOuverte)
        {
            transform.localPosition = Vector3.MoveTowards(
                transform.localPosition,
                positionOuverte,
                vitesseOuverture * Time.deltaTime
            );
        }
    }

    public void OuvrirPorte()
    {
        if (estOuverte)
            return;

        estOuverte = true;

        // Changer les voyants
        if (voyantRouge != null)
            voyantRouge.SetActive(false);

        if (voyantVert != null)
            voyantVert.SetActive(true);

        Debug.Log("Station radio deverrouillee !");
    }

    public void VerifierPieces(int nombrePieces)
    {
        if (nombrePieces >= 3)
        {
            OuvrirPorte();
        }
    }
}
