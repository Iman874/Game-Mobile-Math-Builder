using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

/// <summary>
/// LoginUI - Controller untuk tampilan Login
/// Script ini harus di-attach ke Canvas Login di scene
/// </summary>
public class LoginUI : MonoBehaviour
{
    [Header("Input Fields")]
    [SerializeField] private TMP_InputField usernameInput;
    [SerializeField] private TMP_InputField passwordInput;

    [Header("Buttons")]
    [SerializeField] private Button loginButton;
    [SerializeField] private Button registerButton;
    [SerializeField] private Button offlineModeButton;

    [Header("Status Text")]
    [SerializeField] private TextMeshProUGUI statusText;
    [SerializeField] private TextMeshProUGUI titleText;

    [Header("Loading")]
    [SerializeField] private GameObject loadingPanel;

    [Header("Scene Names")]
    [SerializeField] private string studentSceneName = "MainMenuLevel";
    [SerializeField] private string teacherSceneName = "ModeTeacher";

    [Header("Register Panel (Optional)")]
    [SerializeField] private GameObject registerPanel;
    [SerializeField] private TMP_InputField registerUsernameInput;
    [SerializeField] private TMP_InputField registerEmailInput;
    [SerializeField] private TMP_InputField registerPasswordInput;
    [SerializeField] private TMP_Dropdown roleDropdown;
    [SerializeField] private Button confirmRegisterButton;
    [SerializeField] private Button cancelRegisterButton;

    private void Start()
    {
        // Setup button listeners
        if (loginButton != null)
            loginButton.onClick.AddListener(OnLoginClicked);

        if (registerButton != null)
            registerButton.onClick.AddListener(OnRegisterClicked);

        if (offlineModeButton != null)
            offlineModeButton.onClick.AddListener(OnOfflineModeClicked);

        if (confirmRegisterButton != null)
            confirmRegisterButton.onClick.AddListener(OnConfirmRegisterClicked);

        if (cancelRegisterButton != null)
            cancelRegisterButton.onClick.AddListener(OnCancelRegisterClicked);

        // Subscribe to AuthManager events
        if (AuthManager.Instance != null)
        {
            AuthManager.Instance.OnLoginSuccess += HandleLoginSuccess;
            AuthManager.Instance.OnLoginFailed += HandleLoginFailed;
            AuthManager.Instance.OnRegisterSuccess += HandleRegisterSuccess;
            AuthManager.Instance.OnRegisterFailed += HandleRegisterFailed;
        }

        // Hide loading panel and register panel
        if (loadingPanel != null)
            loadingPanel.SetActive(false);

        if (registerPanel != null)
            registerPanel.SetActive(false);

        // Clear status
        SetStatus("");

        // Cek jika sudah login
        // Cek jika sudah login
        if (AuthManager.Instance != null && AuthManager.Instance.CurrentUser != null)
        {
            NavigateToRoleScene(AuthManager.Instance.CurrentUser.role);
        }
    }

    private void OnDestroy()
    {
        // Unsubscribe from events
        if (AuthManager.Instance != null)
        {
            AuthManager.Instance.OnLoginSuccess -= HandleLoginSuccess;
            AuthManager.Instance.OnLoginFailed -= HandleLoginFailed;
            AuthManager.Instance.OnRegisterSuccess -= HandleRegisterSuccess;
            AuthManager.Instance.OnRegisterFailed -= HandleRegisterFailed;
        }
    }

    #region Button Handlers

    private async void OnLoginClicked()
    {
        string username = usernameInput?.text?.Trim() ?? "";
        string password = passwordInput?.text ?? "";

        // Validasi input
        if (string.IsNullOrEmpty(username))
        {
            SetStatus("Username tidak boleh kosong!", Color.red);
            return;
        }

        if (string.IsNullOrEmpty(password))
        {
            SetStatus("Password tidak boleh kosong!", Color.red);
            return;
        }

        // Show loading
        ShowLoading(true);
        SetStatus("Sedang login...", Color.yellow);

        // Call AuthManager
        if (AuthManager.Instance != null)
        {
            await AuthManager.Instance.Login(username, password);
        }
        else
        {
            SetStatus("AuthManager tidak ditemukan!", Color.red);
            ShowLoading(false);
        }
    }

