using UnityEngine;
using UnityEngine.SceneManagement;

// À placer sur un objet vide "Gestionnaire_Menu" dans la scène MenuPrincipal.
// Les boutons appellent les méthodes publiques via leur événement OnClick().
public class MenuPrincipal : MonoBehaviour
{
    [Header("Scènes")]
    [Tooltip("Nom exact de la scène de jeu (doit être dans Build Profiles > Scene List).")]
    [SerializeField] private string sceneJeu = "IslandScene";

    [Header("Panneaux (optionnels)")]
    [SerializeField] private GameObject panneauPrincipal;
    [SerializeField] private GameObject panneauCommandes;

    private void Start()
    {
        // Si on revient d'une partie en pause (Victoire/Défaite), le temps
        // et le curseur doivent être remis en état normal.
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        AfficherPrincipal();
    }

    public void Jouer()
    {
        // Message clair au lieu d'un échec silencieux si la scène
        // n'est pas dans la liste des scènes du build.
        if (!Application.CanStreamedLevelBeLoaded(sceneJeu))
        {
            Debug.LogError($"MenuPrincipal : la scène '{sceneJeu}' est introuvable. " +
                           "Ajoute-la dans Build Profiles > Scene List et vérifie l'orthographe.");
            return;
        }

        SceneManager.LoadScene(sceneJeu);
    }

    public void OuvrirCommandes()
    {
        if (panneauPrincipal != null) panneauPrincipal.SetActive(false);
        if (panneauCommandes != null) panneauCommandes.SetActive(true);
    }

    public void AfficherPrincipal()
    {
        if (panneauCommandes != null) panneauCommandes.SetActive(false);
        if (panneauPrincipal != null) panneauPrincipal.SetActive(true);
    }

    public void Quitter()
    {
#if UNITY_EDITOR
        // Application.Quit() ne fait rien dans l'éditeur : on arrête le mode Play.
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
