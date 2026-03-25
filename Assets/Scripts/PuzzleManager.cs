using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class PuzzleManager : MonoBehaviour
{
    public static PuzzleManager Instance { get; private set; }

    [Header("Références cubes")]
    public SymbolCube2D cube1;
    public SymbolCube2D cube2;
    public SymbolCube2D cube3;

    [Header("Combinaison cible")]
    public SymbolId target1 = SymbolId.Lapin;
    public SymbolId target2 = SymbolId.Lune;
    public SymbolId target3 = SymbolId.Arbre;

    [Header("UI")]
    public TMP_Text resultText;

    [Header("Options")]
    public bool randomizeOnStart = false;

    [Header("Affichage message erreur")]
    public float wrongMessageDuration = 2f; // secondes

    [Header("Couleurs")]
    public Color successColor = Color.green;
    public Color wrongColor = Color.red;

    private bool solved;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (randomizeOnStart)
        {
            cube1.SetState(Random.Range(0, 4));
            cube2.SetState(Random.Range(0, 4));
            cube3.SetState(Random.Range(0, 4));
        }

        if (resultText != null)
            resultText.text = "";
    }

    // À brancher sur le bouton UI (OnClick)
    public void ValidateCombination()
    {
        if (solved) return;

        bool ok =
            cube1.CurrentSymbol == target1 &&
            cube2.CurrentSymbol == target2 &&
            cube3.CurrentSymbol == target3;

        if (resultText == null) return;

        CancelInvoke(nameof(ClearText)); // annule l'effacement précédent

        if (ok)
        {
            DialogueStartData.startID = 550;
            SceneManager.LoadScene("DialogueScene");
        }
        else
        {
            resultText.color = wrongColor;
            resultText.text = "Mauvaise combinaison";
            Invoke(nameof(ClearText), wrongMessageDuration);
        }
    }

    private void ClearText()
    {
        if (resultText != null)
            resultText.text = "";
    }
}
