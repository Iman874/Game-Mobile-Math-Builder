using System.IO;
using UnityEngine;

public static class LogToFile
{
    static string dir = Application.persistentDataPath + "/logs/MathBuilder";
    static string path = Application.persistentDataPath + "/logs/MathBuilder/log.txt";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        // Pastikan foldernya ada
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        Application.logMessageReceived += WriteToFile;
    }

    static void WriteToFile(string log, string stack, LogType type)
    {
        File.AppendAllText(path,
            $"{System.DateTime.Now} [{type}] {log}\n");
    }
}
