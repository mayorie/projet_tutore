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
        //Récupérer le nom du joueur stocké lors du chargement ou de la création
        string nomDuJoueur = PlayerPrefs.GetString("Joueur", "JoueurInconnu");

        //Créer l'objet de données avec les infos actuelles
        EnregistrementDonnees save = new EnregistrementDonnees();
        save.NomJoueur = nomDuJoueur;
        save.Niveau = SceneManager.GetActiveScene().buildIndex; // Sauvegarde l'index de la scène actuelle

        // sauvegarder l'ID du dialogue actuel si nécessaire

        DialogueManager dialogueInstance = FindObjectOfType<DialogueManager>();
        if (dialogueInstance != null)
        {
            save.IdDialogue = dialogueInstance.ObtenirIdDialogueActuel();
        }
        else
        {
            save.IdDialogue = 0; // ou une valeur par défaut appropriée
        }

        //Récupérer le chemin du fichier
        string dossier = Path.Combine(Application.persistentDataPath, "Sauvegarde");
        string cheminComplet = Path.Combine(dossier, nomDuJoueur + ".json");

        //Convertir en JSON et écrire le fichier
        string json = JsonUtility.ToJson(save);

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