    private void OnRegisterClicked()
    {
        if (registerPanel != null)
        {
            registerPanel.SetActive(true);
            SetStatus("");
        }
        else
        {
            SetStatus("Fitur registrasi belum tersedia", Color.yellow);
        }
    }

    private void OnOfflineModeClicked()
    {
        // Show simple dialog or directly login as student offline
        if (AuthManager.Instance != null)
        {
            string username = usernameInput?.text?.Trim() ?? "Siswa_Offline";
            if (string.IsNullOrEmpty(username))
                username = "Siswa_Offline";

            AuthManager.Instance.LoginOffline(username, "student");
        }
    }

    private async void OnConfirmRegisterClicked()
    {
        string username = registerUsernameInput?.text?.Trim() ?? "";
        string email = registerEmailInput?.text?.Trim() ?? "";
        string password = registerPasswordInput?.text ?? "";
        
        // Get role from dropdown (0 = Student, 1 = Teacher)
        string role = "student";
        if (roleDropdown != null && roleDropdown.value == 1)
            role = "teacher";

        // Validasi
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            SetStatus("Username dan password wajib diisi!", Color.red);
            return;
        }

        ShowLoading(true);
        SetStatus("Sedang mendaftar...", Color.yellow);

        if (AuthManager.Instance != null)
        {
            await AuthManager.Instance.Register(username, email, password, role);
        }
    }

    private void OnCancelRegisterClicked()
    {
        if (registerPanel != null)
            registerPanel.SetActive(false);
    }

    #endregion

    #region Event Handlers

    private void HandleLoginSuccess(UserData user)
    {
        ShowLoading(false);
        SetStatus($"Login berhasil! Selamat datang, {user.username}", Color.green);
        
        // Navigate based on role
        StartCoroutine(DelayedNavigation(user.role, 1f));
    }

    private void HandleLoginFailed(string error)
    {
        ShowLoading(false);
        SetStatus($"Login gagal: {error}", Color.red);
    }

    private void HandleRegisterSuccess(UserData user)
    {
        ShowLoading(false);
        SetStatus("Registrasi berhasil! Silakan login.", Color.green);
        
        // Hide register panel
        if (registerPanel != null)
            registerPanel.SetActive(false);

        // Auto fill username
        if (usernameInput != null)
            usernameInput.text = user.username;
    }

    private void HandleRegisterFailed(string error)
    {
        ShowLoading(false);
        SetStatus($"Registrasi gagal: {error}", Color.red);
    }

    #endregion

    #region Helper Methods

    private void SetStatus(string message, Color? color = null)
    {
        if (statusText != null)
        {
            statusText.text = message;
            statusText.color = color ?? Color.white;
        }
    }

    private void ShowLoading(bool show)
    {
        if (loadingPanel != null)
            loadingPanel.SetActive(show);

        // Disable buttons while loading
        if (loginButton != null)
            loginButton.interactable = !show;
        if (registerButton != null)
            registerButton.interactable = !show;
        if (offlineModeButton != null)
            offlineModeButton.interactable = !show;
    }

    private IEnumerator DelayedNavigation(string role, float delay)
    {
        yield return new WaitForSeconds(delay);
        NavigateToRoleScene(role);
    }

    private void NavigateToRoleScene(string role)
    {
        string sceneName = role == "teacher" ? teacherSceneName : studentSceneName;
        
        Debug.Log($"[LoginUI] Navigating to: {sceneName}");
        SceneManager.LoadScene(sceneName);
    }

    #endregion
}
