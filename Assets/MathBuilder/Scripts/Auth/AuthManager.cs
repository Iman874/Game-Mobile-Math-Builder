using System;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

/// <summary>
/// AuthManager - Mengelola autentikasi user langsung ke Firebase Realtime Database
/// Struktur DB: users > [UID] > { username, password, role, ... }
/// </summary>
public class AuthManager : MonoBehaviour
{
    public static AuthManager Instance { get; private set; }

    [Header("Scene Configuration")]
    public string studentSceneName = "MainMenuLevel";
    public string teacherSceneName = "ModeTeacher"; 

    // Events
    // Menggunakan object UserData untuk success
    public event Action<UserData> OnLoginSuccess;
    // Menggunakan object ErrorData untuk failed (opsional, atau tetap string jika simple)
    public event Action<string> OnLoginFailed; 
    public event Action<UserData> OnRegisterSuccess;
    public event Action<string> OnRegisterFailed;
    public event Action OnLogout;

    // PlayerPrefs Keys
    private const string KEY_USER_ID = "auth_user_id";
    private const string KEY_USERNAME = "auth_username";
    private const string KEY_EMAIL = "auth_email";
    private const string KEY_ROLE = "auth_role";
    private const string KEY_TOKEN = "auth_token"; // Tetap disimpan meski dummy untuk Firebase REST
    private const string KEY_IS_LOGGED_IN = "auth_is_logged_in";
    private const string KEY_REMEMBER_LOGIN = "auth_remember_login";

    private UserData currentUser;
    public UserData CurrentUser => currentUser;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadSavedSession();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    #region Public Methods

    public async Task<bool> Login(string username, string password, bool rememberLogin = false)
    {
        // 1. Get semua users (Client Side Filtering) karena Rules Index tidak diset
        // Download seluruh users.json lalu cari username yang cocok
        string url = $"{GetFirebaseUrl()}users.json";

        try
        {
            Debug.Log($"[AuthManager] Login ke Firebase: {url}");
            
            using (UnityWebRequest www = UnityWebRequest.Get(url))
            {
                var operation = www.SendWebRequest();
                while (!operation.isDone) await Task.Yield();

                if (www.result == UnityWebRequest.Result.Success)
                {
                    string json = www.downloadHandler.text;
                    
                    // Handle jika user tidak ditemukan (return empty object "{}")
                    if (json == "{}" || string.IsNullOrEmpty(json) || json == "null")
                    {
                        string msg = "Username tidak ditemukan";
                        ShowError(msg);
                        OnLoginFailed?.Invoke(msg);
                        return false;
                    }

                    // Firebase balikin { "UID1": {data}, "UID2": {data} }
                    // JsonUtility tidak bisa langsung parse Dictionary, jadi kita parse manual
                    var usersData = ParseFirebaseUsers(json);

                    foreach (var kvp in usersData)
                    {
                        var uid = kvp.Key;
                        var userData = kvp.Value;

                        // Cek username match (karena kita download semua users)
                        if (userData.username != username) continue;

                        // Cek password (client side check untuk prototype)
                        if (userData.password == password)
                        {
                            // Login Berhasil
                            // UserRole roleEnum = ParseRole(userData.role); // Removed ParseRole
                            
                            currentUser = new UserData
                            {
                                id = uid,
                                username = userData.username,
                                email = "", 
                                role = userData.role, // Direct string assignment
                                token = uid, 
                                createdAt = userData.createdAt.ToString()
                            };

                            if (rememberLogin)
                            {
                                SaveSession();
                                PlayerPrefs.SetInt(KEY_REMEMBER_LOGIN, 1);
                                PlayerPrefs.Save();
                            }

                            Debug.Log($"[AuthManager] Login sukses: {currentUser.username}");
                            OnLoginSuccess?.Invoke(currentUser);

                            // Pindah scene berdasarkan role
                            if (currentUser.role == "teacher")
                            {
                                SceneManager.LoadScene(teacherSceneName);
                            }
                            else
                            {
                                SceneManager.LoadScene(studentSceneName);
                            }

                            return true;
                        }
                    }

                    // Password salah
                    string passMsg = "Password salah";
                    ShowError(passMsg);
                    OnLoginFailed?.Invoke(passMsg);
                    return false;
                }
                else
                {
                    string err = $"Koneksi error: {www.error}";
                    Debug.LogError(err);
                    ShowError(err);
                    OnLoginFailed?.Invoke(err);
                    return false;
                }
            }
        }
        catch (Exception ex)
        {
            string exMsg = $"Error: {ex.Message}";
            Debug.LogError(exMsg);
            ShowError(exMsg);
            OnLoginFailed?.Invoke(exMsg);
            return false;
        }
    }

