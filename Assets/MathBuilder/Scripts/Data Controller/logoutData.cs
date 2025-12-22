using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Script untuk logout - menghapus semua data PlayerPrefs lokal
/// Database tidak terpengaruh, hanya data lokal yang dihapus
/// </summary>
public class LogoutData : MonoBehaviour
{
    /// <summary>
    /// Fungsi logout yang bisa dipanggil dari button
    /// Menghapus semua PlayerPrefs dan kembali ke scene Login
    /// </summary>
    public void Logout()
    {
        Debug.Log("[LogoutData] Logging out user...");

        // 1. End session
        SessionManager.EndSession();

        // 2. Clear AuthManager current user
        if (AuthManager.Instance != null)
        {
            AuthManager.Instance.Logout();
        }

        // 3. Kill AuthManager
        KillAuthManager();

        // 4. Hapus semua PlayerPrefs
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

        Debug.Log("[LogoutData] All PlayerPrefs cleared. Redirecting to Login scene...");

        // 5. Kembali ke scene Login
        SceneManager.LoadScene("Login");
    }

    /// <summary>
    /// Logout tanpa redirect (untuk testing atau custom flow)
    /// </summary>
    public void LogoutWithoutRedirect()
    {
        Debug.Log("[LogoutData] Logging out user (no redirect)...");

        // 1. End session
        SessionManager.EndSession();

        // 2. Clear AuthManager current user
        if (AuthManager.Instance != null)
        {
            AuthManager.Instance.Logout();
        }

        // 3. Kill AuthManager
        KillAuthManager();

        // 4. Hapus semua PlayerPrefs
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

        Debug.Log("[LogoutData] All PlayerPrefs cleared.");
    }

    /// <summary>
    /// Logout dan kembali ke scene tertentu
    /// </summary>
    public void LogoutToScene(string sceneName)
    {
        Debug.Log($"[LogoutData] Logging out and redirecting to {sceneName}...");

        // 1. End session
        SessionManager.EndSession();

        // 2. Clear AuthManager current user
        if (AuthManager.Instance != null)
        {
            AuthManager.Instance.Logout();
        }

        // 3. Hapus semua PlayerPrefs
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

        Debug.Log("[LogoutData] All PlayerPrefs cleared. Redirecting...");

        // 4. Kill AuthManager
        KillAuthManager();

        // 5. Load scene
        SceneManager.LoadScene(sceneName);
    }

    // Kill AuthManager
    public void KillAuthManager()
    {
        if (AuthManager.Instance != null)
        {
            AuthManager.Instance.Logout();
            Destroy(AuthManager.Instance.gameObject);
        }
    }
}
