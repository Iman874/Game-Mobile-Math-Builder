using TMPro;
using UnityEngine;

public class TableRowTestUI : MonoBehaviour
{
    public TMP_Text colNo;
    public TMP_Text colPertanyaan;
    public TMP_Text colJawaban;
    public TMP_Text colPilihan;
    public TMP_Text colAksi;

    public void SetData(
        string no,
        string pertanyaan,
        string jawaban,
        string pilihan,
        string aksi
    )
    {
        colNo.text = no;
        colPertanyaan.text = pertanyaan;
        colJawaban.text = jawaban;
        colPilihan.text = pilihan;
        colAksi.text = aksi;
    }
    
}
