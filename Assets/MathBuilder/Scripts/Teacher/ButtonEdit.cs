using UnityEngine;
using TMPro;

public class ButtonEdit : MonoBehaviour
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
    
    public static ButtonEdit Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Debug.LogWarning($"[ButtonEdit] More than one ButtonEdit detected on {gameObject.name}. Destroying duplicate.");
            Destroy(this); // Optional: Or just warning
        }
    }

    // Data yang sedang diedit (private, di-set saat tombol edit row diklik)
    private AnswerModel currentEditingData;

    // Method ini dipanggil untuk mengisi form dengan data yang akan diedit
    public void SetDataToEdit(AnswerModel data)
    {
        currentEditingData = data;

        inputPertanyaan.text = data.pertanyaan;
        
        // Asumsi data.opsi punya minimal 4 item
        if (data.opsi.Count > 0) inputOpsiA.text = data.opsi[0];
        if (data.opsi.Count > 1) inputOpsiB.text = data.opsi[1];
        if (data.opsi.Count > 2) inputOpsiC.text = data.opsi[2];
        if (data.opsi.Count > 3) inputOpsiD.text = data.opsi[3];

        // Tampilkan Jawaban Label (A/B/C/D) jika ada
        inputJawaban.text = !string.IsNullOrEmpty(data.jawabanLabel) ? data.jawabanLabel : "";
        
        inputLevel.text = data.level.ToString();
        
        if(inputAbjad != null) inputAbjad.text = data.abjad;
    }

    public void OnEdit()
    {
        if (currentEditingData == null)
        {
            Debug.LogError("Tidak ada data yang diedit!");
            return;
        }

        // 1. Validasi User Login & Role
        if (AuthManager.Instance == null || !AuthManager.Instance.CurrentUser.IsTeacher())
        {
            Debug.LogError("Akses ditolak: Hanya Teacher yang bisa mengedit data.");
            UIManager.Instance.ShowError("Akses ditolak");
            return;
        }

        // 2. Update Data Model dari Input
        currentEditingData.pertanyaan = inputPertanyaan.text;
        
        currentEditingData.opsi.Clear();
        currentEditingData.opsi.Add(inputOpsiA.text);
        currentEditingData.opsi.Add(inputOpsiB.text);
        currentEditingData.opsi.Add(inputOpsiC.text);
        currentEditingData.opsi.Add(inputOpsiD.text);

        // Logic Jawaban A/B/C/D
        string abjadJawaban = inputJawaban.text.ToUpper().Trim();
        if (abjadJawaban != "A" && abjadJawaban != "B" && abjadJawaban != "C" && abjadJawaban != "D")
        {
            Debug.LogError("Jawaban tidak valid! Masukkan A, B, C, atau D.");
            UIManager.Instance.ShowError("Jawaban tidak valid! (A/B/C/D)"); // Optional if UIManager accessible
            return;
        }

        currentEditingData.jawabanLabel = abjadJawaban;
        currentEditingData.jawaban = MapJawabanToText(abjadJawaban, currentEditingData.opsi);
        
        // Simpan Abjad Level
        currentEditingData.abjad = inputAbjad.text;

        if (int.TryParse(inputLevel.text, out int lvl))
        {
            currentEditingData.level = lvl;
        }

        // 3. Isi Metadata User
        currentEditingData.editedBy = AuthManager.Instance.CurrentUser.username;

        // 4. Kirim Update ke Database
        UpdateAction(currentEditingData);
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

    private async void UpdateAction(AnswerModel data)
    {
        bool success = await crudTable.UpdateData(data);
        if (success)
        {
            Debug.Log("Update Data Berhasil!");
            // Logic setelah sukses, misal tutup window edit
        }
    }
}
