using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeSceneButton : Interactable
{
    [SerializeField] private string sceneName;

    [Header("Confirmation")]
    [SerializeField] private string confirmationText;
    [SerializeField] private ConfirmationPopup confirmationPopup;

    public override void Interact()
    {
        if (confirmationPopup == null)
        {
            Debug.LogError("ConfirmationPopup non assignée !");
            return;
        }

        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError("Aucune scène assignée !");
            return;
        }

        confirmationPopup.Show(
            confirmationText,
            () => SceneManager.LoadScene(sceneName)
        );

    }
}
