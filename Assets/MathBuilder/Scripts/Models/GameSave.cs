using UnityEngine;

public static class GameSave
{
    public static string USER_ID_KEY = "user_id";

    public static string GetOrCreateUserID()
    {
        if (!PlayerPrefs.HasKey(USER_ID_KEY))
        {
            string id = "user_" +
                System.DateTime.Now.ToString("ssmmHHddMMyyyy");

            PlayerPrefs.SetString(USER_ID_KEY, id);
            PlayerPrefs.Save();
        }
        return PlayerPrefs.GetString(USER_ID_KEY);
    }
}
