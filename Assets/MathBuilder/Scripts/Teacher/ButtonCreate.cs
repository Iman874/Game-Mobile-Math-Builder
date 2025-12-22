using UnityEngine;
using TMPro;

public class ButtonCreate : MonoBehaviour
{
    [Header("UI References")]
    public TMP_InputField inputPertanyaan;
    public TMP_InputField inputOpsiA;
    public TMP_InputField inputOpsiB;
    public TMP_InputField inputOpsiC;
    public TMP_InputField inputOpsiD;
    public TMP_InputField inputJawaban;
    public TMP_InputField inputLevel;

    public TMP_InputField inputAbjad;

    [Header("Controller")]
    public CRUDTable crudTable;

    public async void OnCreate()
    {
        // 1. Validasi User Login & Role
        if (AuthManager.Instance == null || !AuthManager.Instance.CurrentUser.IsTeacher())
        {
            Debug.LogError("Akses ditolak: Hanya Teacher yang bisa membuat data.");
            UIManager.Instance.ShowError("Akses ditolak!");
            return;
        }

        // 2. Validasi Input
        if (string.IsNullOrEmpty(inputPertanyaan.text) ||
            string.IsNullOrEmpty(inputOpsiA.text) ||
            string.IsNullOrEmpty(inputOpsiB.text) ||
            string.IsNullOrEmpty(inputOpsiC.text) ||
            string.IsNullOrEmpty(inputOpsiD.text) ||
            string.IsNullOrEmpty(inputJawaban.text) ||
            string.IsNullOrEmpty(inputAbjad.text) ||
            string.IsNullOrEmpty(inputLevel.text))
        {
            Debug.LogError("Semua field harus diisi!");
            UIManager.Instance.ShowError("Semua field harus diisi!");
            return;
        }

        // 3. Generate Sequential ID
        int nextId = 1;
        
        // Cari ConnectToDatabase untuk cek data eksisting
        ConnectToDatabase connector = FindObjectOfType<ConnectToDatabase>();
        if (connector != null)
        {
            var allData = await connector.GetAllQuestions();
            if (allData != null && allData.Count > 0)
            {
                int maxId = 0;
                foreach (var item in allData)
                {
                    if (int.TryParse(item.id, out int idVal))
                    {
                        if (idVal > maxId) maxId = idVal;
                    }
                }
                nextId = maxId + 1;
            }
        }
        else
        {
            Debug.LogWarning("ConnectToDatabase not found, starting ID from 1.");
        }

        // 4. Buat Data Model
        AnswerModel newData = new AnswerModel();
        newData.id = nextId.ToString(); // Assign ID
        newData.pertanyaan = inputPertanyaan.text;
        
        // Simpan Opsi
        newData.opsi.Add(inputOpsiA.text);
        newData.opsi.Add(inputOpsiB.text);
        newData.opsi.Add(inputOpsiC.text);
        newData.opsi.Add(inputOpsiD.text);

        // Logic Jawaban A/B/C/D
        string abjadJawaban = inputJawaban.text.ToUpper().Trim();
        if (abjadJawaban != "A" && abjadJawaban != "B" && abjadJawaban != "C" && abjadJawaban != "D")
        {
            Debug.LogError("Jawaban tidak valid! Masukkan A, B, C, atau D.");
            UIManager.Instance.ShowError("Jawaban tidak valid! (A/B/C/D)");
            return;
        }
        newData.jawabanLabel = abjadJawaban;
        newData.jawaban = MapJawabanToText(abjadJawaban, newData.opsi);
        
        // Simpan Abjad Level
        newData.abjad = inputAbjad.text;
        if (string.IsNullOrEmpty(newData.abjad) || newData.abjad.Length > 1)
        {
            Debug.LogError("Abjad tidak valid!");
            UIManager.Instance.ShowError("Abjad tidak valid!");
            return;
        }

        if (int.TryParse(inputLevel.text, out int lvl))
        {
            newData.level = lvl;
        }
        else
        {
            newData.level = 1; // Default
        }

        // 5. Isi Metadata User
        newData.createdBy = AuthManager.Instance.CurrentUser.username;
        newData.editedBy = AuthManager.Instance.CurrentUser.username; // Awal create sama

        // 6. Kirim ke Database
        CreateAction(newData);
    }

    private string MapJawabanToText(string label, System.Collections.Generic.List<string> opsi)
    {
        if (opsi == null || opsi.Count < 4) return "";

        switch (label)
        {
            case "A": return opsi[0];
            case "B": return opsi[1];
            case "C": return opsi[2];
            case "D": return opsi[3];
            default: return ""; // Atau default ke opsi[0] jika invalid
        }
    }

    private async void CreateAction(AnswerModel data)
    {
        bool success = await crudTable.CreateData(data);
        if (success)
        {
            Debug.Log("Create Data Berhasil!");

            // Reset Input atau Login lain
            ResetInputs();
        }
    }

    public void ResetInputs()
    {
        inputPertanyaan.text = "";
        inputOpsiA.text = "";
        inputOpsiB.text = "";
        inputOpsiC.text = "";
        inputOpsiD.text = "";
        inputJawaban.text = "";
        inputLevel.text = "";
        if(inputAbjad != null) inputAbjad.text = "";
    }
}
