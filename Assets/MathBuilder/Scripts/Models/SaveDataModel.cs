using System;

/// <summary>
/// Model untuk menyimpan data progres level per user
/// </summary>
[Serializable]
public class SaveDataModel
{
    public string userId;           // ID student
    public string sessionId;        // MainSession ID (sama dengan userId untuk student)
    public int level;               // Nomor level
    public bool isCompleted;        // Apakah level sudah diselesaikan
    public int score;               // Jumlah jawaban benar
    public int totalQuestions;      // Total soal di level ini
    public long completedAt;        // Unix timestamp saat menyelesaikan (0 jika belum selesai)
    public long lastPlayedAt;       // Unix timestamp terakhir bermain

    public SaveDataModel()
    {
        userId = "";
        sessionId = "";
        level = 0;
        isCompleted = false;
        score = 0;
        totalQuestions = 0;
        completedAt = 0;
        lastPlayedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    }

    public SaveDataModel(string userId, int level, int totalQuestions)
    {
        this.userId = userId;
        this.sessionId = userId; // Untuk student, sessionId = userId
        this.level = level;
        this.totalQuestions = totalQuestions;
        this.isCompleted = false;
        this.score = 0;
        this.completedAt = 0;
        this.lastPlayedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    }

    public void MarkCompleted(int score)
    {
        this.isCompleted = true;
        this.score = score;
        this.completedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        this.lastPlayedAt = this.completedAt;
    }
}
