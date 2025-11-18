using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class ConnectToDatabase : MonoBehaviour
{
    private string baseUrl = "http://127.0.0.1:8000/api/get/data-level/";

    public async Task<string> GetLevelData(int level)
    {
        string url = baseUrl + level;

        using (UnityWebRequest req = UnityWebRequest.Get(url))
        {
            var operation = req.SendWebRequest();

            while (!operation.isDone)
                await Task.Yield();

            if (req.result == UnityWebRequest.Result.Success)
            {
                return req.downloadHandler.text;
            }
            else
            {
                Debug.LogWarning("Gagal konek server → pakai dummy lokal.");
                return null;
            }
        }
    }
}
