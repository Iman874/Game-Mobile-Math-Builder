using UnityEngine;
using UnityEngine.SceneManagement;

public class goToScaneObjectScane : MonoBehaviour
{
    // Fungsi ini bisa dipanggil via Button OnClick Event di Inspector
    public void GoToScene(string sceneName)
    {
        if (!string.IsNullOrEmpty(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogWarning("[goToScaneObjectScane] Scene name is empty!");
        }
    }
}