    public async Task<bool> Register(string username, string email, string password, string role)
    {
        // 1. Cek dulu apa username sudah ada
        bool exists = await CheckUsernameExists(username);
        if (exists)
        {
            string msg = "Username sudah dipakai!";
            ShowError(msg);
            OnRegisterFailed?.Invoke(msg);
            return false;
        }

        // 2. Buat data baru
        string roleStr = role; // role is already string "teacher" or "student"
        long timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        
        var newUser = new UserDataFirebase
        {
            username = username,
            password = password,
            role = roleStr,
            displayName = username,
            createdAt = timestamp,
            lastLogin = timestamp,
            createdBy = "system"
        };
        
        // Gunakan JsonUtility
        string json = JsonUtility.ToJson(newUser);
        string url = $"{GetFirebaseUrl()}users.json"; // POST ke /users akan generate UID baru otomatis

        try
        {
            using (UnityWebRequest www = new UnityWebRequest(url, "POST"))
            {
                byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
                www.uploadHandler = new UploadHandlerRaw(bodyRaw);
                www.downloadHandler = new DownloadHandlerBuffer();
                www.SetRequestHeader("Content-Type", "application/json");

                var operation = www.SendWebRequest();
                while (!operation.isDone) await Task.Yield();

                if (www.result == UnityWebRequest.Result.Success)
                {
                    // Response {"name": "-Ogoz..."}
                    // Kita buat class wrapper kecil untuk response ini
                    var response = JsonUtility.FromJson<FirebasePostResponse>(www.downloadHandler.text);
                    string newUid = response != null ? response.name : "";

                    // Construct local data
                    var userResult = new UserData
                    {
                        id = newUid,
                        username = username,
                        role = role,
                        token = newUid
                    };

                    Debug.Log($"[AuthManager] Register sukses. UID: {newUid}");
                    OnRegisterSuccess?.Invoke(userResult);
                    return true;
                }
                else
                {
                    string err = $"Gagal register: {www.error}";
                    ShowError(err);
                    OnRegisterFailed?.Invoke(err);
                    return false;
                }
            }
        }
        catch (Exception ex)
        {
             string exMsg = $"Error: {ex.Message}";
             ShowError(exMsg);
             OnRegisterFailed?.Invoke(exMsg);
             return false;
        }
    }

    public async Task Logout()
    {
        ClearSession();
        Debug.Log("[AuthManager] Logout local session cleaned.");
        OnLogout?.Invoke();
        await Task.CompletedTask;
    }

    /// <summary>
    /// Wrapper void untuk Login agar bisa dipanggil dari UI Event / Button tanpa async
    /// </summary>
    public void LoginAction(string username, string password, bool rememberLogin = false)
    {
        _ = LoginAsyncSafe(username, password, rememberLogin);
    }
    private async Task LoginAsyncSafe(string username, string password, bool rememberLogin)
    {
        try
        {
            await Login(username, password, rememberLogin);
        }
        catch (Exception e)
        {
            Debug.LogError($"[AuthManager] LoginAction Error: {e.Message}");
        }
    }

    /// <summary>
    /// Wrapper void untuk Register agar bisa dipanggil dari UI Event / Button tanpa async
    /// </summary>
    public void RegisterAction(string username, string email, string password, string role)
    {
        _ = RegisterAsyncSafe(username, email, password, role);
    }

    private async Task RegisterAsyncSafe(string username, string email, string password, string role)
    {
        try
        {
            await Register(username, email, password, role);
        }
        catch (Exception e)
        {
            Debug.LogError($"[AuthManager] RegisterAction Error: {e.Message}");
        }
    }

    public bool LoginOffline(string username, string role)
    {
        currentUser = new UserData
        {
            id = "offline_" + DateTime.Now.Ticks,
            username = username,
            role = role,
            token = "offline_token",
            createdAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        };

        SaveSession();
        Debug.Log($"[AuthManager] Login offline: {currentUser.username} ({currentUser.role})");
        OnLoginSuccess?.Invoke(currentUser);

        // Pindah scene berdasarkan role
        if (currentUser.role == "teacher")
        {
            SceneManager.LoadScene(teacherSceneName);
        }
        else
        {
            SceneManager.LoadScene(studentSceneName);
        }

        return true;
    }

    #endregion

    #region Helper Methods

    private async Task<bool> CheckUsernameExists(string username)
    {
        // Download semua users untuk cek duplicate (Client Side)
        string url = $"{GetFirebaseUrl()}users.json";
        
        using (UnityWebRequest www = UnityWebRequest.Get(url))
        {
            var op = www.SendWebRequest();
            while (!op.isDone) await Task.Yield();

            if (www.result == UnityWebRequest.Result.Success)
            {
                string json = www.downloadHandler.text;
                if (string.IsNullOrEmpty(json) || json == "{}") return false;

                var usersData = ParseFirebaseUsers(json);
                foreach (var kvp in usersData)
                {
                    if (kvp.Value.username == username) return true;
                }
            }
        }
        return false;
    }

    private UserRole ParseRole(string roleStr)
    {
        if (roleStr == "teacher" || roleStr == "admin") return UserRole.Teacher;
        return UserRole.Student;
    }

