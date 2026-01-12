using UnityEngine;

public class UI_button_adapter : MonoBehaviour
{
    public Interactable target;

    public void OnClick()
    {
        target.Interact();
    }
}
