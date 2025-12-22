using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class ControllerLevel : MonoBehaviour
{
    [Header("Root Template")]
    public GameObject levelTemplate;
    private FadeUI fade;

    [Header("Number Section")]
    public TextMeshProUGUI numberText;
    public TextMeshProUGUI partHeader;
    public TextMeshProUGUI partNo;

    [Header("Question")]
    public TextMeshProUGUI questionText;

    [Header("Choices")]
    public TextMeshProUGUI[] choiceTexts;   // size 4
    public GameObject[] choiceObjects;      // ButtonChoice objects
    public Color defaultColor = Color.white;
    public Color selectedColor = Color.green;

    [Header("Navigation")]
    public GameObject buttonNext;
    public GameObject buttonPrev;
    public TextMeshProUGUI nextButtonText;
    public TextMeshProUGUI prevButtonText;

    [Header("Next Level Button")]
    public GameObject buttonNextLevel;           // panel atau button
    public TextMeshProUGUI nextLevelText;        // teks di tombol

    [Header("Button Main Menu")]
    public GameObject buttonMainMenu;           // panel atau button
    public TextMeshProUGUI mainMenuText;        // teks di tombol

    [Header("Reward Objects")]
    public GameObject citySmall;      // reward ketika lulus
    public GameObject rewardLevel1;   // City → Small Housing
    public GameObject rewardLevel2;   // Small Building Complex
    public GameObject rewardLevel3;   // School

    [Header("Reward Animation")]
    public float cityDelay = 2f;     // berapa lama city ditampilkan dulu
    public float fadeDuration = 1f;  // durasi fade tiap object

    [Header("Movement Object Reward_1")]
    public float moveDistanceX_1 = 2f;   // jarak yang akan digeser (unit)
    public float moveDuration_1 = 0.5f;  // durasi perpindahan (detik)
    
    [Header("Movement Object Reward_2")]
    public float moveDistanceX_2 = 2f;   // jarak yang akan digeser (unit)
    public float moveDuration_2 = 0.5f;  // durasi perpindahan (detik)

    [Header("Movement Object Reward_3")]
    public float moveDistanceX_3 = 2f;     // jarak yang akan digeser (unit)
    public float moveDuration_3 = 0.5f;    // durasi perpindahan

    // Internal State
    private int currentLevel = 1;
    private List<int> userAnswers = new List<int>();
    private List<Soal> soalList;
    private int index = 0;
    private int chosenAnswer = -1;  // -1 = belum memilih

    private bool cityShown = false;
    private bool reward1Shown = false;
    private bool reward2Shown = false;
    private bool reward3Shown = false;

    // Corect Answer Checking
    private bool[] isCorrect;
    private bool fixingWrong = false;


    
    // Dependencies
    private ConnectToDatabase connectToDatabase;

    private void Start()
    {
        // Cari dependencies
        connectToDatabase = FindObjectOfType<ConnectToDatabase>();

        // Saat start, pastikan semua reward dan city dalam keadaan non-aktif
        citySmall.SetActive(false);
        rewardLevel1.SetActive(false);
        rewardLevel2.SetActive(false);
        rewardLevel3.SetActive(false);

        // Nonaktifkan level template terlebih dahulu
        levelTemplate.SetActive(false);

        // Fix Null Fade
        fade = levelTemplate.GetComponent<FadeUI>();
        if (fade == null)
            fade = levelTemplate.AddComponent<FadeUI>();

        if (fade.canvasGroup == null)
        {
            CanvasGroup cg = levelTemplate.GetComponent<CanvasGroup>();
            if (cg == null)
                cg = levelTemplate.AddComponent<CanvasGroup>();

            fade.canvasGroup = cg;
        }

        StartCoroutine(InitWhenReady());
    }

    private IEnumerator InitWhenReady()
    {
        // 1. Tunggu DataController siap
        while (DataController.Instance == null || !DataController.Instance.allLevels.ContainsKey(1))
            yield return null;

        // 2. Ambil level dari PlayerPrefs (yang di-set oleh LevelItem saat klik)
        currentLevel = PlayerPrefs.GetInt("current_level", 1);
        Debug.Log($"[ControllerLevel] Loading level {currentLevel} from PlayerPrefs");

        // 3. Update SessionManager dengan level ini
        if (SessionManager.IsSessionActive())
        {
            SessionManager.UpdateMainSession(currentLevel);
        }
        else
        {
            SessionManager.StartSession();
            SessionManager.UpdateMainSession(currentLevel);
        }

        // 3. Validasi: Apakah Level ini ada datanya?
        if (!DataController.Instance.allLevels.ContainsKey(currentLevel))
        {
            Debug.LogError($"Level {currentLevel} tidak ditemukan di Database/DataController!");
            
            if (UIManager.Instance != null)
                UIManager.Instance.ShowError($"Maaf, Level {currentLevel} belum tersedia.");
            else
            {
                // Pastikan instance UIManager ada
                UIManager uiManager = FindObjectOfType<UIManager>();
                if (uiManager != null)
                    uiManager.ShowError($"Maaf, Level {currentLevel} belum tersedia.");
                else
                    Debug.LogError($"UIManager tidak ditemukan!");
            }
            
            yield break; // Stop, jangan load level
        }

        LoadLevel(currentLevel);
        UpdateUI(currentLevel);

        // Pastikan Question Template aktif
        levelTemplate.SetActive(true);
    }

    public void LoadLevel(int level)
    {
        soalList = DataController.Instance.allLevels[level].soal;

        isCorrect = new bool[soalList.Count];
        userAnswers = new List<int>(new int[soalList.Count]);

        // reset jawaban
        for (int i = 0; i < userAnswers.Count; i++)
            userAnswers[i] = -1;
    }

    public void NextQuestion()
    {
        if (chosenAnswer == -1)
            return;

        // simpan jawaban
        userAnswers[index] = chosenAnswer;
        AnswerSave.SaveAnswer(index, chosenAnswer);

        // cek benar / salah
        CheckAnswerForCurrent();

        // ==========================
        // MODE PERBAIKAN (FIX WRONG)
        // ==========================
        if (fixingWrong)
        {
            // cek semua benar?
            // cek semua benar?
            // bool allCorrectNow = true;

            for (int i = 0; i < isCorrect.Length; i++)
            {
                if (!isCorrect[i])
                {
                    // allCorrectNow = false;
                    StartCoroutine(RestartWrongQuestion(i));
                    return;
                }
            }

            // kalau sudah benar semua
            fixingWrong = false;
            StartCoroutine(ShowRewardForLevel(currentLevel));
            return;
        }


        // ==========================
        // MODE NORMAL
        // ==========================
        if (index < soalList.Count - 1)
        {
            index++;
            chosenAnswer = -1;
            StartCoroutine(Transition());
            return;
        }


        // kalau sudah sampai di selesai → cek salah
        int wrongIndex = -1;

        for (int i = 0; i < isCorrect.Length; i++)
        {
            if (!isCorrect[i])
            {
                wrongIndex = i;
                break;
            }
        }

        if (wrongIndex != -1)
        {
            fixingWrong = true;
            StartCoroutine(RestartWrongQuestion(wrongIndex));
            return;
        }

        // semua benar
        StartCoroutine(ShowRewardForLevel(currentLevel));
    }

    private IEnumerator RestartWrongQuestion(int wrongIndex)
    {
        Debug.Log("Ulangi soal salah: " + (wrongIndex + 1));
        
        fixingWrong = true;

        yield return fade.FadeOut();

        // pindah ke soal salah
        index = wrongIndex;

        // reset jawaban soal yang salah saja
        userAnswers[index] = -1;
        isCorrect[index] = false;
        chosenAnswer = -1;

        // tampilkan UI soal
        UpdateUI(currentLevel);

        // tampilkan tombol prev/next sesuai kondisi index
        buttonPrev.SetActive(index > 0);
        buttonNext.SetActive(true);     // <- WAJIB agar user bisa lanjut lagi!

        ResetChoiceColors();

        yield return fade.FadeIn();
    }

    public void GoToNextLevel()
    {
        currentLevel++;

        // Jika sudah melewati level terakhir
        if (!DataController.Instance.allLevels.ContainsKey(currentLevel))
        {
            Debug.Log("Semua level selesai!");
            SessionManager.EndSession();  // <<< CATAT WAKTU SELESAI GAME
            
            // Pindah ke scene lain
            FindFirstObjectByType<GoToScene>()?.GoToSceneName();

            return;
        }

        // Nonaktifkan tombol
        buttonNextLevel.SetActive(false);

        // Reset data level
        index = 0;
        chosenAnswer = -1;
        userAnswers.Clear();

        // Template aktif kembali
        levelTemplate.SetActive(true);

        // Fade in template
        StartCoroutine(StartNewLevel());
    }

    // Go to Main Menu
    public void GoToMainMenu()
    {
        string sceneName = "MainMenuLevel";
        // pindah langsung ke Scene
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);

        SessionManager.EndSession();
    }


    private IEnumerator StartNewLevel()
    {
        levelTemplate.SetActive(true);
        yield return fade.FadeIn();

        LoadLevel(currentLevel);
        UpdateUI(currentLevel);

        // Reset pilihan warna
        ResetChoiceColors();
    }

    public void PrevQuestion()
    {
        if (index > 0)
        {
            index--;
            chosenAnswer = -1;
            StartCoroutine(Transition());
        }
    }

    private IEnumerator Transition()
    {
        yield return fade.FadeOut();
        UpdateUI(currentLevel);
        yield return fade.FadeIn();
    }

    private void UpdateUI(int level = 1)
    {
        Soal s = soalList[index];

        numberText.text = (level).ToString();
        partHeader.text = "BAGIAN";
        partNo.text = ((char)('A' + index)).ToString();

        questionText.text = s.pertanyaan;

        for (int i = 0; i < 4; i++)
        {
            choiceTexts[i].text = s.opsi != null && s.opsi.Count > i
                                  ? s.opsi[i]
                                  : "-";
        }

         // Navigation
        buttonPrev.SetActive(index > 0);

        if (index == soalList.Count - 1)
            nextButtonText.text = "SELESAI";
        else
            nextButtonText.text = "SELANJUTNYA";

        buttonNext.SetActive(true);
        ResetChoiceColors();
    }

    private void CheckAnswerForCurrent()
    {
        string chosen = soalList[index].opsi[userAnswers[index]];
        string correct = soalList[index].jawaban;

        if (chosen == correct)
        {
            isCorrect[index] = true;
            Debug.Log("Jawaban benar untuk soal " + (index + 1));
        }
        else
        {
            isCorrect[index] = false;
            Debug.Log("Jawaban salah untuk soal " + (index + 1));
        }
    }

    private IEnumerator RestartLevel(int wrongIndex)
    {
        Debug.Log("Jawaban salah → kembali ke soal " + (wrongIndex + 1));

        // Fade out template
        yield return fade.FadeOut();

        // Reset jawaban
        chosenAnswer = -1;
        userAnswers.Clear();

        // Restart dari soal yang salah
        index = wrongIndex;

        // Update UI
        UpdateUI(currentLevel);

        // Fade in
        yield return fade.FadeIn();
    }


    private IEnumerator ShowRewardForLevel(int level)
    {
        Debug.Log("Menampilkan reward level " + level);

        // === SAVE DATA: Level Completion ===
        if (AuthManager.Instance != null && AuthManager.Instance.CurrentUser != null && connectToDatabase != null)
        {
            string userId = AuthManager.Instance.CurrentUser.id;
            
            // Hitung score (jumlah jawaban benar)
            int score = 0;
            for (int i = 0; i < isCorrect.Length; i++)
            {
                if (isCorrect[i]) score++;
            }

            // Buat SaveData untuk level ini
            SaveDataModel saveData = new SaveDataModel(userId, level, soalList.Count);
            saveData.MarkCompleted(score);

            // Simpan ke database
            var saveTask = connectToDatabase.SaveLevelData(saveData);
            yield return new WaitUntil(() => saveTask.IsCompleted);

            // Update MainSession jika ini level baru (first-time completion)
            // Ambil current level dari MainSession
            var getLevelTask = connectToDatabase.GetUserLevel(userId);
            yield return new WaitUntil(() => getLevelTask.IsCompleted);
            int mainSessionLevel = getLevelTask.Result;

            // Jika level yang diselesaikan adalah current level di MainSession, maju ke level berikutnya
            if (level == mainSessionLevel)
            {
                int nextLevel = level + 1;
                Debug.Log($"[ControllerLevel] First-time completion of Level {level}. Advancing MainSession to Level {nextLevel}");
                
                var updateTask = connectToDatabase.SetUserLevel(userId, nextLevel);
                yield return new WaitUntil(() => updateTask.IsCompleted);
            }
            else
            {
                Debug.Log($"[ControllerLevel] Replaying Level {level}. MainSession remains at Level {mainSessionLevel}");
            }
        }
        else 
        {
            Debug.Log("[ControllerLevel] User is not authenticated or no database connection");
            if (AuthManager.Instance != null && AuthManager.Instance.CurrentUser != null)
            {
                string userId = AuthManager.Instance.CurrentUser.id;

                // Hitung score (jumlah jawaban benar)
                int score = 0;
                for (int i = 0; i < isCorrect.Length; i++)
                {
                    if (isCorrect[i]) score++;
                }

                // tes print
                Debug.Log("User id: " + userId);
                Debug.Log("Level: " + level);
                Debug.Log("Score: " + score);
            }
            else
            {
                Debug.Log("AuthManager is null or CurrentUser is null");
            }
        }

        // Hilangkan UI template
        yield return fade.FadeOut();
        levelTemplate.SetActive(false);

        // City selalu fade in hanya sekali
        if (!cityShown)
        {
            yield return FadeInCity();
            cityShown = true;
        }

        // -----------------------------------------------------
        // LEVEL 1 → TAMPILKAN REWARD 1 (jika belum pernah muncul)
        // -----------------------------------------------------
        if (level == 1 && !reward1Shown)
        {
            yield return AnimateReward(rewardLevel1, moveDistanceX_1, moveDuration_1);
            reward1Shown = true;
        }

        // -----------------------------------------------------
        // LEVEL 2 → TAMPILKAN HANYA REWARD 2 (jika belum muncul)
        // -----------------------------------------------------
        if (level == 2 && !reward2Shown)
        {
            // reward 1 sudah ada → JANGAN animasi ulang
            rewardLevel1.SetActive(true);

            yield return AnimateReward(rewardLevel2, moveDistanceX_2, moveDuration_2);
            reward2Shown = true;
        }

        // -----------------------------------------------------
        // LEVEL 3 → TAMPILKAN HANYA REWARD 3 (jika belum muncul)
        // -----------------------------------------------------
        if (level == 3 && !reward3Shown)
        {
            rewardLevel1.SetActive(true);
            rewardLevel2.SetActive(true);

            yield return AnimateReward(rewardLevel3, moveDistanceX_3, moveDuration_3);
            reward3Shown = true;
        }

        // Tampilkan tombol lanjutkan level (jika masih ada level berikutnya)
        if (DataController.Instance.allLevels.ContainsKey(level + 1))
        {
            nextLevelText.text = $"LANJUTKAN LEVEL {level + 1}";
            buttonNextLevel.SetActive(true);

            mainMenuText.text = "KEMBALI KE MENU";
            buttonMainMenu.SetActive(true);
        }
        else
        {
            // Jika tidak ada level selanjutnya, tombol arahkan ke Menu
            nextLevelText.text = "KEMBALI KE MENU";
            buttonNextLevel.SetActive(true);
        }
    }

    private IEnumerator FadeInCity()
    {
        CanvasGroup cgCity = citySmall.GetComponent<CanvasGroup>();
        if (cgCity == null) cgCity = citySmall.AddComponent<CanvasGroup>();
        cgCity.alpha = 0f;

        citySmall.SetActive(true);

        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            cgCity.alpha = Mathf.Clamp01(t / fadeDuration);
            yield return null;
        }

        yield return new WaitForSeconds(cityDelay);
    }

    private IEnumerator AnimateReward(GameObject rewardObj, float moveX, float duration)
    {
        if (rewardObj == null)
            yield break;

        CanvasGroup cg = rewardObj.GetComponent<CanvasGroup>();
        if (cg == null) cg = rewardObj.AddComponent<CanvasGroup>();
        cg.alpha = 0f;

        // target posisi adalah posisi object di scene
        Vector3 targetPos = rewardObj.transform.localPosition;

        // posisi awal adalah targetPos - X
        Vector3 startPos = targetPos - new Vector3(moveX, 0, 0);

        rewardObj.transform.localPosition = startPos;
        rewardObj.SetActive(true);

        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float progress = Mathf.Clamp01(t / duration);

            cg.alpha = progress;
            rewardObj.transform.localPosition = Vector3.Lerp(startPos, targetPos, progress);

            yield return null;
        }

        cg.alpha = 1f;
        rewardObj.transform.localPosition = targetPos;

        // Aktifkan parallax tilt untuk SEMUA reward yang aktif dan city
        EnableParallaxForAllRewards();
    }

    private void EnableParallaxForAllRewards()
    {
        // Enable parallax untuk city
        if (citySmall != null)
        {
            CityParallaxTilt cityTilt = citySmall.GetComponent<CityParallaxTilt>();
            if (cityTilt != null)
            {
                cityTilt.enabled = true;
            }
        }

        // Enable parallax untuk semua reward yang aktif
        if (rewardLevel1 != null && rewardLevel1.activeSelf)
        {
            CityParallaxTilt tilt1 = rewardLevel1.GetComponent<CityParallaxTilt>();
            if (tilt1 != null) tilt1.enabled = true;
        }

        if (rewardLevel2 != null && rewardLevel2.activeSelf)
        {
            CityParallaxTilt tilt2 = rewardLevel2.GetComponent<CityParallaxTilt>();
            if (tilt2 != null) tilt2.enabled = true;
        }

        if (rewardLevel3 != null && rewardLevel3.activeSelf)
        {
            CityParallaxTilt tilt3 = rewardLevel3.GetComponent<CityParallaxTilt>();
            if (tilt3 != null) tilt3.enabled = true;
        }
    }


    private IEnumerator FadeInObject(GameObject obj)
    {
        CanvasGroup cg = obj.GetComponent<CanvasGroup>();
        if (cg == null) cg = obj.AddComponent<CanvasGroup>();

        cg.alpha = 0;
        float t = 0;

        while (t < 1f)
        {
            t += Time.deltaTime;
            cg.alpha = t;
            yield return null;
        }
    }


    public void ResetChoiceColors()
    {
        foreach (var obj in choiceObjects)
        {
            var img = obj.GetComponent<UnityEngine.UI.Image>();
            if (img != null)
                img.color = defaultColor;
        }
    }


    public void HighlightChoice(int index)
    {
        var img = choiceObjects[index].GetComponent<UnityEngine.UI.Image>();
        if (img != null)
            img.color = selectedColor;
    }

    public void OnUserChoose(int indexChoice)
    {
        chosenAnswer = indexChoice;

        // reset semua warna dahulu
        ResetChoiceColors();

        // highlight yang dipilih
        HighlightChoice(indexChoice);

        // debug
        Debug.Log("User choose: " + indexChoice);
    }
}
