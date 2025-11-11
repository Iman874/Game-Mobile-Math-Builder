using UnityEngine;

/// <summary>
/// Efek "3D semu" — membuat kota 2D bergerak kiri-kanan perlahan
/// seolah kamera melihat dari sudut isometrik.
/// Tidak berputar 360°, hanya bergeser lembut.
/// </summary>
public class CityParallaxTilt : MonoBehaviour
{
    [Tooltip("Kecepatan goyangan kamera/kota")]
    public float moveSpeed = 0.5f;

    [Tooltip("Jarak maksimum pergeseran kiri-kanan")]
    public float moveRange = 0.3f;

    [Tooltip("Apakah efek aktif di Edit Mode juga")]
    public bool playInEditMode = true;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
#if UNITY_EDITOR
        if (!Application.isPlaying && !playInEditMode)
            return;
#endif
        // Gunakan sin wave untuk gerakan lembut kiri-kanan
        float offset = Mathf.Sin(Time.time * moveSpeed) * moveRange;

        // Gerakkan di sumbu X untuk kesan "rotasi" semu
        transform.position = startPos + new Vector3(offset, 0, 0);

        // Opsional: sedikit rotasi ringan untuk efek lebih halus
        transform.rotation = Quaternion.Euler(0, offset * 5f, 0);
    }
}
