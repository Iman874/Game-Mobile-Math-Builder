using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ButtonAuthLogin : MonoBehaviour
{
    [Header("Login Online")]
    public TMP_InputField username;
    public TMP_InputField password;
    public Toggle rememberLoginToggle;

    public void ButtonClickOnline()
    {
        if (username == null || password == null || rememberLoginToggle == null)
        {
            Debug.LogError("Komponen login belum di-assign di Inspector!");
            return;
        }

        AuthManager.Instance.LoginAction(
            username.text,
            password.text,
            rememberLoginToggle.isOn
        );
    }
}
