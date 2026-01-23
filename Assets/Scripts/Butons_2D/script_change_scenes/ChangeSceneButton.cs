using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeSceneButton : Interactable
{
    [SerializeField] private string sceneName;

    public override void Interact()
    {

        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError("Aucune scène assignée !");
            return;
        }
        else
        {
            Debug.Log("Scène changé.");
            SceneManager.LoadScene(sceneName);
        }
           

    }
}
