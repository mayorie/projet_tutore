using UnityEngine;

public class SwitchCamera : Interactable
{
    [Header("Caméra cible")]
    [SerializeField] private Camera targetCamera;

    private Camera sourceCamera;

    private void Awake()
    {
        // Récupère automatiquement la Camera parente du bouton
        sourceCamera = GetComponentInParent<Camera>();

        Debug.Assert(sourceCamera != null,
            "SwitchCamera : Aucune Camera parente trouvée.");

        Debug.Assert(targetCamera != null,
            "SwitchCamera : Camera cible non assignée.");
    }

    public override void Interact()
    {
        if (sourceCamera != null)
            sourceCamera.gameObject.SetActive(false);

        if (targetCamera != null)
            targetCamera.gameObject.SetActive(true);
        Debug.Log("Switched canvas !");

    }
}
