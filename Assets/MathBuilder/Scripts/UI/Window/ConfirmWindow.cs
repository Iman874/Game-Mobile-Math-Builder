using UnityEngine;
using TMPro;

public class ConfirmWindow : UIWindowMenuLevel
{
    public TextMeshProUGUI messageText;

    System.Action yesCallback;
    System.Action noCallback;

    public void ShowWindow(string msg, System.Action yes, System.Action no)
    {
        messageText.text = msg;
        yesCallback = yes;
        noCallback = no;
        Show();
    }

    public void OnYes()
    {
        Hide();
        UIManager.Instance.backgroundShadow.Hide();
        yesCallback?.Invoke();
    }

    public void OnNo()
    {
        Hide();
        UIManager.Instance.backgroundShadow.Hide();
        noCallback?.Invoke();
    }
}
