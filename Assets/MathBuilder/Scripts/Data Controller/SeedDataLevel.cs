using System;
using System.Collections.Generic;
using UnityEngine;

public class SeedDataLevel : MonoBehaviour
{
    private CRUDTable crud;

    private bool alreadySeeded = false;

    private async void Start()
    {
        crud = FindObjectOfType<CRUDTable>();
        if (crud == null)
        {
            Debug.LogError("[SeedDataLevel] CRUDTable not found!");
            return;
        }

        if (alreadySeeded) return;
        alreadySeeded = true;

        List<AnswerModel> seedData = GenerateSeedQuestions();

        foreach (var q in seedData)
        {
            await crud.CreateData(q);
        }

        Debug.Log($"[SeedDataLevel] Seed selesai ({seedData.Count} soal)");
    }

    private List<AnswerModel> GenerateSeedQuestions()
    {
        var list = new List<AnswerModel>();
        int idCounter = 1;
        long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        // ================= LEVEL 1 =================
        list.Add(CreateSoal(idCounter++, 1,
            "Manakah berikut ini yang merupakan himpunan?",
            new List<string>{
                "Kumpulan siswa pintar",
                "Kumpulan bilangan genap kurang dari 10",
                "Kumpulan makanan enak",
                "Kumpulan lagu favorit"
            },
            "Kumpulan bilangan genap kurang dari 10",
            "A", now));

        list.Add(CreateSoal(idCounter++, 1,
            "Himpunan A = {bilangan prima kurang dari 10}. Anggotanya adalah …",
            new List<string>{
                "{1,2,3,5}",
                "{2,3,5,7}",
                "{2,4,6,8}",
                "{3,5,9}"
            },
            "{2,3,5,7}",
            "B", now));

        list.Add(CreateSoal(idCounter++, 1,
            "Yang **bukan** merupakan himpunan adalah …",
            new List<string>{
                "Kumpulan bilangan ganjil",
                "Kumpulan hewan berkaki empat",
                "Kumpulan siswa rajin",
                "Kumpulan huruf vokal"
            },
            "Kumpulan siswa rajin",
            "C", now));

        list.Add(CreateSoal(idCounter++, 1,
            "Himpunan kosong dilambangkan dengan …",
            new List<string>{
                "{0}",
                "{ }",
                "∅",
                "{∅}"
            },
            "∅",
            "D", now));

        list.Add(CreateSoal(idCounter++, 1,
            "Manakah contoh himpunan yang jelas?",
            new List<string>{
                "Kumpulan film menarik",
                "Kumpulan warna pelangi",
                "Kumpulan siswa pintar",
                "Kumpulan lagu enak"
            },
            "Kumpulan warna pelangi",
            "E", now));

        // ================= LEVEL 2 =================
        list.Add(CreateSoal(idCounter++, 2,
            "U = {1,2,3,4,5,6}, A = {2,4,6}. Komplemen A adalah …",
            new List<string>{
                "{1,3,5}",
                "{2,4,6}",
                "{1,2,3}",
                "{4,5,6}"
            },
            "{1,3,5}",
            "A", now));

        list.Add(CreateSoal(idCounter++, 2,
            "Jika A = {a,b}, maka himpunan kuasa A adalah …",
            new List<string>{
                "{a,b}",
                "{∅, a, b}",
                "{∅, {a}, {b}, {a,b}}",
                "{a, b, ab}"
            },
            "{∅, {a}, {b}, {a,b}}",
            "B", now));

        list.Add(CreateSoal(idCounter++, 2,
            "Jika B ⊂ A, artinya …",
            new List<string>{
                "B bukan bagian dari A",
                "B adalah bagian dari A",
                "A bagian dari B",
                "A = B"
            },
            "B adalah bagian dari A",
            "C", now));

        list.Add(CreateSoal(idCounter++, 2,
            "Himpunan semesta biasanya dilambangkan dengan …",
            new List<string>{
                "S",
                "U",
                "H",
                "∅"
            },
            "U",
            "D", now));

        list.Add(CreateSoal(idCounter++, 2,
            "Banyak anggota himpunan {a,b,c} adalah …",
            new List<string>{
                "1",
                "2",
                "3",
                "4"
            },
            "3",
            "E", now));

        // ================= LEVEL 3 =================
        list.Add(CreateSoal(idCounter++, 3,
            "A = {1,2,3}, B = {3,4,5}. A ∩ B adalah …",
            new List<string>{
                "{3}",
                "{1,2}",
                "{4,5}",
                "{1,2,3}"
            },
            "{3}",
            "A", now));

        list.Add(CreateSoal(idCounter++, 3,
            "A ∪ B dari soal sebelumnya adalah …",
            new List<string>{
                "{1,2,3,4,5}",
                "{3}",
                "{1,2,4,5}",
                "{2,3,4}"
            },
            "{1,2,3,4,5}",
            "B", now));

        list.Add(CreateSoal(idCounter++, 3,
            "Selisih A − B adalah …",
            new List<string>{
                "{1,2}",
                "{3}",
                "{4,5}",
                "{1,2,3}"
            },
            "{1,2}",
            "C", now));

        list.Add(CreateSoal(idCounter++, 3,
            "Jika A ⊂ B dan B ⊂ C, maka …",
            new List<string>{
                "A ⊂ C",
                "C ⊂ A",
                "A = C",
                "B ⊂ A"
            },
            "A ⊂ C",
            "D", now));

        list.Add(CreateSoal(idCounter++, 3,
            "Operasi yang menghasilkan anggota sama dari dua himpunan disebut …",
            new List<string>{
                "Gabungan",
                "Irisan",
                "Selisih",
                "Komplemen"
            },
            "Irisan",
            "E", now));

        return list;
    }

    private AnswerModel CreateSoal(
        int id,
        int level,
        string pertanyaan,
        List<string> opsi,
        string jawaban,
        string abjad,
        long timestamp)
    {
        // Otomatis cari index jawaban untuk jawabanLabel (A/B/C/D)
        int index = opsi.IndexOf(jawaban);
        string key = "?";
        if (index >= 0) key = ((char)('A' + index)).ToString();

        return new AnswerModel
        {
            id = id.ToString(),
            level = level,
            pertanyaan = pertanyaan,
            opsi = opsi,
            jawaban = jawaban,
            jawabanLabel = key, // Calculated
            abjad = abjad,      // From argument
            createdBy = "seed",
            editedBy = "seed",
            createdAt = timestamp,
            updatedAt = timestamp
        };
    }

    
}
