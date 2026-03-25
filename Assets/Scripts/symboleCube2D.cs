using System.Collections;
using UnityEngine;

public enum SymbolId
{
    Arbre = 1,
    Lapin = 2,
    Os = 3,
    Lune = 4
}

public class SymbolCube2D : MonoBehaviour
{
    [Header("Ordre des symboles DU HAUT quand on tourne (horaire)")]
    // state=0 => order[0] est le symbole en haut quand rotation Z = 0°
    // Avec ton image, quand tu tournes horaire, le symbole du haut suit :
    // Arbre -> Lune -> Os -> Lapin
    public SymbolId[] order = new SymbolId[4]
    {
        SymbolId.Arbre,
        SymbolId.Lune,
        SymbolId.Os,
        SymbolId.Lapin
    };

    [Header("Etat actuel (0..3)")]
    [SerializeField, Range(0, 3)] private int state = 0;
    public SymbolId CurrentSymbol => order[state];

    [Header("Rotation")]
    [SerializeField] private float rotateDuration = 0.12f;
    private bool isRotating;

    private void OnMouseDown()
    {
        RotateClockwise();
    }

    public void RotateClockwise()
    {
        if (isRotating) return;

        state = (state + 1) % 4;
        StartCoroutine(RotateToState(state));
    }

    private IEnumerator RotateToState(int targetState)
    {
        isRotating = true;

        // horaire en 2D => rotation Z négative
        float targetZ = -90f * targetState;

        Quaternion start = transform.rotation;
        Quaternion end = Quaternion.Euler(0f, 0f, targetZ);

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / rotateDuration;
            transform.rotation = Quaternion.Slerp(start, end, t);
            yield return null;
        }

        transform.rotation = end;
        isRotating = false;
    }

    public void SetState(int newState)
    {
        state = ((newState % 4) + 4) % 4;
        transform.rotation = Quaternion.Euler(0f, 0f, -90f * state);
    }
}
