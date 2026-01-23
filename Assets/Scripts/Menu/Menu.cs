using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; 
using System.IO;
using System.Globalization;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;

public class Menu : MonoBehaviour
{
    [Header("Configuration du menu")]
    [Tooltip("Laisser vide pour charger la scène suivante dans le build profil")]
    [SerializeField] 
    
    public string nomPremiereScene = "";

    public TMP_InputField nomJoueur; // nom du joueur pour la sauvegarde

    [Header("Différents Canvas")]
    public GameObject pseudoCanva;
    public GameObject menuPrincipalCanva;
    public GameObject sauvegardeCanva;
    public GameObject optionCanva; 

    [Header("Contenu pour les sauvegardes")]
    public GameObject PrefabBoutonSauvegarde;
    public Transform PlaceContent;

    void Start()
    {
        AfficherMenuPrincipal(); // Au lancement, pour etre sur le menu principal
    }

    public void AfficherMenuPrincipal()
    {
        menuPrincipalCanva.SetActive(true);
        pseudoCanva.SetActive(false);
        sauvegardeCanva.SetActive(false);
        optionCanva.SetActive(false);
    }

    public void NouvelleAventure() // lancer une nouvelle partie -> saisir le nom du joueur
    {
        pseudoCanva.SetActive(true);
        menuPrincipalCanva.SetActive(false);
        sauvegardeCanva.SetActive(false);
        optionCanva.SetActive(false);
    }

    public void Jouer() // apres avoir saisi le nom du joueur, on sauvegarde et on lance la partie 
    {
        string Nom = nomJoueur.text;

        if (!string.IsNullOrEmpty(Nom)) {
            EnregistrementDonnees save = new EnregistrementDonnees();
            save.NomJoueur = Nom;
            save.Niveau = 1;
            save.IdDialogue = 0; // ID du dialogue de départ

            string dossier = Path.Combine(Application.persistentDataPath, "Sauvegarde");
            string cheminComplet = Path.Combine(dossier, Nom + ".json");
            string json = JsonUtility.ToJson(save);

            // Créer le dossier s'il n'existe pas
            if (!Directory.Exists(dossier))
            {
                Directory.CreateDirectory(dossier);
            }

            // Sauvegarder le fichier JSON avec le nom du joueur 
            File.WriteAllText(cheminComplet, json);

            // Stocker le nom du joueur pour la sauvegarde
            PlayerPrefs.SetString("Joueur", Nom);
            PlayerPrefs.Save();

            // si pas de nom de scene renseigne
            if (nomPremiereScene == "")
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
            }
            else
            {
                SceneManager.LoadScene(nomPremiereScene);
            }
        }
        else
        {
            Debug.Log("saisir un nom");
        }
    }

    public void Sauvegarde()
    {

        pseudoCanva.SetActive(false);
        menuPrincipalCanva.SetActive(false);
        sauvegardeCanva.SetActive(true);
        optionCanva.SetActive(false);


        // Vider la liste avant de la remplir pour eviter les bugs
        foreach (Transform child in PlaceContent)
        {
            Destroy(child.gameObject);
        }

        // Récuperer tout les fichiers json du dossier Sauvegarde
        string chemin = Path.Combine(Application.persistentDataPath, "Sauvegarde");

        // Créer le dossier s'il n'existe pas pour éviter les erreurs
        if (!Directory.Exists(chemin))
        {
            Directory.CreateDirectory(chemin);
        }

        // Récupérer les fichiers .json dans un tableau
        string[] fichier = Directory.GetFiles(chemin, "*.json");

        foreach (string cheminFichier in fichier) // on parcourt chaque fichier pour créer les boutons
        {
            // Récupérer juste le nom du fichier
            string NomFichier = Path.GetFileNameWithoutExtension(cheminFichier);

            // Créer le bouton dans la liste
            GameObject NouveauBouton = Instantiate(PrefabBoutonSauvegarde, PlaceContent);

            // Changer le texte du bouton
            NouveauBouton.GetComponentInChildren<TextMeshProUGUI>().text = NomFichier;

            // Ajouter l'action de charger quand on clique
            NouveauBouton.GetComponent<Button>().onClick.AddListener(() => LoadGame(NomFichier));
        }
    }

    public void LoadGame(string saveName)
    {
        Debug.Log("Chargement de la partie : " + saveName);

        // Recupérer le chemin complet du fichier
        string dossier = Path.Combine(Application.persistentDataPath, "Sauvegarde");
        string cheminComplet = Path.Combine(dossier, saveName + ".json");

        if (File.Exists(cheminComplet))
        {
            
            string json = File.ReadAllText(cheminComplet); // Lire le contenu

            EnregistrementDonnees data = JsonUtility.FromJson<EnregistrementDonnees>(json); //Convertir le JSON en objet C#

            // Stocker le nom pour la suite
            PlayerPrefs.SetString("Joueur", data.NomJoueur);
            PlayerPrefs.Save();

            // Charger la scène en fonction du niveau

            // Si Niveau 1 correspond à l'Index 1 du Build Settings :
            SceneManager.LoadScene(data.Niveau);

            // charger la suite du dialogue
            DialogueStartData.startID = data.IdDialogue;

            // OU si tes scènes s'appellent "Niveau1", "Niveau2"
            // SceneManager.LoadScene("Niveau" + data.Niveau);
        }
        else
        {
            Debug.LogError("Fichier de sauvegarde introuvable : " + cheminComplet);
        }
    }

    public void Options()
    {
        pseudoCanva.SetActive(false);
        menuPrincipalCanva.SetActive(false);
        sauvegardeCanva.SetActive(false);
        optionCanva.SetActive(true);
    }

    // Quitter le jeu
    public void QuitterJeu()
    {
        Debug.Log("Vous avez cliquer sur quitter");
        Application.Quit();
    }
}
