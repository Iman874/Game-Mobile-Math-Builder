using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Controller untuk mengelola unlock/lock status level berdasarkan SaveData
/// Menggunakan komponen LevelItem yang sudah ada di setiap level button
/// </summary>
public class LevelListController : MonoBehaviour
{
    [Header("Parent Container")]
    [Tooltip("Parent GameObject yang berisi semua LevelItem")]
    public Transform levelContainer;

    [Header("Database")]
    private ConnectToDatabase connectToDatabase;

    private Dictionary<int, SaveDataModel> userSaveData;
    private LevelItem[] levelItems;

    private async void Start()
    {
        // Wait a bit for LevelListGenerator to finish
        await System.Threading.Tasks.Task.Delay(500);

        // Find database connection
        connectToDatabase = FindObjectOfType<ConnectToDatabase>();

        // Find all LevelItem components
        if (levelContainer != null)
        {
            levelItems = levelContainer.GetComponentsInChildren<LevelItem>(true);
            Debug.Log($"[LevelListController] Found {levelItems.Length} LevelItem components in container");
        }
        else
        {
            levelItems = FindObjectsOfType<LevelItem>(true);
            Debug.Log($"[LevelListController] Found {levelItems.Length} LevelItem components (searched entire scene)");
        }

        if (levelItems == null || levelItems.Length == 0)
        {
            Debug.LogError("[LevelListController] No LevelItem components found! Make sure LevelListGenerator has run first.");
            return;
        }

        // Default: Lock semua level kecuali Level 1
        SetDefaultLockState();

        // Ambil SaveData dari database
        if (AuthManager.Instance != null && AuthManager.Instance.CurrentUser != null && connectToDatabase != null)
        {
            string userId = AuthManager.Instance.CurrentUser.id;
            userSaveData = await connectToDatabase.GetAllUserSaveData(userId);

            if (userSaveData != null && userSaveData.Count > 0)
            {
                Debug.Log($"[LevelListController] Loaded {userSaveData.Count} save data entries for user {userId}");
                UpdateLevelLockStates();
            }
            else
            {
                Debug.Log("[LevelListController] No save data found. Only Level 1 is unlocked.");
            }
        }
        else
        {
            Debug.LogWarning("[LevelListController] User not authenticated or no database connection.");
        }
    }

    /// <summary>
    /// Set default state: Lock semua level kecuali Level 1
    /// </summary>
    private void SetDefaultLockState()
    {
        foreach (var levelItem in levelItems)
        {
            if (levelItem == null) continue;

            if (levelItem.levelIndex == 1)
            {
                levelItem.SetUnlocked();
            }
            else
            {
                levelItem.SetLocked();
            }
        }
    }

    /// <summary>
    /// Update lock state berdasarkan SaveData
    /// Level unlock jika level sebelumnya sudah diselesaikan
    /// </summary>
    private void UpdateLevelLockStates()
    {
        foreach (var levelItem in levelItems)
        {
            if (levelItem == null) continue;

            int levelNumber = levelItem.levelIndex;

            if (levelNumber == 1)
            {
                // Level 1 selalu terbuka
                levelItem.SetUnlocked();
            }
            else
            {
                // Cek apakah level sebelumnya sudah diselesaikan
                int previousLevel = levelNumber - 1;

                if (userSaveData.ContainsKey(previousLevel))
                {
                    SaveDataModel previousSaveData = userSaveData[previousLevel];

                    if (previousSaveData.isCompleted)
                    {
                        // Level sebelumnya selesai → Unlock level ini
                        levelItem.SetUnlocked();
                        Debug.Log($"[LevelListController] Level {levelNumber} unlocked (Previous level completed)");
                    }
                    else
                    {
                        // Level sebelumnya belum selesai → Lock level ini
                        levelItem.SetLocked();
                        Debug.Log($"[LevelListController] Level {levelNumber} locked (Previous level not completed)");
                    }
                }
                else
                {
                    // Tidak ada SaveData untuk level sebelumnya → Lock level ini
                    levelItem.SetLocked();
                }
            }
        }
    }

    /// <summary>
    /// Public method untuk refresh level states (bisa dipanggil setelah menyelesaikan level)
    /// </summary>
    public async void RefreshLevelStates()
    {
        if (AuthManager.Instance != null && AuthManager.Instance.CurrentUser != null && connectToDatabase != null)
        {
            string userId = AuthManager.Instance.CurrentUser.id;
            userSaveData = await connectToDatabase.GetAllUserSaveData(userId);
            UpdateLevelLockStates();
            Debug.Log("[LevelListController] Level states refreshed");
        }
    }

    /// <summary>
    /// Called after LevelListGenerator finishes generating levels
    /// </summary>
    public async void RefreshAfterGenerate()
    {
        Debug.Log("[LevelListController] RefreshAfterGenerate called");

        // Re-find LevelItem components
        if (levelContainer != null)
        {
            levelItems = levelContainer.GetComponentsInChildren<LevelItem>(true);
            Debug.Log($"[LevelListController] Re-scanned: Found {levelItems.Length} LevelItem components");
        }
        else
        {
            levelItems = FindObjectsOfType<LevelItem>(true);
            Debug.Log($"[LevelListController] Re-scanned: Found {levelItems.Length} LevelItem components");
        }

        if (levelItems == null || levelItems.Length == 0)
        {
            Debug.LogError("[LevelListController] Still no LevelItem components found after generation!");
            return;
        }

        // Set default states
        SetDefaultLockState();

        // Fetch and apply SaveData
        if (AuthManager.Instance != null && AuthManager.Instance.CurrentUser != null && connectToDatabase != null)
        {
            string userId = AuthManager.Instance.CurrentUser.id;
            userSaveData = await connectToDatabase.GetAllUserSaveData(userId);

            if (userSaveData != null && userSaveData.Count > 0)
            {
                Debug.Log($"[LevelListController] Loaded {userSaveData.Count} save data entries");
                UpdateLevelLockStates();
            }
        }
    }
}
