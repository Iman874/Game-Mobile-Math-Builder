using System;
using System.Collections.Generic;

[Serializable]
public class AnswerModel
{
    public string id;           // Unique ID dari Firebase
    public string pertanyaan;
    public List<string> opsi;   // Pilihan jawaban
    public string jawaban;      // Jawaban benar (Text Penuh)
    public int level;

    // UI Fields
    public string abjad;        // A/B/C...
    public string jawabanLabel; // A/B/C/D

    // Metadata User
    public string createdBy;    // Username/ID pembuat
    public string editedBy;     // Username/ID pengedit terakhir
    public long createdAt;      // Timestamp
    public long updatedAt;      // Timestamp

    public AnswerModel()
    {
        opsi = new List<string>();
        createdAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        updatedAt = createdAt;
    }
}
