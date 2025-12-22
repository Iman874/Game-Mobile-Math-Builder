using UnityEngine;
using TMPro;

public class NotificationWindow : UIWindowMenuLevel
{
    [Header("Texts")]
    public TextMeshProUGUI headerText;
    public TextMeshProUGUI contentText;

    /// <summary>
    /// Tampilkan window dengan header + content
    /// </summary>
    public void ShowWindow(string header, string content)
    {
        SetHeader(header);
        SetContent(content);
        Show();
    }

    /// <summary>
    /// Tampilkan window dengan content saja
    /// </summary>
    public void ShowWindow(string content)
    {
        SetHeader("");       // hide header
        SetContent(content);
        Show();
    }

    private void SetHeader(string header)
    {
        if (headerText != null)
        {
            headerText.text = header;

            // hide container jika header kosong
            headerText.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(header));
        }
    }

    private void SetContent(string content)
    {
        if (contentText != null)
        {
            contentText.text = content;
        }
    }

    public void OnOK()
    {
        Hide();
        UIManager.Instance.backgroundShadow.Hide();
    }
}
