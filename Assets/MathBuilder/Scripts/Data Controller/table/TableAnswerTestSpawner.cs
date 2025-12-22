using UnityEngine;

public class TableAnswerTestSpawner : MonoBehaviour
{
    public Transform bodyContainer;     // parent BodyText
    public TableRowTestUI rowPrefab;    // prefab BodyText

    void Start()
    {
        // Row 1
        TableRowTestUI row1 = Instantiate(rowPrefab, bodyContainer);
        row1.SetData(
            "1",
            "Manakah dari pernyataan berikut yang merupakan himpunan?",
            "Kumpulan bilangan genap < 10",
            "A, B, C, D",
            "Lihat"
        );

        // Row 2
        TableRowTestUI row2 = Instantiate(rowPrefab, bodyContainer);
        row2.SetData(
            "2",
            "Tuliskan anggota dari himpunan A = {bilangan prima < 10}",
            "{2, 3, 5, 7}",
            "A, B, C, D",
            "Lihat"
        );

        // 🔹 MATIKAN DUMMY ROW (TEMPLATE)
        rowPrefab.gameObject.SetActive(false);
        
    }
}
