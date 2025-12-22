using UnityEngine;
using TMPro;

public class LevelCompleteWindow : UIWindowMenuLevel
{
    [Header("Texts")]
    public TextMeshProUGUI headerText;        // "LEVEL X SELESAI!"
    public TextMeshProUGUI congratText;       // "KAMU TELAH BERHASIL..."
    public TextMeshProUGUI questionText;      // "INGIN MELANJUTKAN?"

    [Header("Buttons")]
    public GameObject mainMenuButton;
    public GameObject nextButton;

    /// <summary>
    /// Show window with fully dynamic texts.
    /// </summary>
    public void ShowWindow(int level)
    {
        // Dynamic header
        headerText.text = $"LEVEL {level} SELESAI!";

        // Dynamic congratulations text
        congratText.text = "Kamu telah berhasil menyelesaikan level!";

        // Optional question text
        questionText.text = "Ingin melanjutkan?";

        Show();
    }

    /// <summary>
    /// Custom version if gameplay wants to change texts.
    /// </summary>
    public void ShowWindow(int level, string congrat, string question)
    {
        headerText.text = $"LEVEL {level} SELESAI!";
        congratText.text = congrat;
        questionText.text = question;
        Show();
    }

    public void OnNext()
    {
        Hide();
        UIManager.Instance.backgroundShadow.Hide();

        // lanjutkan level
        ControllerLevel controller = FindFirstObjectByType<ControllerLevel>();
        if (controller != null)
            controller.GoToNextLevel();
    }

    public void OnMainMenu()
    {
        Hide();
        UIManager.Instance.backgroundShadow.Hide();

        // kembali ke menu
        GoToScene goScene = FindFirstObjectByType<GoToScene>();
        if (goScene != null)
        {
            goScene.GoToSceneName();
        }
    }
}
