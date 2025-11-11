using UnityEngine;
using UnityEngine.SceneManagement;

public class splash_screen_controller : MonoBehaviour
{
    [Header("Durasi Splash (detik)")]
    public float splashDuration = 3f; // waktu tunggu sebelum pindah scene

    [Header("Nama Scene Tujuan")]
    public string nextSceneName = "MainMenu"; // diatur di Inspector

    [Header("Fade Settings")]
    public CanvasGroup fadeCanvas;        // referensi ke CanvasGroup
    public float fadeDuration = 1f;       // waktu untuk fade in dan out

    private float timer = 0f;
    private bool isFadingIn = true;
    private bool isFadingOut = false;

    void Start()
    {
        timer = 0f;

        // Jika tidak ada CanvasGroup, coba cari otomatis
        if (fadeCanvas == null)
            fadeCanvas = GetComponentInChildren<CanvasGroup>();

        // Mulai dari transparan penuh (fade in dari 0 ke 1)
        if (fadeCanvas != null)
            fadeCanvas.alpha = 0f;
    }

    void Update()
    {
        timer += Time.deltaTime;

        // Fade in saat awal tampil
        if (isFadingIn && fadeCanvas != null)
        {
            fadeCanvas.alpha = Mathf.Clamp01(timer / fadeDuration);

            if (fadeCanvas.alpha >= 1f)
            {
                isFadingIn = false;
            }
        }

        // Jika waktu hampir habis, mulai fade out
        if (!isFadingIn && !isFadingOut && timer >= splashDuration - fadeDuration)
        {
            isFadingOut = true;
            timer = 0f; // reset timer untuk fase fade out
        }

        // Jalankan fade out
        if (isFadingOut && fadeCanvas != null)
        {
            fadeCanvas.alpha = 1f - Mathf.Clamp01(timer / fadeDuration);

            if (fadeCanvas.alpha <= 0f)
            {
                LoadNextScene();
            }
        }

        // Jika tanpa CanvasGroup, fallback ke auto-load
        if (fadeCanvas == null && timer >= splashDuration)
        {
            LoadNextScene();
        }
    }

    void LoadNextScene()
    {
        if (!string.IsNullOrEmpty(nextSceneName))
            SceneManager.LoadScene(nextSceneName);
        else
            Debug.LogWarning("⚠️ Nama scene tujuan belum diisi di Inspector!");
    }
}
