using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// Singleton untuk koneksi ke Firebase Realtime Database.
/// Menyediakan method async untuk GET/POST/PUT/PATCH/DELETE.
/// </summary>
public class ConnectToDatabase : MonoBehaviour
{
    public static ConnectToDatabase Instance { get; private set; }

    // URL Firebase Realtime Database
    public string firebaseUrl = "https://mathbuilder-8971a-default-rtdb.firebaseio.com/";

    // Tidak lagi menggunakan baseUrl hardcoded untuk data level
    // private string baseUrl = "http://127.0.0.1:8000/api/get/data-level/";

    public async Task<List<AnswerModel>> GetAllQuestions()
    {
        if (string.IsNullOrEmpty(firebaseUrl))
        {
            Debug.LogWarning("[ConnectToDatabase] Firebase URL kosong.");
            return null;
        }

        string url = $"{firebaseUrl}soal.json";

        using (UnityWebRequest req = UnityWebRequest.Get(url))
        {
            var operation = req.SendWebRequest();

            while (!operation.isDone)
                await Task.Yield();

            if (req.result == UnityWebRequest.Result.Success)
            {
                string json = req.downloadHandler.text;
                // Parse JSON from Firebase
                return ParseFirebaseQuestions(json);
            }
            else
            {
                Debug.LogWarning($"[ConnectToDatabase] Gagal ambil data: {req.error}. Gunakan dummy.");
                return null;
            }
        }
    }

    private List<AnswerModel> ParseFirebaseQuestions(string json)
    {
        var list = new List<AnswerModel>();
        if (string.IsNullOrEmpty(json) || json == "{}" || json == "null") return list;

        string content = json.Trim();

        // CASE 1: JSON Array [...] (Terjadi jika ID sequential 0, 1, 2...)
        if (content.StartsWith("["))
        {
             // Parser untuk Array
             // Kita bisa manual split by "},{" atau gunakan wrapper jika yakin formatnya bersih
             // Approach manual loop simple untuk array objects
             int braceDepth = 0;
             int start = 0;
             for (int i = 0; i < content.Length; i++)
             {
                 if (content[i] == '{') 
                 {
                     if (braceDepth == 0) start = i;
                     braceDepth++;
                 }
                 else if (content[i] == '}')
                 {
                     braceDepth--;
                     if (braceDepth == 0)
                     {
                         // Found one object {...}
                         string segment = content.Substring(start, i - start + 1);
                         try 
                         {
                             AnswerModel data = JsonUtility.FromJson<AnswerModel>(segment);
                             if (data != null) list.Add(data);
                         }
                         catch {}
                     }
                 }
             }
        }
        // CASE 2: JSON Object {"1": {...}, "2": {...}}
        else
        {
            if (content.StartsWith("{")) content = content.Substring(1);
            if (content.EndsWith("}")) content = content.Substring(0, content.Length - 1);

            int braceDepth = 0;
            int lastSplitIndex = 0;

            for (int i = 0; i < content.Length; i++)
            {
                if (content[i] == '{') braceDepth++;
                else if (content[i] == '}') braceDepth--;

                // Split by comma at root level
                if (content[i] == ',' && braceDepth == 0)
                {
                    string segment = content.Substring(lastSplitIndex, i - lastSplitIndex);
                    ParseSegment(segment, list);
                    lastSplitIndex = i + 1;
                }
            }

            if (lastSplitIndex < content.Length)
            {
                string segment = content.Substring(lastSplitIndex);
                ParseSegment(segment, list);
            }
        }

        return list;
    }

    private void ParseSegment(string segment, List<AnswerModel> list)
    {
        int colonIndex = segment.IndexOf(':');
        if (colonIndex == -1) return;

        // Ambil Key (ID) untuk jaga-jaga jika di dalam object id null
        string keyRaw = segment.Substring(0, colonIndex).Trim();
        string key = keyRaw.Replace("\"", ""); // Remove quotes

        string valRaw = segment.Substring(colonIndex + 1).Trim();

        try
        {
            AnswerModel data = JsonUtility.FromJson<AnswerModel>(valRaw);
            
            if (data != null)
            {
                // FALLBACK: Jika data.id kosong, gunakan Key dari Firebase
                if (string.IsNullOrEmpty(data.id))
                {
                    data.id = key;
                }
                
                list.Add(data);
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("[ConnectToDatabase] Gagal parse item: " + e.Message);
        }
    }

    public async Task<AnswerModel> GetQuestionByLevelAndAbjad(int level, string abjad)
    {
        // Ambil data sesuai dengan level dan abjab
        var allQuestions = await GetAllQuestions();
        if (allQuestions == null) return null;
        
        AnswerModel data = allQuestions.Find(x => x.level == level && x.abjad == abjad);
        return data;
    }
    public async Task<List<UserData>> GetAllUsers()
    {
         if (string.IsNullOrEmpty(firebaseUrl)) return null;

         string url = $"{firebaseUrl}users.json";
         
         using (UnityWebRequest req = UnityWebRequest.Get(url))
         {
             var operation = req.SendWebRequest();
             while (!operation.isDone) await Task.Yield();

             if (req.result == UnityWebRequest.Result.Success)
             {
                 return ParseFirebaseUsers(req.downloadHandler.text);
             }
         }
         return null;
    }

    private List<UserData> ParseFirebaseUsers(string json)
    {
        var list = new List<UserData>();
        if (string.IsNullOrEmpty(json) || json == "{}" || json == "null") return list;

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
                ParseUserSegment(segment, list);
                lastSplitIndex = i + 1;
            }
        }

