using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-1000)]
public class DataController : MonoBehaviour
{
    public static DataController Instance;

    public System.Action OnDataLoaded;

    private static bool autoCreated = false;

    private ConnectToDatabase connector;
    public Dictionary<int, LevelData> allLevels = new Dictionary<int, LevelData>();

    // Cache pertanyaan dari Firebase
    private List<AnswerModel> firebaseQuestions = new List<AnswerModel>();

    // AUTO-SPAWN sebelum scene mulai
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void AutoCreate()
    {
        if (!autoCreated)
        {
            GameObject prefab = Resources.Load<GameObject>("Prefabs/DataController");
            if (prefab != null)
            {
                GameObject go = Instantiate(prefab);
                DontDestroyOnLoad(go);
            }
            else
            {
                // fallback kalau prefab belum ada
                GameObject go = new GameObject("DataController (Auto)");
                go.AddComponent<DataController>();
                DontDestroyOnLoad(go);
            }

            autoCreated = true;
        }
    }

    private void Awake()
    {
        // Singleton protection
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            connector = gameObject.AddComponent<ConnectToDatabase>();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private async void Start()
    {
        // 1. Fetch semua data soal dari Firebase
        if (connector != null)
        {
            var data = await connector.GetAllQuestions();
            if (data != null)
            {
                firebaseQuestions = data;
                Debug.Log($"[DataController] Loaded {firebaseQuestions.Count} questions from Firebase.");
            }
            else
            {
                Debug.LogWarning("[DataController] Failed to load from Firebase or empty. Using Dummy Data.");
            }
        }

        // 2. Load Level (Map data ke LevelData)
        for (int i = 1; i <= 3; i++)
        {
             LoadLevel(i);
        }

        // Beri sinyal bahwa semua data siap
        OnDataLoaded?.Invoke();
    }

    private void LoadLevel(int level)
    {
        // 1. Ambil Template Dummy (untuk Reward, Materi, dll)
        LevelData levelData = DummyData(level);

        if (levelData == null) return; // Level tidak valid

        // 2. Filter pertanyaan dari Firebase untuk level ini
        List<AnswerModel> levelQuestions = firebaseQuestions.FindAll(x => x.level == level);

        // 3. Jika ada data dari Firebase, override soal dummy
        if (levelQuestions.Count > 0)
        {
            levelData.soal.Clear(); // Hapus soal dummy
            
            foreach (var q in levelQuestions)
            {
                Soal newSoal = new Soal();
                newSoal.pertanyaan = q.pertanyaan;
                newSoal.opsi = new List<string>(q.opsi);
                newSoal.jawaban = q.jawaban; // Teks penuh
                // newSoal.abjad = q.abjad; // Jika Class Soal perlu diupdate nanti
                
                levelData.soal.Add(newSoal);
            }
            Debug.Log($"[DataController] Level {level} menggunakan data dari Firebase ({levelQuestions.Count} soal).");
        }
        else
        {
            Debug.Log($"[DataController] Level {level} menggunakan DUMMY data.");
        }

        allLevels[level] = levelData;
    }

        private LevelData DummyData(int level)
    {
        if (level == 1)
        {
            return new LevelData
            {
                level = 1,
                reward = 0, // Membangun perumahan kecil
                soal = new List<Soal>
                {
                    new Soal {
                        pertanyaan = "Manakah dari pernyataan berikut yang merupakan himpunan?",
                        opsi = new List<string>{
                            "Kumpulan siswa yang pandai",
                            "Kumpulan bilangan genap kurang dari 10",
                            "Kumpulan makanan yang enak",
                            "Kumpulan lagu yang bagus"
                        },
                        jawaban = "Kumpulan bilangan genap kurang dari 10"
                    },

                    new Soal {
                        pertanyaan = "Tuliskan anggota dari himpunan A = {bilangan prima kurang dari 10}",
                        opsi = new List<string>{
                            "{2, 3, 5, 7}",
                            "{1, 2, 3}",
                            "{3, 6, 9}",
                            "{5, 10, 15}"
                        },
                        jawaban = "{2, 3, 5, 7}"
                    },
                }
            };
        }

        if (level == 2)
        {
            return new LevelData
            {
                level = 2,
                reward = 1, // Membangun komplek gedung kecil
                soal = new List<Soal>
                {
                    new Soal {
                        pertanyaan = "Himpunan semesta U = {1,2,3,4,5,6,7,8}. Jika A = {2,4,6,8}, maka A’ adalah …",
                        opsi = new List<string>{
                            "{1,3,5,7}",
                            "{2,4,6,8}",
                            "{1,2,3,4}",
                            "{5,6,7,8}"
                        },
                        jawaban = "{1,3,5,7}"
                    },

                    new Soal {
                        pertanyaan = "Jika B = {a,b,c} maka himpunan kuasanya adalah …",
                        opsi = new List<string>{
                            "{∅, {a}, {b}, {c}, {a,b}, {a,c}, {b,c}, {a,b,c}}",
                            "{a, b, c}",
                            "{a, b}",
                            "{∅, a, b, c}"
                        },
                        jawaban = "{∅, {a}, {b}, {c}, {a,b}, {a,c}, {b,c}, {a,b,c}}"
                    }
                }
            };
        }

        if (level == 3)
        {
            return new LevelData
            {
                level = 3,
                reward = 2, // Membangun Sekolah
                soal = new List<Soal>
                {
                    new Soal {
                        pertanyaan = "A = {1,2,3,4}, B = {3,4,5,6}. A ∩ B adalah …",
                        opsi = new List<string>{
                            "{3,4}",
                            "{1,2}",
                            "{5,6}",
                            "{1,2,3,4}"
                        },
                        jawaban = "{3,4}"
                    },

                    new Soal {
                        pertanyaan = "A ∪ B dari himpunan di atas adalah …",
                        opsi = new List<string>{
                            "{1,2,3,4,5,6}",
                            "{3,4}",
                            "{1,2,5,6}",
                            "{1,3,5}"
                        },
                        jawaban = "{1,2,3,4,5,6}"
                    }
                }
            };
        }

        return null;
    }

}