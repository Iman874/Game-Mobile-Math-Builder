using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Soal
{
    public string pertanyaan;
    public List<string> opsi;   // kalau soal pilihan ganda; boleh null untuk soal isian
    public string jawaban;
}

[Serializable]
public class LevelData
{
    public int level;
    public string reward;
    public string materi;
    public List<Soal> soal = new List<Soal>();
}
