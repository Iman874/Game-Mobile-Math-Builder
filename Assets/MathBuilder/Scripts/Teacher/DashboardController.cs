using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Linq;

public class DashboardController : MonoBehaviour
{
    [Header("UI Text")]
    public TextMeshProUGUI textTotalStudents;
    public TextMeshProUGUI textTotalLevels;
    public TextMeshProUGUI textStudentsLevel3;

    [Header("Controller")]
    public ConnectToDatabase connectToDatabase;

    private void Start()
    {
        if (connectToDatabase == null)
            connectToDatabase = FindObjectOfType<ConnectToDatabase>();
            
        RefreshData();
    }

    public async void RefreshData()
    {
        // 1. Reset Values to 0
        if(textTotalStudents != null) textTotalStudents.text = "0";
        if(textTotalLevels != null) textTotalLevels.text = "0";
        if(textStudentsLevel3 != null) textStudentsLevel3.text = "0"; // Default 0

        if (connectToDatabase == null) return;

        // 2. Count Students (Role == Student)
        var users = await connectToDatabase.GetAllUsers();
        if (users != null)
        {
            int studentCount = 0;
            foreach(var u in users)
            {
                if(u.role == "student") studentCount++;
            }
            if(textTotalStudents != null) textTotalStudents.text = studentCount.ToString();
        }

        // 3. Count Levels (Distinct Level in Questions)
        var questions = await connectToDatabase.GetAllQuestions();
        if (questions != null)
        {
            // Ambil unique level
            HashSet<int> uniqueLevels = new HashSet<int>();
            foreach(var q in questions)
            {
                uniqueLevels.Add(q.level);
            }
            if(textTotalLevels != null) textTotalLevels.text = uniqueLevels.Count.ToString();
        }
    }
}
