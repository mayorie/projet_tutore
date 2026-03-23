using UnityEngine;
using UnityEngine.SceneManagement;

public class TestManager : MonoBehaviour
{ 
    public void LancerVersionClassique()
    {
        GameSettings.IsOneLegged = false;
        SceneManager.LoadScene("SceneArbre");
    }
    public void LancerVersionUnijambiste()
    {
        GameSettings.IsOneLegged = true;
        SceneManager.LoadScene("SceneArbre");
    }
}
