using Firebase;
using Firebase.Extensions;
using UnityEngine;

public class FirebaseTest : MonoBehaviour
{
    void Start()
    {
        FirebaseApp.CheckAndFixDependenciesAsync()
            .ContinueWithOnMainThread(task =>
            {
                if (task.Result == DependencyStatus.Available)
                {
                    Debug.Log("✅ Firebase TERHUBUNG");
                }
                else
                {
                    Debug.LogError("❌ Firebase GAGAL: " + task.Result);
                }
            });
    }
}
