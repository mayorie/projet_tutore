using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class DialogueManager : MonoBehaviour
{
    public TextAsset dialogueJSON;
    public MusicManager musicManager;
    public AudioClip musicFin;

    public TextMeshProUGUI nomText;
    public TextMeshProUGUI dialogueText;
    public Image portraitImage;
    public Image backgroundImage;

    private DialogueData data;
    private DialogueLine currentDialogue;

    [Header("Choices")]
    public GameObject choicePanel;          // le panel entier des choix
    public UnityEngine.UI.Button choiceButton1; // premier bouton
    public UnityEngine.UI.Button choiceButton2; // deuxième bouton
    public TMPro.TextMeshProUGUI choiceText1;   // texte du premier bouton
    public TMPro.TextMeshProUGUI choiceText2;   // texte du deuxième bouton

    Dictionary<int, (string, int, string, int)> dialogueChoices = new Dictionary<int, (string, int, string, int)>
{
    { 1000, ("Retrouver ce que j’ai perdu", 100, "Devenir plus fort", 110) },
    { 2000, ("Explorer le village", 200, "Répondre aux questions", 300) },
    { 3000, ("Humain", 310, "Remortel", 320) },
    { 4000, ("Élu", 330, "Profane", 340) },
    { 5000, ("Voix Dorée", 350, "Voix Argenté", 360) },
    { 6000, ("Oui", 400, "Non", 410) },
    { 7000, ("Profane", 430, "Remortel", 440) },
    { 8000, ("S'accepter", 1000, "Evoluer", 2000) }
};
    public int ObtenirIdDialogueActuel()
    {
        // Cette méthode retourne l'ID du dialogue actuel
        return currentDialogue != null ? currentDialogue.ID : -1;
    }
    void Start()
    {
        data = JsonUtility.FromJson<DialogueData>(dialogueJSON.text);
        LoadDialogueByID(DialogueStartData.startID);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            GoToNextDialogue();
        }
    }

    void LoadDialogueByID(int id)
    {
        musicManager.PlayMusic();
        foreach (DialogueLine d in data.dialogues)
        {
            if (d.ID == id)
            {
                currentDialogue = d;
                ShowDialogue();
                return;
            }
        }

        Debug.LogError("Dialogue ID introuvable: " + id);
    }

    void OnChoiceSelected(int nextID)
    {
        choicePanel.SetActive(false); // cacher le panel
        LoadDialogueByID(nextID);      // charger le dialogue correspondant
    }

    void ShowChoices(int dialogueID)
    {
        if (!dialogueChoices.ContainsKey(dialogueID))
            return;

        choicePanel.SetActive(true); // afficher

        var choices = dialogueChoices[dialogueID];

        choiceText1.text = choices.Item1; //bouton1
        choiceText2.text = choices.Item3; //bouton2

        choiceButton1.onClick.RemoveAllListeners();
        choiceButton1.onClick.AddListener(() => OnChoiceSelected(choices.Item2));

        choiceButton2.onClick.RemoveAllListeners();
        choiceButton2.onClick.AddListener(() => OnChoiceSelected(choices.Item4));
    }

    void ShowDialogue()
    {
        nomText.text = currentDialogue.Nom;
        dialogueText.text = currentDialogue.Texte;

        // PORTRAIT
        if (!string.IsNullOrEmpty(currentDialogue.Portrait))
        {
            portraitImage.sprite = Resources.Load<Sprite>("Portraits/" + currentDialogue.Portrait);
            portraitImage.gameObject.SetActive(true);
        }
        else
        {
            portraitImage.gameObject.SetActive(false);
        }

        // FOND
        if (!string.IsNullOrEmpty(currentDialogue.Fond))
        {
            backgroundImage.sprite = Resources.Load<Sprite>("Backgrounds/" + currentDialogue.Fond);
        }
    }


    void GoToNextDialogue()
    {
        int id = currentDialogue.ID;

        //EXCEPTIONS 
        if (id == 82) ShowChoices(1000);
        else if (id == 103 || id == 113) LoadDialogueByID(120);
        else if (id == 140) ShowChoices(2000);
        else if (id == 215 || id == 311 || id == 330 || id == 350) LoadDialogueByID(300);
        else if (id == 301) ShowChoices(3000);
        else if (id == 322) ShowChoices(4000);
        else if (id == 342) ShowChoices(5000);
        else if (id == 381) ShowChoices(6000);
        else if (id == 411) ShowChoices(7000);
        else if (id == 403 || id == 433 || id == 443) LoadDialogueByID(450);
        else if (id == 493) LoadDialogueByID(500);
        else if (id == 543) SceneManager.LoadScene("SampleScene");
        else if (id == 568) ShowChoices(8000);
        else if (id == 1159) LoadDialogueByID(1200);
        else if (id == 1150)
        {
            musicManager.ChangeMusic(musicFin);
            LoadDialogueByID(1151);
        }
        else if (id == 2100)
        {
            musicManager.ChangeMusic(musicFin);
            LoadDialogueByID(2101);
        }
        else if (id == 1030)
        {
            GameSettings.IsOneLegged = true;
            SceneManager.LoadScene("SceneArbre");
        }
        else if (id == 2025)
        {
            GameSettings.IsOneLegged = false;
            SceneManager.LoadScene("SceneArbre");
        }
        else if (id == 2130 || id == 1253)
        {
            musicManager.StopMusic();
            Application.Quit();

            // Pour que ça marche dans l'éditeur Unity
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }



        // LA LOGIQUE GÉNÉRIQUE 
        // Si l'ID n'est pas une exception ci-dessus, on passe simplement au suivant
        else
        {
            LoadDialogueByID(id + 1);
        }
    }
}