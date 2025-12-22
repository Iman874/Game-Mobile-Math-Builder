using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ButtonDashboard : MonoBehaviour
{
    [Header("Content Windows")]
    public GameObject contentDashboard;
    public GameObject contentTable;

    [Header("Buttons (Image Component)")]
    public Image imgBtnDashboard;
    public Image imgBtnTable;

    [Header("Buttons (Text Component)")]
    public TextMeshProUGUI textBtnDashboard;
    public TextMeshProUGUI textBtnTable;

    [Header("Color Settings (Background)")]
    public Color activeColor = Color.white;
    public Color inactiveColor = Color.gray;

    [Header("Color Settings (Text)")]
    public Color activeTextColor = Color.black;
    public Color inactiveTextColor = Color.white;

    private void Start()
    {
        // Initial State Check
        UpdateUIState();
    }

    public void NavigateToDashboard()
    {
        if (contentDashboard != null) contentDashboard.SetActive(true);
        if (contentTable != null) contentTable.SetActive(false);

        UpdateUIState();
    }

    public void NavigateToTable()
    {
        if (contentDashboard != null) contentDashboard.SetActive(false);
        if (contentTable != null) contentTable.SetActive(true);

        UpdateUIState();
    }

    // Update warna tombol berdasarkan object mana yang aktif
    private void UpdateUIState()
    {
        bool isDashboardActive = contentDashboard != null && contentDashboard.activeSelf;
        bool isTableActive = contentTable != null && contentTable.activeSelf;

        // Update Button Dashboard
        if (imgBtnDashboard != null) imgBtnDashboard.color = isDashboardActive ? activeColor : inactiveColor;
        if (textBtnDashboard != null) textBtnDashboard.color = isDashboardActive ? activeTextColor : inactiveTextColor;

        // Update Button Table
        if (imgBtnTable != null) imgBtnTable.color = isTableActive ? activeColor : inactiveColor;
        if (textBtnTable != null) textBtnTable.color = isTableActive ? activeTextColor : inactiveTextColor;
    }
}
