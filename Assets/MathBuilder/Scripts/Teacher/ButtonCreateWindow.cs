using UnityEngine;

public class ButtonCreateWindow : MonoBehaviour
{
    [Header("Windows")]
    public GameObject ShadowBackground;
    public GameObject windowCrud;  // Container untuk Form Create/Edit
    public GameObject windowTable; // Container untuk List Data

    /// <summary>
    /// Dipanggil saat tombol Create/Edit ditekan untuk membuka form
    /// </summary>
    public void OnClick()
    {
        if (ShadowBackground != null) ShadowBackground.SetActive(true);
        if (windowCrud != null) windowCrud.SetActive(true);
        if (windowTable != null) windowTable.SetActive(false);
    }

    /// <summary>
    /// Dipanggil saat tombol Cancel/Back ditekan untuk kembali ke table
    /// </summary>
    public void OnCancel()
    {
        if (ShadowBackground != null) ShadowBackground.SetActive(false);
        if (windowCrud != null) windowCrud.SetActive(false);
        if (windowTable != null) windowTable.SetActive(true);
    }
}
