using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class ImageColorizer : MonoBehaviour
{
    [Header("Custom Color Settings")]
    public UnityEngine.Color customColor = UnityEngine.Color.white;
    public bool applyOnStart = true;

    private Image img;

    private void Awake()
    {
        // Pastikan komponen Image di-capture saat runtime
        img = GetComponent<Image>();
    }

    private void Start()
    {
        if (applyOnStart)
            ApplyColor();
    }

    private void OnValidate()
    {
        // Dipanggil saat edit di Inspector — update visual di Editor
        if (img == null)
            img = GetComponent<Image>();

        // Jangan panggil ApplyColor jika komponen Image tidak ada
        if (img != null)
            ApplyColor();
    }

    /// <summary>
    /// Terapkan warna ke Image.
    /// </summary>
    public void ApplyColor()
    {
        if (img == null)
        {
            img = GetComponent<Image>();
            if (img == null)
            {
                Debug.LogWarning($"ImageColorizer pada '{gameObject.name}' tidak menemukan komponen Image.");
                return;
            }
        }

        img.color = customColor;
    }
}
