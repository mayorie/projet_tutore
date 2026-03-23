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
    { 1000, ("Retrouver ce que j’ai perdu", 100, "Devenir plus fort", 110) },
    { 2000, ("Explorer le village", 200, "Répondre aux questions", 300) },
    { 3000, ("Humain", 310, "Remortel", 320) },
    { 4000, ("Élu", 330, "Profane", 340) },
    { 5000, ("Voix Dorée", 350, "Voix Argenté", 360) }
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
        else if (currentDialogue.ID == 60)
            LoadDialogueByID(61);
        else if (currentDialogue.ID == 61)
            LoadDialogueByID(62);
        else if (currentDialogue.ID == 62)
            LoadDialogueByID(63);
        else if (currentDialogue.ID == 63)
            LoadDialogueByID(64);
        else if (currentDialogue.ID == 64)
            LoadDialogueByID(65);
        else if (currentDialogue.ID == 65)
            LoadDialogueByID(66);
        else if (currentDialogue.ID == 66)
            LoadDialogueByID(67);
        else if (currentDialogue.ID == 67)
            LoadDialogueByID(68);
        else if (currentDialogue.ID == 68)
            LoadDialogueByID(69);
        else if (currentDialogue.ID == 69)
            LoadDialogueByID(70);
        else if (currentDialogue.ID == 70)
            LoadDialogueByID(71);
        else if (currentDialogue.ID == 71)
            LoadDialogueByID(72);
        else if (currentDialogue.ID == 72)
            LoadDialogueByID(73);
        else if (currentDialogue.ID == 73)
            LoadDialogueByID(74);
        else if (currentDialogue.ID == 74)
            LoadDialogueByID(75);
        else if (currentDialogue.ID == 75)
            LoadDialogueByID(76);
        else if (currentDialogue.ID == 76)
            LoadDialogueByID(77);
        else if (currentDialogue.ID == 77)
            LoadDialogueByID(78);
        else if (currentDialogue.ID == 78)
            LoadDialogueByID(79);
        else if (currentDialogue.ID == 79)
            LoadDialogueByID(80);
        else if (currentDialogue.ID == 80)
            LoadDialogueByID(81);
        else if (currentDialogue.ID == 81)
            LoadDialogueByID(82);
        else if (currentDialogue.ID == 82)
            ShowChoices(1000);
        else if (currentDialogue.ID == 100)
            LoadDialogueByID(101);
        else if (currentDialogue.ID == 101)
            LoadDialogueByID(102);
        else if (currentDialogue.ID == 102)
            LoadDialogueByID(103);
        else if (currentDialogue.ID == 103)
            LoadDialogueByID(120);
        else if (currentDialogue.ID == 110)
            LoadDialogueByID(111);
        else if (currentDialogue.ID == 111)
            LoadDialogueByID(112);
        else if (currentDialogue.ID == 112)
            LoadDialogueByID(113);
        else if (currentDialogue.ID == 113)
            LoadDialogueByID(120);
        else if (currentDialogue.ID == 120)
            LoadDialogueByID(121);
        else if (currentDialogue.ID == 121)
            LoadDialogueByID(122);
        else if (currentDialogue.ID == 122)
            LoadDialogueByID(123);
        else if (currentDialogue.ID == 123)
            LoadDialogueByID(124);
        else if (currentDialogue.ID == 124)
            LoadDialogueByID(125);
        else if (currentDialogue.ID == 125)
            LoadDialogueByID(126);
        else if (currentDialogue.ID == 126)
            LoadDialogueByID(127);
        else if (currentDialogue.ID == 127)
            LoadDialogueByID(128);
        else if (currentDialogue.ID == 128)
            LoadDialogueByID(129);
        else if (currentDialogue.ID == 129)
            LoadDialogueByID(130);
        else if (currentDialogue.ID == 130)
            LoadDialogueByID(131);
        else if (currentDialogue.ID == 131)
            LoadDialogueByID(132);
        else if (currentDialogue.ID == 132)
            LoadDialogueByID(133);
        // =======================
        // ARRIVÉE DU GARDIEN
        // =======================
        else if (currentDialogue.ID == 133)
            LoadDialogueByID(134);
        else if (currentDialogue.ID == 134)
            LoadDialogueByID(135);
        else if (currentDialogue.ID == 135)
            LoadDialogueByID(136);
        else if (currentDialogue.ID == 136)
            LoadDialogueByID(137);
        else if (currentDialogue.ID == 137)
            LoadDialogueByID(138);
        else if (currentDialogue.ID == 138)
            LoadDialogueByID(139);
        else if (currentDialogue.ID == 139)
            LoadDialogueByID(140);
        else if (currentDialogue.ID == 140)
            ShowChoices(2000);

        // =======================
        // EXPLORATION
        // =======================
        else if (currentDialogue.ID == 200)
            LoadDialogueByID(201);
        else if (currentDialogue.ID == 201)
            LoadDialogueByID(202);
        else if (currentDialogue.ID == 202)
            LoadDialogueByID(203);
        else if (currentDialogue.ID == 203)
            LoadDialogueByID(204);
        else if (currentDialogue.ID == 204)
            LoadDialogueByID(205);
        else if (currentDialogue.ID == 205)
            LoadDialogueByID(206);
        else if (currentDialogue.ID == 206)
            LoadDialogueByID(207);
        else if (currentDialogue.ID == 207)
            LoadDialogueByID(208);
        else if (currentDialogue.ID == 208)
            LoadDialogueByID(209);
        else if (currentDialogue.ID == 209)
            LoadDialogueByID(210);
        else if (currentDialogue.ID == 210)
            LoadDialogueByID(211);
        else if (currentDialogue.ID == 211)
            LoadDialogueByID(212);
        else if (currentDialogue.ID == 212)
            LoadDialogueByID(213);
        else if (currentDialogue.ID == 213)
            LoadDialogueByID(214);
        else if (currentDialogue.ID == 214)
            LoadDialogueByID(215);
        else if (currentDialogue.ID == 215)
            LoadDialogueByID(300);

        // =======================
        // QUESTIONS
        // =======================

        // Q1
        else if (currentDialogue.ID == 300)
            LoadDialogueByID(301);
        else if (currentDialogue.ID == 301)
        {
            ShowChoices(301);
        }

        // Mauvaise réponse Q1
        else if (currentDialogue.ID == 310)
            LoadDialogueByID(311);
        else if (currentDialogue.ID == 311)
            LoadDialogueByID(300); // boucle

        // Bonne réponse Q1
        else if (currentDialogue.ID == 320)
            LoadDialogueByID(321);

        // Q2
        else if (currentDialogue.ID == 321)
            LoadDialogueByID(322);
        else if (currentDialogue.ID == 322)
        {
            ShowDialogue();
            ShowChoices(321);
        }

        // Mauvaise réponse Q2
        else if (currentDialogue.ID == 330)
            LoadDialogueByID(300); // reset total

        // Bonne réponse Q2
        else if (currentDialogue.ID == 340)
            LoadDialogueByID(341);

        // Q3
        else if (currentDialogue.ID == 341)
            LoadDialogueByID(342);
        else if (currentDialogue.ID == 342)
        {
            ShowDialogue();
            ShowChoices(341);
        }

        // Mauvaise réponse Q3
        else if (currentDialogue.ID == 350)
            LoadDialogueByID(300); // reset

        // Bonne fin
        else if (currentDialogue.ID == 360)
            LoadDialogueByID(361);
        else if (currentDialogue.ID == 361)
            LoadDialogueByID(362);
        else
            Debug.Log("Fin du dialogue");
    }
}
