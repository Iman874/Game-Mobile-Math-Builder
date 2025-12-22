using System;
using UnityEngine;

/// <summary>
/// Data class untuk session info
/// </summary>
[Serializable]
public class SessionData
{
    public string sessionId;
    public string userId;
    public string start;
    public string end;
    public int currentLevel; // Changed from 'level' to match ControllerLevel usage
}

public static class SessionManager
{
    private const string CURRENT_SESSION_KEY = "current_session";

    public static string StartSession()
    {
        string sessionId = System.Guid.NewGuid().ToString();
        PlayerPrefs.SetString(CURRENT_SESSION_KEY, sessionId);
        PlayerPrefs.SetString(sessionId + "_start", System.DateTime.Now.ToString());
        PlayerPrefs.Save();
        return sessionId;
    }

    public static string GetCurrentSessionId()
    {
        return PlayerPrefs.GetString(CURRENT_SESSION_KEY, "");
    }

    public static void UpdateMainSession(int level)
    {
        string sessionId = PlayerPrefs.GetString(CURRENT_SESSION_KEY);
        PlayerPrefs.SetString(sessionId + "_level", level.ToString());
        PlayerPrefs.Save();
    }

    public static void EndSession()
    {
        string sessionId = PlayerPrefs.GetString(CURRENT_SESSION_KEY);
        PlayerPrefs.SetString(sessionId + "_end", System.DateTime.Now.ToString());
        PlayerPrefs.Save();
    }

    public static bool IsSessionActive()
    {
        string sessionId = PlayerPrefs.GetString(CURRENT_SESSION_KEY);
        return !string.IsNullOrEmpty(sessionId);
    }

    public static SessionData GetSessionData()
    {
        string sessionId = PlayerPrefs.GetString(CURRENT_SESSION_KEY);
        
        // Parse level safely
        int level = 1;
        string levelStr = PlayerPrefs.GetString(sessionId + "_level", "1");
        if (!int.TryParse(levelStr, out level))
        {
            level = 1;
        }

        return new SessionData
        {
            sessionId = sessionId,
            userId = PlayerPrefs.GetString(sessionId + "_user", ""),
            start = PlayerPrefs.GetString(sessionId + "_start", ""),
            end = PlayerPrefs.GetString(sessionId + "_end", ""),
            currentLevel = level
        };
    }
}
