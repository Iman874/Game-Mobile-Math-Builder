using UnityEngine;
using Firebase;
using Firebase.Database;
using Firebase.Extensions;

public class FirebaseRealtimeTest : MonoBehaviour
{
    void Start()
    {
        // STEP 1: cek dependency Firebase
        FirebaseApp.CheckAndFixDependenciesAsync()
            .ContinueWithOnMainThread(task =>
            {
                if (task.Result == DependencyStatus.Available)
                {
                    Debug.Log("✅ Firebase dependency OK");

                    // STEP 2: kirim data ke Realtime Database
                    TestWriteDatabase();
                }
                else
                {
                    Debug.LogError("❌ Firebase dependency ERROR: " + task.Result);
                }
            });
    }

    void TestWriteDatabase()
    {
        DatabaseReference dbRef = FirebaseDatabase.DefaultInstance.RootReference;

        dbRef.Child("unity_test")
             .SetValueAsync("Hello from Unity 🚀")
             .ContinueWithOnMainThread(task =>
             {
                 if (task.IsCompleted)
                 {
                     Debug.Log("🎉 DATA BERHASIL DIKIRIM KE FIREBASE");
                 }
                 else
                 {
                     Debug.LogError("❌ GAGAL KIRIM DATA: " + task.Exception);
                 }
             });
    }
}
