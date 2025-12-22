using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TableListManager : MonoBehaviour
{
    [Header("UI Components")]
    public TextMeshProUGUI textNoLevel;  
    public TextMeshProUGUI textPertanyaan;
    public TextMeshProUGUI textPilihan;  
    public TextMeshProUGUI textJawaban;  

    [Header("Buttons")]
    public Button btnEdit;
    public Button btnDelete;

    private AnswerModel myData;
    private TableSpawner spawner;

    // Method untuk inject data (mirip pattern TableRowTestUI)
    public void SetData(AnswerModel data, TableSpawner tableSpawner)
    {
        myData = data;
        spawner = tableSpawner;

        // 1. Format No Level: "{level} ({abjad})"
        if (!string.IsNullOrEmpty(data.abjad))
            textNoLevel.text = $"{data.level} ({data.abjad})";
        else
            textNoLevel.text = data.level.ToString();

        // 2. Pertanyaan
        textPertanyaan.text = data.pertanyaan;

        // 3. Pilihan
        if (data.opsi != null && data.opsi.Count > 0)
        {
            // Format: (A) Opsi1, (B) Opsi2, ...
            string[] formattedOps = new string[data.opsi.Count];
            char[] labels = { 'A', 'B', 'C', 'D', 'E' };
            
            for (int i = 0; i < data.opsi.Count; i++)
            {
                string label = (i < labels.Length) ? labels[i].ToString() : "?";
                formattedOps[i] = $"({label}) {data.opsi[i]}";
            }
            textPilihan.text = string.Join(", ", formattedOps);
        }
        else
        {
            textPilihan.text = "-";
        }

        // 4. Jawaban
        textJawaban.text = !string.IsNullOrEmpty(data.jawabanLabel) ? data.jawabanLabel : "?";

        // 5. Setup Action Buttons
        if (btnEdit != null)
        {
            btnEdit.onClick.RemoveAllListeners();
            btnEdit.onClick.AddListener(OnEdit);
        }

        if (btnDelete != null)
        {
            btnDelete.onClick.RemoveAllListeners();
            btnDelete.onClick.AddListener(OnDelete);
        }
    }

    public async void OnEdit()
    {
       if (spawner == null || spawner.connectToDatabase == null) return;
       
       // Ambil data terbaru dari DB
       AnswerModel data = await spawner.connectToDatabase.GetQuestionByLevelAndAbjad(myData.level, myData.abjad);
       
       if (data != null)
       {
           // Serahkan urusan UI ke Spawner (Controller)
           spawner.OpenEditWindow(data);
       }
       else
       {
           Debug.LogError("Data not found in DB!");
       }
    }

    public void OnDelete()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowConfirm($"Hapus data: {myData.level} {myData.abjad}?", () => 
            {
                if (spawner != null) spawner.DeleteData(myData.id);
            }, 
            () =>
            {
                Debug.Log("Cancel delete");
            });
        }
        else
        {
            // Fallback jika tidak ada UIManager
            // Buat UI Manager sendiri
            UIManager uiManager = new UIManager();
            uiManager.ShowConfirm($"Hapus data: {myData.level} {myData.abjad}?", () =>
            {
                if (spawner != null) spawner.DeleteData(myData.id);
            }, 
            () =>
            {
                Debug.Log("Cancel delete");
            });
        }
    }
}
