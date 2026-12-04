using TMPro;                       // Textes TextMeshPro.
using UnityEngine;                 // Composants et fonctionnalités Unity.
using UnityEngine.SceneManagement; // Chargement et rechargement des scènes.
using UnityEngine.UI;              // Composant Image de la barre de progression.

// Centralise les règles et l'état de la partie.
public class GestionJeu : MonoBehaviour
{
    // Instance unique accessible depuis les autres scripts :
    // GestionJeu.Instance.AjouterBatterie();
    public static GestionJeu Instance { get; private set; }

    [Header("Progression")]

    // Nombre de batteries nécessaires pour activer la sortie.
    [SerializeField] private int objectifBatteries = 3;

    // Nombre de vies au début de la partie.
    [SerializeField] private int viesInitiales = 3;

    [Header("Interface")]

    // Textes affichant la progression et les vies restantes.
    [SerializeField] private TMP_Text texteBatteries;
    [SerializeField] private TMP_Text texteVies;

    // Image dont le remplissage représente la progression.
    [SerializeField] private Image barreProgression;

    // Panneaux affichés à la fin de la partie.
    // ATTENTION : ce doivent être deux objets DIFFÉRENTS dans l'Inspector.
    [SerializeField] private GameObject panneauVictoire;
    [SerializeField] private GameObject panneauDefaite;

    [Header("Niveau")]

    // Porte activée lorsque l'objectif de batteries est atteint.
    [SerializeField] private GameObject porteSortie;

    // Script du joueur permettant de désactiver ses commandes.
    // [SerializeField] private MouvementRobot joueur;

    // Script responsable des effets sonores.
    // [SerializeField] private AudioJeu audioJeu;

    // Nombre de batteries actuellement collectées.
    private int batteriesCollectees;

    // Nombre de vies restantes.
    private int vies;

    // Empêche de modifier la partie après une victoire ou une défaite.
    private bool partieTerminee;

    // Propriété publique en lecture seule.
    public bool PartieTerminee => partieTerminee;

    // Retourne true si le nombre de batteries est suffisant.
    public bool ObjectifAtteint => batteriesCollectees >= objectifBatteries;

    // Script déclenchant l'effet visuel lorsque le joueur perd une vie.
    // [SerializeField] private EffetDegatsJoueur effetDegatsJoueur;

    // Appelée dans l'éditeur quand une valeur change dans l'Inspector.
    // AMÉLIORATION : avertit immédiatement si les deux panneaux sont
    // le même objet (c'était la cause du bug "victoire à la défaite").
    private void OnValidate()
    {
        if (panneauVictoire != null && panneauVictoire == panneauDefaite)
        {
            Debug.LogError(
                "GestionJeu : Panneau Victoire et Panneau Défaite " +
                "pointent vers le même objet ! Assigne Panneau_Defaite.",
                this);
        }
    }

    // Initialise l'instance avant Start.
    private void Awake()
    {
        // Si un autre gestionnaire existe déjà, détruit cet objet.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    // Initialise la partie.
    private void Start()
    {
        vies = viesInitiales;
        batteriesCollectees = 0;
        partieTerminee = false;

        if (panneauVictoire != null)
            panneauVictoire.SetActive(false);

        if (panneauDefaite != null)
            panneauDefaite.SetActive(false);

        if (porteSortie != null)
            porteSortie.SetActive(false);

        ActualiserInterface();
    }

    // Ajoute des batteries au compteur.
    public void AjouterBatterie(int valeur = 1)
    {
        if (partieTerminee)
            return;

        batteriesCollectees += valeur;
        GetComponent<AudioJeu>()?.JouerCollecte();
        ActualiserInterface();

        // AMÉLIORATION : un seul bloc au lieu de deux tests identiques
        // (la porte était activée deux fois).
        if (!ObjectifAtteint)
            return;

        if (porteSortie != null)
            porteSortie.SetActive(true);
        else
            DeclencherVictoire(); // Permet de tester la victoire sans porte.
    }

    // Retire une vie, par exemple après une collision avec un ennemi.
    public void PerdreVie()
    {
        // Ne retire plus de vies après la fin de la partie.
        if (partieTerminee)
            return;

        // Retire une vie sans descendre sous zéro.
        vies = Mathf.Max(vies - 1, 0);

        // Joue le son d'impact.
        // audioJeu?.JouerImpact();

        // Déclenche l'effet visuel si le composant est disponible.
        // if (effetDegatsJoueur != null)
        //     effetDegatsJoueur.DeclencherEffet();

        // Actualise notamment le texte des vies.
        ActualiserInterface();

        // Si aucune vie ne reste, termine la partie par une défaite.
        if (vies == 0)
            DeclencherDefaite();
    }

    // Peut être appelée lorsque le joueur atteint la sortie.
    public void DeclencherVictoire()
    {
        // Refuse la victoire si la partie est terminée
        // OU si l'objectif de batteries n'est pas atteint.
        if (partieTerminee || !ObjectifAtteint) return;

        partieTerminee = true;

        // AMÉLIORATION : vérification null pour éviter une exception.
        if (panneauVictoire != null)
            panneauVictoire.SetActive(true);

        // joueur.DesactiverCommandes();
        // audioJeu?.JouerVictoire();
    }

    // Termine la partie par une défaite.
    public void DeclencherDefaite()
    {
        // Évite de déclencher plusieurs fois la fin de partie.
        if (partieTerminee) return;

        partieTerminee = true;

        // Affiche UNIQUEMENT le panneau de défaite.
        // AMÉLIORATION : on cache explicitement la victoire par sécurité.
        if (panneauVictoire != null)
            panneauVictoire.SetActive(false);

        if (panneauDefaite != null)
            panneauDefaite.SetActive(true);

        // joueur.DesactiverCommandes();
        // audioJeu?.JouerDefaite();
    }

    // Méthode appelée par MinuterieJeu lorsque le temps atteint zéro.
    public void TempsEcoule() => DeclencherDefaite();

    // Synchronise les éléments de l'interface avec l'état du jeu.
    private void ActualiserInterface()
    {
        // AMÉLIORATION : null check ajouté (comme pour texteVies).
        if (texteBatteries != null)
            texteBatteries.text =
                $"Score : {batteriesCollectees}/{objectifBatteries}";

        if (texteVies != null)
            texteVies.text = $"Vies : {vies}";

        // Met à jour la barre uniquement si elle est assignée.
        if (barreProgression != null)
            barreProgression.fillAmount = objectifBatteries > 0
                ? (float)batteriesCollectees / objectifBatteries
                : 0f;
    }

    // Peut être associée au OnClick d'un bouton "Recommencer".
    public void RecommencerPartie()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}