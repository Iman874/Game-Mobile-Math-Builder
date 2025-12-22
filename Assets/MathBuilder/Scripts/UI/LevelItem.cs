using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

[ExecuteAlways]
public class LevelItem : MonoBehaviour
{
    [Header("UI")]
    public Image background;
    public TextMeshProUGUI nomorLevel;
    public GameObject lockIcon;

    [Header("State")]
    public int levelIndex;

    [Header("Colors")]
    public Color unlockedColor = Color.white;
    public Color lockedColor = new Color(0.7f, 0.7f, 0.7f);

    private bool isUnlocked;
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        // Update visual in editor mode
        #if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            UpdateVisual();
        }
        #endif
    }

    /// <summary>
    /// Set level sebagai unlocked (bisa dimainkan)
    /// </summary>
    public void SetUnlocked()
    {
        isUnlocked = true;
        UpdateVisual();
    }

    /// <summary>
    /// Set level sebagai locked (tidak bisa dimainkan)
    /// </summary>
    public void SetLocked()
    {
        isUnlocked = false;
        UpdateVisual();
    }

    /// <summary>
    /// Update tampilan UI berdasarkan state
    /// </summary>
    private void UpdateVisual()
    {
        if (isUnlocked)
        {
            // Unlocked state
            if (background != null) background.color = unlockedColor;
            if (nomorLevel != null)
            {
                nomorLevel.gameObject.SetActive(true);
                nomorLevel.text = levelIndex.ToString();
            }
            if (lockIcon != null) lockIcon.SetActive(false);
            if (button != null) button.interactable = true;
        }
        else
        {
            // Locked state
            if (background != null) background.color = lockedColor;
            if (nomorLevel != null) nomorLevel.gameObject.SetActive(false);
            if (lockIcon != null) lockIcon.SetActive(true);
            if (button != null) button.interactable = false;
        }
    }

    /// <summary>
    /// Called when level button is clicked
    /// </summary>
    public void OnClick()
    {
        if (!isUnlocked)
            return;

        // Simpan level yang dipilih ke PlayerPrefs (untuk backward compatibility)
        PlayerPrefs.SetInt("current_level", levelIndex);
        PlayerPrefs.Save();

        // Load level scene
        SceneTransition.Instance.FadeToScene("Level");
    }
}
