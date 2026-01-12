using UnityEngine;
using TMPro;

public class ConfirmationPopup : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI messageText;

    [Header("Canvas à désactiver")]
    [SerializeField] private CanvasGroup hudCanvasGroup;

    private System.Action onConfirm;

    public void Show(string message, System.Action confirmAction)
    {
        if (hudCanvasGroup != null)
        {
            hudCanvasGroup.interactable = false;
            hudCanvasGroup.blocksRaycasts = false;
        }

        messageText.text = message;
        onConfirm = confirmAction;
        gameObject.SetActive(true);
    }

    public void OnYes()
    {
        onConfirm?.Invoke();
        Close();
    }

    public void OnNo()
    {
        Close();
    }

    private void Close()
    {
        if (hudCanvasGroup != null)
        {
            hudCanvasGroup.interactable = true;
            hudCanvasGroup.blocksRaycasts = true;
        }

        gameObject.SetActive(false);
    }
}
