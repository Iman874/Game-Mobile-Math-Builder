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
        for (int i = 1; i <= 3; i++)
        {
            await LoadLevel(i);
        }

        // Beri sinyal bahwa semua data siap
        OnDataLoaded?.Invoke();
    }

    private async System.Threading.Tasks.Task LoadLevel(int level)
    {
        string result = await connector.GetLevelData(level);

        if (string.IsNullOrEmpty(result))
            allLevels[level] = DummyData(level);
        else
            allLevels[level] = JsonUtility.FromJson<LevelData>(result);
    }

        private LevelData DummyData(int level)
    {
        if (level == 1)
        {
            return new LevelData
            {
                level = 1,
                reward = "Membangun perumahan kecil",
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
                reward = "Membangun komplek gedung kecil",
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
                reward = "Membangun Sekolah",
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