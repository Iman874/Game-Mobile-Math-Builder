using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class CRUDTable : MonoBehaviour
{
    private string firebaseUrl;

    private void Start()
    {
        // Ambil URL dari ConnectToDatabase
        var db = FindObjectOfType<ConnectToDatabase>();
        if (db != null)
        {
            firebaseUrl = db.firebaseUrl;
        }
        else
        {
            Debug.LogError("[CRUDTable] ConnectToDatabase not found!");
        }
    }

    public async Task<bool> CreateData(AnswerModel data)
    {
        if (string.IsNullOrEmpty(firebaseUrl)) return false;

        // Path ke collection 'soal/{id}' agar ID konsisten
        // Pastikan data.id sudah diisi sebelum masuk sini
        if (string.IsNullOrEmpty(data.id))
        {
             Debug.LogError("[CRUDTable] CreateData failed: ID is empty!");
             return false;
        }

        string url = $"{firebaseUrl}soal/{data.id}.json";

        string json = JsonUtility.ToJson(data);
    

        // Gunakan PUT agar create data di key spesifik (ID), bukan random key
        using (UnityWebRequest www = new UnityWebRequest(url, "PUT"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
            www.uploadHandler = new UploadHandlerRaw(bodyRaw);
            www.downloadHandler = new DownloadHandlerBuffer();
            www.SetRequestHeader("Content-Type", "application/json");

            var operation = www.SendWebRequest();
            while (!operation.isDone) await Task.Yield();

            if (www.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("Data Created Successfully");
                return true;
            }
            else
            {
                Debug.LogError($"Create Data Failed: {www.error}");
                return false;
            }
        }
    }

    public async Task<bool> UpdateData(AnswerModel data)
    {
        if (string.IsNullOrEmpty(firebaseUrl) || string.IsNullOrEmpty(data.id)) return false;

        // Update spesifik ID
        string url = $"{firebaseUrl}soal/{data.id}.json";
        
        // Update timestamp
        data.updatedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        string json = JsonUtility.ToJson(data);

        using (UnityWebRequest www = new UnityWebRequest(url, "PUT"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
            www.uploadHandler = new UploadHandlerRaw(bodyRaw);
            www.downloadHandler = new DownloadHandlerBuffer();
            www.SetRequestHeader("Content-Type", "application/json");

            var operation = www.SendWebRequest();
            while (!operation.isDone) await Task.Yield();

            if (www.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("Data Updated Successfully");
                return true;
            }
            else
            {
                Debug.LogError($"Update Data Failed: {www.error}");
                return false;
            }
        }
    }

    public async Task<bool> DeleteData(string id)
    {
         if (string.IsNullOrEmpty(firebaseUrl) || string.IsNullOrEmpty(id)) return false;

         string url = $"{firebaseUrl}soal/{id}.json";

         using (UnityWebRequest www = UnityWebRequest.Delete(url))
         {
             var operation = www.SendWebRequest();
             while (!operation.isDone) await Task.Yield();

             if (www.result == UnityWebRequest.Result.Success)
             {
                 Debug.Log("Data Deleted Successfully");
                 return true;
             }
             else
             {
                 Debug.LogError($"Delete Data Failed: {www.error}");
                 return false;
             }
         }
    }
}
