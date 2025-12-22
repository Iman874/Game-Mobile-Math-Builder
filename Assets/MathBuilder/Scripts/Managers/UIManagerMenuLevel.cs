using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public GameObject Window;

    public BackgroundShadow backgroundShadow;

    public ConfirmWindow confirmWindow;
    public NotificationWindow notificationWindow;
    public ErrorWindow errorWindow;
    public LevelCompleteWindow levelCompleteWindow;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        backgroundShadow.HideInstant();
        confirmWindow.HideInstant();
        notificationWindow.HideInstant();
        errorWindow.HideInstant();
        levelCompleteWindow.HideInstant();
    }


    public void ShowConfirm(string message, System.Action yes, System.Action no)
    {
        if (backgroundShadow == null)
            backgroundShadow = GetComponent<BackgroundShadow>();

        if (confirmWindow == null)
            confirmWindow = GetComponent<ConfirmWindow>();

        if (!backgroundShadow.gameObject.activeSelf) backgroundShadow.gameObject.SetActive(true);
        if (!confirmWindow.gameObject.activeSelf) confirmWindow.gameObject.SetActive(true);

        // Pastikan object aktif
        if (!Window.gameObject.activeSelf) Window.gameObject.SetActive(true);

        // Pastikan Alpha object window aktif
        if (Window.GetComponent<CanvasGroup>().alpha == 0)
            Window.GetComponent<CanvasGroup>().alpha = 1;

        // Pastikan interaksi aktif
        if (Window.GetComponent<CanvasGroup>().interactable == false)
            Window.GetComponent<CanvasGroup>().interactable = true;

        if (Window.GetComponent<CanvasGroup>().blocksRaycasts == false)
            Window.GetComponent<CanvasGroup>().blocksRaycasts = true;

        backgroundShadow.Show();
        confirmWindow.ShowWindow(message, yes, no);
    }

    public void ShowNotification(string message)
    {
        if (backgroundShadow == null)
            backgroundShadow = GetComponent<BackgroundShadow>();

        if (notificationWindow == null)
            notificationWindow = GetComponent<NotificationWindow>();

        if (!backgroundShadow.gameObject.activeSelf) backgroundShadow.gameObject.SetActive(true);
        if (!notificationWindow.gameObject.activeSelf) notificationWindow.gameObject.SetActive(true);

        backgroundShadow.Show();
        notificationWindow.ShowWindow(message);
    }

    public void ShowError(string message)
    {
        if (backgroundShadow == null)
            backgroundShadow = GetComponent<BackgroundShadow>();

        if (errorWindow == null)
            errorWindow = GetComponent<ErrorWindow>();

        if (!backgroundShadow.gameObject.activeSelf) backgroundShadow.gameObject.SetActive(true);
        if (!errorWindow.gameObject.activeSelf) errorWindow.gameObject.SetActive(true);

        // Pastikan object aktif window
        if (!Window.gameObject.activeSelf) Window.gameObject.SetActive(true);

        // Pastikan Alpha object window aktif
        if (Window.GetComponent<CanvasGroup>().alpha == 0)
            Window.GetComponent<CanvasGroup>().alpha = 1;

         // Pastikan interaksi aktif
        if (Window.GetComponent<CanvasGroup>().interactable == false)
            Window.GetComponent<CanvasGroup>().interactable = true;

        if (Window.GetComponent<CanvasGroup>().blocksRaycasts == false)
            Window.GetComponent<CanvasGroup>().blocksRaycasts = true;


        backgroundShadow.Show();
        errorWindow.ShowWindow(message);
    }

    public void ShowLevelComplete(int level)
    {
        if (backgroundShadow == null)
            backgroundShadow = GetComponent<BackgroundShadow>();

        if (levelCompleteWindow == null)
            levelCompleteWindow = GetComponent<LevelCompleteWindow>();

        // pastikan object aktif
        if (!backgroundShadow.gameObject.activeSelf)
            backgroundShadow.gameObject.SetActive(true);

        if (!levelCompleteWindow.gameObject.activeSelf)
            levelCompleteWindow.gameObject.SetActive(true);

        backgroundShadow.Show();
        levelCompleteWindow.ShowWindow(level);
    }


    public void CloseAll()
    {
        backgroundShadow.Hide();
        confirmWindow.Hide();
        errorWindow.Hide();
        notificationWindow.Hide();
        levelCompleteWindow.Hide();
    }
}
