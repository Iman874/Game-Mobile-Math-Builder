using UnityEngine;

public static class AnswerSave
{
    public static void SaveAnswer(int soalIndex, int userChoice)
    {
        string sessionId = SessionManager.GetCurrentSessionId();
        string userId = GameSave.GetOrCreateUserID();

        string answerId = $"answer_{userId}_{sessionId}_{soalIndex}";

        PlayerPrefs.SetString(answerId + "_session", sessionId);
        PlayerPrefs.SetInt(answerId + "_soal", soalIndex);
        PlayerPrefs.SetInt(answerId + "_choice", userChoice);

        PlayerPrefs.Save();
    }
}