        if (lastSplitIndex < content.Length)
        {
            string segment = content.Substring(lastSplitIndex);
            ParseUserSegment(segment, list);
        }

        return list;
    }

    private void ParseUserSegment(string segment, List<UserData> list)
    {
        int colonIndex = segment.IndexOf(':');
        if (colonIndex == -1) return;

        // Extract Firebase key as user ID
        string keyRaw = segment.Substring(0, colonIndex).Trim();
        string key = keyRaw.Replace("\"", ""); // Remove quotes

        string valRaw = segment.Substring(colonIndex + 1).Trim();
        try
        {
            UserData data = JsonUtility.FromJson<UserData>(valRaw);
            if (data != null) 
            {
                // Set ID from Firebase key if not already set
                if (string.IsNullOrEmpty(data.id))
                {
                    data.id = key;
                }
                list.Add(data);
            }
        }
        catch {}
    }
    // --- User Progress Section (MainSession) ---

    public async Task<int> GetUserLevel(string userId)
    {
        if (string.IsNullOrEmpty(firebaseUrl) || string.IsNullOrEmpty(userId)) return 1;

        // Note: Sekarang mengambil dari table MainSession
        string url = $"{firebaseUrl}MainSession/{userId}.json";

        using (UnityWebRequest req = UnityWebRequest.Get(url))
        {
            var op = req.SendWebRequest();
            while (!op.isDone) await Task.Yield();

            if (req.result == UnityWebRequest.Result.Success)
            {
                // Parse object MainSession
                // Format: {"currentLevel": 1, ...}
                var json = req.downloadHandler.text;
                if (!string.IsNullOrEmpty(json) && json != "null")
                {
                    // Simple parsing or use a helper class
                    // Kita cari string "currentLevel":X
                    int idx = json.IndexOf("\"currentLevel\":");
                    if (idx != -1)
                    {
                        int start = idx + 15; // len of "currentLevel":
                        int end = json.IndexOf(",", start);
                        if (end == -1) end = json.IndexOf("}", start);
                        
                        if (end != -1)
                        {
                            string val = json.Substring(start, end - start).Trim();
                            if (int.TryParse(val, out int lvl)) return lvl;
                        }
                    }
                }
            }
        }
        return 1; // Default level 1
    }

    public async Task SetUserLevel(string userId, int level)
    {
        if (string.IsNullOrEmpty(firebaseUrl) || string.IsNullOrEmpty(userId)) return;

        string url = $"{firebaseUrl}MainSession/{userId}.json";
        // Kita simpan object { "currentLevel": X } use PATCH
        // Agar field lain (currentExp, lastActive) tidak hilang
        string json = $"{{\"currentLevel\":{level}}}";

        using (UnityWebRequest req = new UnityWebRequest(url, "PATCH")) 
        {
             byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(json);
             req.uploadHandler = new UploadHandlerRaw(bodyRaw);
             req.downloadHandler = new DownloadHandlerBuffer();
             req.SetRequestHeader("Content-Type", "application/json");
             
             var op = req.SendWebRequest();
             while (!op.isDone) await Task.Yield();
        }
    }

    // --- SaveData Section ---

    /// <summary>
    /// Get save data untuk level tertentu dari user tertentu
    /// </summary>
    public async Task<SaveDataModel> GetLevelSaveData(string userId, int level)
    {
        if (string.IsNullOrEmpty(firebaseUrl) || string.IsNullOrEmpty(userId)) return null;

        string url = $"{firebaseUrl}SaveData/{userId}/{level}.json";

        using (UnityWebRequest req = UnityWebRequest.Get(url))
        {
            var op = req.SendWebRequest();
            while (!op.isDone) await Task.Yield();

            if (req.result == UnityWebRequest.Result.Success)
            {
                string json = req.downloadHandler.text;
                if (!string.IsNullOrEmpty(json) && json != "null")
                {
                    SaveDataModel data = JsonUtility.FromJson<SaveDataModel>(json);
                    return data;
                }
            }
        }
        return null;
    }

    /// <summary>
    /// Simpan/update save data untuk level tertentu
    /// </summary>
    public async Task SaveLevelData(SaveDataModel saveData)
    {
        if (string.IsNullOrEmpty(firebaseUrl) || saveData == null) return;

        string url = $"{firebaseUrl}SaveData/{saveData.userId}/{saveData.level}.json";
        string json = JsonUtility.ToJson(saveData);

        using (UnityWebRequest req = new UnityWebRequest(url, "PUT"))
        {
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(json);
            req.uploadHandler = new UploadHandlerRaw(bodyRaw);
            req.downloadHandler = new DownloadHandlerBuffer();
            req.SetRequestHeader("Content-Type", "application/json");

            var op = req.SendWebRequest();
            while (!op.isDone) await Task.Yield();

            if (req.result == UnityWebRequest.Result.Success)
            {
                Debug.Log($"[ConnectToDatabase] SaveData saved for User {saveData.userId}, Level {saveData.level}");
            }
        }
    }

    /// <summary>
    /// Get semua save data dari user tertentu
    /// </summary>
    public async Task<Dictionary<int, SaveDataModel>> GetAllUserSaveData(string userId)
    {
        var result = new Dictionary<int, SaveDataModel>();
        if (string.IsNullOrEmpty(firebaseUrl) || string.IsNullOrEmpty(userId)) 
        {
            Debug.LogWarning("[ConnectToDatabase] GetAllUserSaveData: firebaseUrl or userId is empty");
            return result;
        }

        string url = $"{firebaseUrl}SaveData/{userId}.json";
        Debug.Log($"[ConnectToDatabase] Fetching SaveData from: {url}");

        using (UnityWebRequest req = UnityWebRequest.Get(url))
        {
            var op = req.SendWebRequest();
            while (!op.isDone) await Task.Yield();

            if (req.result == UnityWebRequest.Result.Success)
            {
                string json = req.downloadHandler.text;
                Debug.Log($"[ConnectToDatabase] SaveData JSON Response: {json}");

                if (!string.IsNullOrEmpty(json) && json != "null" && json != "{}")
                {
                    // Parse similar to other methods
                    result = ParseSaveDataDict(json);
                    Debug.Log($"[ConnectToDatabase] Parsed {result.Count} save data entries");
                }
                else
                {
                    Debug.Log("[ConnectToDatabase] SaveData JSON is empty or null");
                }
            }
            else
            {
                Debug.LogError($"[ConnectToDatabase] Failed to fetch SaveData: {req.error}");
            }
        }
        return result;
    }

    private Dictionary<int, SaveDataModel> ParseSaveDataDict(string json)
    {
        var dict = new Dictionary<int, SaveDataModel>();
        if (string.IsNullOrEmpty(json)) return dict;

        // Check if response is an array (starts with '[')
        string trimmed = json.Trim();
        if (trimmed.StartsWith("["))
        {
            Debug.Log("[ConnectToDatabase] Parsing SaveData as array");
            return ParseSaveDataArray(trimmed);
        }

        // Original object parsing logic
        string content = trimmed;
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
                ParseSaveDataSegment(segment, dict);
                lastSplitIndex = i + 1;
            }
        }

        if (lastSplitIndex < content.Length)
        {
            string segment = content.Substring(lastSplitIndex);
            ParseSaveDataSegment(segment, dict);
        }

        return dict;
    }

    private Dictionary<int, SaveDataModel> ParseSaveDataArray(string json)
    {
        var dict = new Dictionary<int, SaveDataModel>();
        
        // Remove array brackets
        string content = json.Trim();
        if (content.StartsWith("[")) content = content.Substring(1);
        if (content.EndsWith("]")) content = content.Substring(0, content.Length - 1);

        int braceDepth = 0;
        int lastSplitIndex = 0;
        int arrayIndex = 0;

        for (int i = 0; i < content.Length; i++)
        {
            if (content[i] == '{') braceDepth++;
            else if (content[i] == '}') braceDepth--;

            if (content[i] == ',' && braceDepth == 0)
            {
                string segment = content.Substring(lastSplitIndex, i - lastSplitIndex).Trim();
                ParseArrayElement(segment, dict, arrayIndex);
                lastSplitIndex = i + 1;
                arrayIndex++;
            }
        }

        // Parse last element
        if (lastSplitIndex < content.Length)
        {
            string segment = content.Substring(lastSplitIndex).Trim();
            ParseArrayElement(segment, dict, arrayIndex);
        }

        Debug.Log($"[ConnectToDatabase] Parsed array with {dict.Count} entries");
        return dict;
    }

    private void ParseArrayElement(string segment, Dictionary<int, SaveDataModel> dict, int index)
    {
        if (string.IsNullOrEmpty(segment) || segment == "null") return;

        try
        {
            SaveDataModel data = JsonUtility.FromJson<SaveDataModel>(segment);
            if (data != null)
            {
                // Use level from data itself, not array index
                dict[data.level] = data;
                Debug.Log($"[ConnectToDatabase] Parsed SaveData for Level {data.level}");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"[ConnectToDatabase] Failed to parse array element at index {index}: {e.Message}");
        }
    }

    private void ParseSaveDataSegment(string segment, Dictionary<int, SaveDataModel> dict)
    {
        int colonIndex = segment.IndexOf(':');
        if (colonIndex == -1) return;

        string keyRaw = segment.Substring(0, colonIndex).Trim();
        string key = keyRaw.Replace("\"", "");

        string valRaw = segment.Substring(colonIndex + 1).Trim();
        try
        {
            SaveDataModel data = JsonUtility.FromJson<SaveDataModel>(valRaw);
            if (data != null && int.TryParse(key, out int levelNum))
            {
                dict[levelNum] = data;
            }
        }
        catch { }
    }
}
