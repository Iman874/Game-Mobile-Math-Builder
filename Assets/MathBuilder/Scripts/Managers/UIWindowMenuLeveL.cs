using UnityEngine;

public class UIWindowMenuLevel : MonoBehaviour
{
    private CanvasGroup canvasGroup;   // JANGAN pakai public, JANGAN pakai [HideInInspector]

    public float fadeDuration = 0.25f;

    protected virtual void Awake()
    {
        // SELALU ambil CanvasGroup otomatis tidak peduli inspector
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        // matikan interaksi dulu
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        HideInstant();
    }

    public virtual void Show()
    {
        if (canvasGroup == null)
            Awake(); // fallback

        canvasGroup.alpha = 1;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;

        gameObject.SetActive(true);
    }

    public virtual void Hide()
    {
        if (canvasGroup == null)
            Awake();

        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        gameObject.SetActive(false);
    }

    public void HideInstant()
    {
        if (canvasGroup == null)
            Awake();

        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        gameObject.SetActive(false);
    }


}
