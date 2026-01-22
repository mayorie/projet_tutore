using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO; 

public class PauseMenu : MonoBehaviour
{
    public static bool jeuEstEnPause = false;

    [Header("UI Element")]
    public GameObject menuPause; // Le Canvas du menu de pause

    void Start()
    {
        Reprendre();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            Debug.Log("Touche P pressée et état pause : " + jeuEstEnPause);

            if (jeuEstEnPause)
            {
                Reprendre();
            }
            else
            {
                MettreEnPause();
            }
        }
    }

    public void Reprendre()
    {
        menuPause.SetActive(false);
        jeuEstEnPause = false;
    }

    void MettreEnPause()
    {
        menuPause.SetActive(true);
        jeuEstEnPause = true;
    }

    public void SauvegarderPartie()
    {
        // 1. Récupérer le nom du joueur stocké lors du chargement ou de la création
        string nomDuJoueur = PlayerPrefs.GetString("Joueur", "JoueurInconnu");

        // 2. Créer l'objet de données avec les infos actuelles
        EnregistrementDonnees save = new EnregistrementDonnees();
        save.NomJoueur = nomDuJoueur;
        save.Niveau = SceneManager.GetActiveScene().buildIndex; // Sauvegarde l'index de la scène actuelle

        // 3. Préparer le chemin du fichier (identique à Menu.cs)
        string dossier = Path.Combine(Application.persistentDataPath, "Sauvegarde");
        string cheminComplet = Path.Combine(dossier, nomDuJoueur + ".json");

        // 4. Convertir en JSON et écrire le fichier
        string json = JsonUtility.ToJson(save);

        if (!Directory.Exists(dossier))
        {
            Directory.CreateDirectory(dossier);
        }

        File.WriteAllText(cheminComplet, json);

        Debug.Log("Partie sauvegardée pour " + nomDuJoueur + " au niveau " + save.Niveau);
    }

    public void ChargerMenu()
    {
        SceneManager.LoadScene("Menu"); 
    }

    public void QuitterJeu()
    {
        Debug.Log("Fermeture du jeu...");
        Application.Quit();
    }
}