    private void ShowError(string message)
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowError(message);
        }
    }

    private void SaveSession()
    {
        if (currentUser == null) return;
        PlayerPrefs.SetString(KEY_USER_ID, currentUser.id);
        PlayerPrefs.SetString(KEY_USERNAME, currentUser.username);
        PlayerPrefs.SetString(KEY_EMAIL, currentUser.email ?? "");
        PlayerPrefs.SetString(KEY_ROLE, currentUser.role);
        PlayerPrefs.SetString(KEY_TOKEN, currentUser.token);
        PlayerPrefs.SetInt(KEY_IS_LOGGED_IN, 1);
        PlayerPrefs.Save();
    }

    private void LoadSavedSession()
    {
        if (PlayerPrefs.GetInt(KEY_IS_LOGGED_IN, 0) == 1)
        {
            currentUser = new UserData
            {
                id = PlayerPrefs.GetString(KEY_USER_ID, ""),
                username = PlayerPrefs.GetString(KEY_USERNAME, ""),
                email = PlayerPrefs.GetString(KEY_EMAIL, ""),
                role = PlayerPrefs.GetString(KEY_ROLE, ""),
                token = PlayerPrefs.GetString(KEY_TOKEN, "")
            };
        }
    }

    private void ClearSession()
    {
        currentUser = null;
        PlayerPrefs.DeleteKey(KEY_USER_ID);
        PlayerPrefs.DeleteKey(KEY_USERNAME);
        PlayerPrefs.DeleteKey(KEY_EMAIL);
        PlayerPrefs.DeleteKey(KEY_ROLE);
        PlayerPrefs.DeleteKey(KEY_TOKEN);
        PlayerPrefs.SetInt(KEY_IS_LOGGED_IN, 0);
        PlayerPrefs.Save();
    }

    // Custom Parser untuk menangani Dictionary<string, UserDataFirebase> dari Firebase
    // Format: {"-O123...": {...userData...}, "-O456...": {...}}
    private Dictionary<string, UserDataFirebase> ParseFirebaseUsers(string json)
    {
        var result = new Dictionary<string, UserDataFirebase>();
        
        // Basic cleanup
        if (string.IsNullOrEmpty(json) || json == "{}") return result;

        // Hilangkan kurung kurawal pembuka dan penutup terluar
        string content = json.Trim();
        if (content.StartsWith("{")) content = content.Substring(1);
        if (content.EndsWith("}")) content = content.Substring(0, content.Length - 1);

        // Kita split berdasarkan pola `},"` untuk memisahkan objek
        // Ini asumsi sederhana bahwa tidak ada nested objek yang kompleks di dalam UserDataFirebase
        // Jika ada nested bracket, logika split ini perlu diperbaiki menjadi bracket counting parsing.
        
        // Tapi untuk UserDataFirebase yang flat, split ini cukup aman asalkan tidak ada string value yang mengandung `},"`
        
        // Supaya aman kita pakai loop sederhana
        int braceDepth = 0;
        int lastSplitIndex = 0;
        
        for (int i = 0; i < content.Length; i++)
        {
            if (content[i] == '{') braceDepth++;
            else if (content[i] == '}') braceDepth--;
            
            // Deteksi pemisah antar objek: koma di level 0
            if (content[i] == ',' && braceDepth == 0)
            {
                string segment = content.Substring(lastSplitIndex, i - lastSplitIndex);
                ParseSegment(segment, result);
                lastSplitIndex = i + 1;
            }
        }
        
        // Parse segmen terakhir
        if (lastSplitIndex < content.Length)
        {
            string segment = content.Substring(lastSplitIndex);
            ParseSegment(segment, result);
        }

        return result;
    }

    private void ParseSegment(string segment, Dictionary<string, UserDataFirebase> result)
    {
        // Segment format: "key": { ... }
        int colonIndex = segment.IndexOf(':');
        if (colonIndex == -1) return;

        string keyRaw = segment.Substring(0, colonIndex).Trim();
        string valRaw = segment.Substring(colonIndex + 1).Trim();

        // Bersihkan quote pada key
        string key = keyRaw.Trim('"');
        
        try 
        {
            var data = JsonUtility.FromJson<UserDataFirebase>(valRaw);
            if (data != null) result[key] = data;
        }
        catch (Exception e)
        {
            Debug.LogWarning("Gagal parse segment user: " + e.Message);
        }
    }

    public string GetFirebaseUrl()
    {
        ConnectToDatabase db = FindObjectOfType<ConnectToDatabase>();
        return db != null ? db.firebaseUrl : "";
    }

    #endregion
}

// Helper Class untuk mapping JSON Firebase

[Serializable]
public class UserDataFirebase
{
    public string username;
    public string password;
    public string role;
    public string displayName;
    public long createdAt;
    public long lastLogin;
    public string createdBy;
}

[Serializable]
public class FirebasePostResponse
{
    public string name; // Firebase mengembalikan {"name": "UID_BARU"}
}
