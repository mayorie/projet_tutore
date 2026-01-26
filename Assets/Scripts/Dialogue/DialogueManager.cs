using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class DialogueManager : MonoBehaviour
{
    public TextAsset dialogueJSON;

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
    { 300, ("Bien", 400, "Mal", 500) }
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
        // LOGIQUE CENTRALE MODIFIABLE
        // Exemple simple pour l’instant :

        if (currentDialogue.ID == 300)
        {
            ShowChoices(300);
            return;
        }

        if (currentDialogue.ID == 1)
            LoadDialogueByID(2);
        else if (currentDialogue.ID == 2)
            LoadDialogueByID(3);
        else if (currentDialogue.ID == 3)
            LoadDialogueByID(4);
        else if (currentDialogue.ID == 4)
            LoadDialogueByID(5);
        else if (currentDialogue.ID == 5)
            LoadDialogueByID(6);
        else if (currentDialogue.ID == 6)
            LoadDialogueByID(7);
        else if (currentDialogue.ID == 7)
            LoadDialogueByID(8);
        else if (currentDialogue.ID == 8)
            LoadDialogueByID(9);
        else if (currentDialogue.ID == 9)
            LoadDialogueByID(10);
        else if (currentDialogue.ID == 10)
            LoadDialogueByID(11);
        else if (currentDialogue.ID == 11)
            LoadDialogueByID(12);
        else if (currentDialogue.ID == 12)
            LoadDialogueByID(13);
        else if (currentDialogue.ID == 13)
            LoadDialogueByID(14);
        else if (currentDialogue.ID == 14)
            LoadDialogueByID(15);
        else if (currentDialogue.ID == 15)
            LoadDialogueByID(16);
        else if (currentDialogue.ID == 16)
            LoadDialogueByID(17);
        else if (currentDialogue.ID == 17)
            LoadDialogueByID(18);
        else if (currentDialogue.ID == 18)
            LoadDialogueByID(19);
        else if (currentDialogue.ID == 19)
            LoadDialogueByID(20);
        else if (currentDialogue.ID == 20)
            LoadDialogueByID(21);
        else if (currentDialogue.ID == 21)
            LoadDialogueByID(22);
        else if (currentDialogue.ID == 22)
            LoadDialogueByID(23);
        else if (currentDialogue.ID == 23)
            LoadDialogueByID(24);
        else if (currentDialogue.ID == 24)
            LoadDialogueByID(25);
        else if (currentDialogue.ID == 25)
            LoadDialogueByID(26);
        else if (currentDialogue.ID == 26)
            LoadDialogueByID(27);
        else if (currentDialogue.ID == 27)
            LoadDialogueByID(28);
        else if (currentDialogue.ID == 28)
            LoadDialogueByID(29);
        else if (currentDialogue.ID == 29)
            LoadDialogueByID(30);
        else if (currentDialogue.ID == 30)
            LoadDialogueByID(31);
        else if (currentDialogue.ID == 31)
            LoadDialogueByID(32);
        else if (currentDialogue.ID == 32)
            LoadDialogueByID(33);
        else if (currentDialogue.ID == 33)
            LoadDialogueByID(34);
        else if (currentDialogue.ID == 34)
            LoadDialogueByID(35);
        else if (currentDialogue.ID == 35)
            LoadDialogueByID(36);
        else if (currentDialogue.ID == 36)
            LoadDialogueByID(37);
        else if (currentDialogue.ID == 37)
            LoadDialogueByID(38);
        else if (currentDialogue.ID == 38)
            LoadDialogueByID(39);
        else if (currentDialogue.ID == 39)
            LoadDialogueByID(40);
        else if (currentDialogue.ID == 40)
            LoadDialogueByID(41);
        else if (currentDialogue.ID == 41)
            LoadDialogueByID(42);
        else if (currentDialogue.ID == 42)
            LoadDialogueByID(43);
        else if (currentDialogue.ID == 43)
            LoadDialogueByID(44);
        else if (currentDialogue.ID == 44)
            LoadDialogueByID(45);
        else if (currentDialogue.ID == 45)
            LoadDialogueByID(46);
        else if (currentDialogue.ID == 46)
            LoadDialogueByID(47);
        else if (currentDialogue.ID == 47)
            LoadDialogueByID(48);
        else if (currentDialogue.ID == 48)
            LoadDialogueByID(49);
        else if (currentDialogue.ID == 49)
            LoadDialogueByID(50);
        else if (currentDialogue.ID == 50)
            LoadDialogueByID(51);
        else if (currentDialogue.ID == 51)
            LoadDialogueByID(52);
        else if (currentDialogue.ID == 52)
            LoadDialogueByID(53);
        else if (currentDialogue.ID == 53)
            LoadDialogueByID(54);
        else if (currentDialogue.ID == 54)
            LoadDialogueByID(55);
        else if (currentDialogue.ID == 55)
            LoadDialogueByID(56);
        else if (currentDialogue.ID == 56)
            LoadDialogueByID(57);
        else if (currentDialogue.ID == 57)
            LoadDialogueByID(58);
        else if (currentDialogue.ID == 58)
            LoadDialogueByID(59);
        else if (currentDialogue.ID == 59)
            LoadDialogueByID(60);
        else
            Debug.Log("Fin du dialogue");
    }
}
