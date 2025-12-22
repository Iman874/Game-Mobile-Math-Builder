using UnityEngine;

public class start : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log(Application.persistentDataPath);

        // tes debug
        Debug.Log("Player started game");
        Debug.LogWarning("Low HP");
        Debug.LogError("Something failed");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
