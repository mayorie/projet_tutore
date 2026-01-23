using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class DialogueManager : MonoBehaviour
{
    public TextAsset dialogueJSON;

    public TextMeshProUGUI nomText;
    public TextMeshProUGUI dialogueText;
    public Image portraitImage;
    public Image backgroundImage;

    private DialogueData data;
    public DialogueLine currentDialogue;

    [Header("Choices")]
    public GameObject choicePanel;          // le panel entier des choix
    public UnityEngine.UI.Button choiceButton1; // premier bouton
    public UnityEngine.UI.Button choiceButton2; // deuxième bouton
    public TMPro.TextMeshProUGUI choiceText1;   // texte du premier bouton
    public TMPro.TextMeshProUGUI choiceText2;   // texte du deuxième bouton

    Dictionary<int, (string, int, string, int)> dialogueChoices = new Dictionary<int, (string, int, string, int)>
{
    { 3, ("Bien", 4, "Mal", 5) }
};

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

    public void LoadDialogueByID(int id)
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

        if (currentDialogue.ID == 3)
        {
            ShowChoices(3);
            return;
        }

        if (currentDialogue.ID == 1)
            LoadDialogueByID(2);
        else if (currentDialogue.ID == 2)
            LoadDialogueByID(3);
        else
            Debug.Log("Fin du dialogue");
    }
}
