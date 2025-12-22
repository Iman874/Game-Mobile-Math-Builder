using UnityEngine;
using TMPro;

public class ErrorWindow : UIWindowMenuLevel
{
    public TextMeshProUGUI messageText;

    public void ShowWindow(string msg)
    {
        messageText.text = msg;
        Show();
    }

    public void OnOK()
    {
        Hide();
        
        UIManager.Instance.backgroundShadow.Hide();

        // pastikan object tidak aktif
        if (gameObject.activeSelf) gameObject.SetActive(false);
    }
}
