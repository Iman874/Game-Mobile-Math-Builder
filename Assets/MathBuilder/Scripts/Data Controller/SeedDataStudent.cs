using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System.Linq;
using System.Threading.Tasks;

public class SeedDataStudent : MonoBehaviour
{
    // Model untuk Main Session
    [System.Serializable]
    public class MainSessionData
    {
        public string id; // Added ID field explicitly
        public int currentLevel;
        public int currentExp;
        public string lastActive;
    }

    private ConnectToDatabase db;
    private bool isSyncing = false;

    private async void Start()
    {
        db = FindObjectOfType<ConnectToDatabase>();
        if (db == null) return;

        // Jalankan Sync saat Start
        await SyncMainSession();
        
        // Opsional: Jalankan periodik setiap 10 detik
        StartCoroutine(AutoSyncLoop());
    }

    private IEnumerator AutoSyncLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f); // Sync interval
            yield return SyncMainSession();
        }
    }

    public async Task SyncMainSession()
    {
        if (isSyncing) return;
        isSyncing = true;
        
        // Debug.Log("[SeedDataStudent] Starting Sync...");

        // 1. Ambil Semua Users
        var users = await db.GetAllUsers();
        if (users == null) 
        {
            isSyncing = false;
            return;
        }

        // 2. Filter hanya Student
        var studentUsers = users.Where(u => u.IsStudent()).ToList();

        // 3. Ambil Semua MainSession 
        // Note: Kita perlu method baru di ConnectToDatabase atau fetch raw JSON
        var allSessions = await GetAllSessionsHack(db.firebaseUrl);

        HashSet<string> sessionUserIds = new HashSet<string>();
        if (allSessions != null)
        {
            foreach(var keys in allSessions.Keys) sessionUserIds.Add(keys);
        }

        // 4. LOGIC: ADD NEW SESSION
        foreach (var student in studentUsers)
        {
            if (!sessionUserIds.Contains(student.id))
            {
                Debug.Log($"[SeedDataStudent] Creating MainSession for new student: {student.username}");
                await CreateDefaultSession(student.id);
            }
        }

        // 5. LOGIC: DELETE ORPHAN SESSION (Jika user sudah dihapus / bukan student lagi)
        // Kumpulkan semua ID student valid
        HashSet<string> validStudentIds = new HashSet<string>(studentUsers.Select(u => u.id));

        if (allSessions != null)
        {
            foreach (var sessionId in allSessions.Keys)
            {
                if (!validStudentIds.Contains(sessionId))
                {
                    Debug.Log($"[SeedDataStudent] Deleting Orphan Session: {sessionId}");
                    await DeleteSession(sessionId);
                }
            }
        }

        isSyncing = false;
        // Debug.Log("[SeedDataStudent] Sync Complete.");
    }

    // --- Helper Fetch & Writes ---

    private async Task<Dictionary<string, MainSessionData>> GetAllSessionsHack(string firebaseUrl)
    {
        string url = $"{firebaseUrl}MainSession.json";
        using (UnityWebRequest req = UnityWebRequest.Get(url))
        {
            var op = req.SendWebRequest();
            while (!op.isDone) await Task.Yield();

            if (req.result == UnityWebRequest.Result.Success && req.downloadHandler.text != "null")
            {
                return ParseSessions(req.downloadHandler.text);
            }
        }
        return new Dictionary<string, MainSessionData>();
    }

    private Dictionary<string, MainSessionData> ParseSessions(string json)
    {
        var dict = new Dictionary<string, MainSessionData>();
        if (string.IsNullOrEmpty(json) || json == "{}" || json == "null") return dict;

        string content = json.Trim();
        if (content.StartsWith("{")) content = content.Substring(1);
        if (content.EndsWith("}")) content = content.Substring(0, content.Length - 1);

        int braceDepth = 0;
        int lastSplitIndex = 0;

        for (int i = 0; i < content.Length; i++)
        {
            if (content[i] == '{') braceDepth++;
            else if (content[i] == '}') braceDepth--;

            if (content[i] == ',' && braceDepth == 0)
            {
                string segment = content.Substring(lastSplitIndex, i - lastSplitIndex);
                ParseSessionSegment(segment, dict);
                lastSplitIndex = i + 1;
            }
        }

        if (lastSplitIndex < content.Length)
        {
            string segment = content.Substring(lastSplitIndex);
            ParseSessionSegment(segment, dict);
        }

        return dict;
    }

    private void ParseSessionSegment(string segment, Dictionary<string, MainSessionData> dict)
    {
        int colonIndex = segment.IndexOf(':');
        if (colonIndex == -1) return;

        string keyRaw = segment.Substring(0, colonIndex).Trim();
        string key = keyRaw.Replace("\"", ""); 

        string valRaw = segment.Substring(colonIndex + 1).Trim();
        try
        {
            MainSessionData data = JsonUtility.FromJson<MainSessionData>(valRaw);
            if (data != null) dict[key] = data;
        }
        catch {}
    }

    // Workaround: We'll implementing "Check Exists" based on User list instead of downloading entire MainSession table if parsing is hard.
    // User requested "scripts session ini akan terus di jalankan dengan menambahkan table MainSession apabila terjadi perubahan".
    // "Delete apabila penghapusan". So we do need full current MainSession list.
    
    // Improved Parser approach similar to ConnectToDatabase
    
    private async Task CreateDefaultSession(string userId)
    {
        string url = $"{db.firebaseUrl}MainSession/{userId}.json";
        // Include ID in the JSON body
        string json = JsonUtility.ToJson(new MainSessionData 
        { 
            id = userId,
            currentLevel = 1, 
            currentExp = 0, 
            lastActive = System.DateTime.Now.ToString() 
        });

        using (UnityWebRequest req = new UnityWebRequest(url, "PUT"))
        {
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(json);
            req.uploadHandler = new UploadHandlerRaw(bodyRaw);
            req.downloadHandler = new DownloadHandlerBuffer();
            req.SetRequestHeader("Content-Type", "application/json");
            var op = req.SendWebRequest();
            while (!op.isDone) await Task.Yield();
        }
    }

    private async Task DeleteSession(string sessionId)
    {
        string url = $"{db.firebaseUrl}MainSession/{sessionId}.json";
        using (UnityWebRequest req = UnityWebRequest.Delete(url))
        {
             var op = req.SendWebRequest();
             while (!op.isDone) await Task.Yield();
        }
    }
}
