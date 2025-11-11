using UnityEngine;

/// <summary>
/// Mengatur urutan rendering sprite (sorting order) otomatis berdasarkan posisi Y,
/// menambahkan offset otomatis berdasarkan tinggi sprite (bounding box),
/// dan opsional menamai GameObject sesuai nama sprite.
/// Bisa jalan di Edit Mode maupun Play Mode.
/// </summary>
[ExecuteAlways]
[RequireComponent(typeof(SpriteRenderer))]
public class IsoSortingOrderAuto : MonoBehaviour
{
    private SpriteRenderer sr;

    [Header("Sorting Settings")]
    [Tooltip("Faktor pengali untuk posisi Y. Semakin besar, semakin halus perbedaan layer.")]
    public int yMultiplier = 100;

    [Tooltip("Gunakan offset otomatis berdasarkan tinggi sprite.")]
    public bool useAutoHeightOffset = true;

    [Tooltip("Offset tambahan manual jika perlu.")]
    public int manualOffset = 0;

    [Tooltip("Nilai dasar sorting. Gunakan ini untuk mencegah nilai negatif (contoh: 1000).")]
    public int baseSortingOrder = 1000;

    [Header("Naming Settings")]
    [Tooltip("Jika diaktifkan, GameObject otomatis dinamai sesuai nama sprite.")]
    public bool autoRenameObject = true;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        UpdateSortingOrder();
        UpdateName();
    }

    private void Update()
    {
        UpdateSortingOrder();
        UpdateName();
    }

    private void UpdateSortingOrder()
    {
        if (sr == null)
            sr = GetComponent<SpriteRenderer>();

        // Hitung sorting dasar dari posisi Y
        int baseOrder = Mathf.RoundToInt(-transform.position.y * yMultiplier);

        int heightOffset = 0;
        if (useAutoHeightOffset && sr.sprite != null)
        {
            // tinggi sprite (world unit dikali multiplier supaya terasa)
            float spriteHeight = sr.bounds.size.y;
            heightOffset = Mathf.RoundToInt(spriteHeight * yMultiplier / 2);
        }

        // Gabungkan semuanya + base sorting supaya tidak negatif
        sr.sortingOrder = baseSortingOrder + baseOrder + heightOffset + manualOffset;
    }

    private void UpdateName()
    {
        if (!autoRenameObject || sr == null || sr.sprite == null)
            return;

        string spriteName = sr.sprite.name;

        // Hindari rename terus-menerus jika sudah sama
        if (gameObject.name != spriteName)
            gameObject.name = spriteName;
    }
}
