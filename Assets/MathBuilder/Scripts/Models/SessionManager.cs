using UnityEngine;

public static class SessionManager
{
    public static string CURRENT_SESSION_KEY = "current_session";

    public static string StartSession()
    {
        string userId = GameSave.GetOrCreateUserID();
        string sessionId = "session_" + userId + "_" 
            + System.DateTime.Now.ToString("ssmmHHddMMyyyy");

        PlayerPrefs.SetString(CURRENT_SESSION_KEY, sessionId);
        PlayerPrefs.SetString(sessionId + "_user", userId);
        PlayerPrefs.SetString(sessionId + "_start", System.DateTime.Now.ToString());

        PlayerPrefs.Save();
        return sessionId;
    }

    public static void EndSession()
    {
        string sessionId = PlayerPrefs.GetString(CURRENT_SESSION_KEY);
        PlayerPrefs.SetString(sessionId + "_end", System.DateTime.Now.ToString());
        PlayerPrefs.Save();
    }
}
