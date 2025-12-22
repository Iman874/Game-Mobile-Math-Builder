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

    public void GoToScaneViaLogin()
    {
        AuthManager authManager = FindObjectOfType<AuthManager>();
       // Cek apakah user pernah login
       if (authManager.CurrentUser != null)
       {
           if (authManager.CurrentUser.role == "teacher")
           {
               SceneManager.LoadScene("MenuTeacher");
           }
           else if (authManager.CurrentUser.role == "student")
           {
               SceneManager.LoadScene("MainMenuLevel");
           }
       }
       else
       {
           KillAuthManager();
           SceneManager.LoadScene("Login");
       }
    }

    // kill auth manager
    public void KillAuthManager()
    {
        AuthManager authManager = FindObjectOfType<AuthManager>();
        if (authManager != null) Destroy(authManager.gameObject);
    }
}
