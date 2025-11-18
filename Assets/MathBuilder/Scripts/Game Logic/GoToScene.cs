using UnityEngine;
using UnityEngine.SceneManagement;

public class GoToScene : MonoBehaviour
{
    [Header("Nama Scene yang akan dituju")]
    public string sceneName;

    /// <summary>
    /// Panggil fungsi ini dari Button OnClick()
    /// </summary>
    public void GoToSceneName()
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError("Nama scene belum diisi!");
            return;
        }

        SceneManager.LoadScene(sceneName);
    }
}
