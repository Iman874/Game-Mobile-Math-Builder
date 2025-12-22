using UnityEngine;
using TMPro;

public class TableRowHeightController : MonoBehaviour
{
    [Header("HEIGHT SETTINGS")]
    public float DEFAULT_HEIGHT = 46f;
    public bool executeEveryFrame = true;

    private Transform[] cells;
    private RectTransform rowRT;

    void Awake()
    {
        cells = GetComponentsInChildren<Transform>();
        rowRT = GetComponent<RectTransform>();
    }

    void Update()
    {
        if (executeEveryFrame)
        {
            ApplyRowHeightIfNeeded();
        }
    }

    private void ApplyRowHeightIfNeeded()
    {
        int maxLines = 1;

        // ===== PHASE 1: SCAN =====
        foreach (Transform cell in cells)
        {
            if (cell == transform)
                continue;

            TMP_Text tmp = cell.GetComponentInChildren<TMP_Text>();
            if (tmp == null)
                continue;

            RectTransform textRT = tmp.rectTransform;
            float width = textRT.rect.width;
            if (width <= 1f)
                continue;

            Vector2 pref = tmp.GetPreferredValues(tmp.text, width, 0f);
            float lineHeight = tmp.fontSize * (1f + tmp.lineSpacing);

            int lines = Mathf.CeilToInt(pref.y / lineHeight);
            if (lines > maxLines)
                maxLines = lines;
        }

        // ===== PHASE 2: APPLY =====
        float targetHeight = DEFAULT_HEIGHT * maxLines;

        // Set height SEMUA CELL
        foreach (Transform cell in cells)
        {
            if (cell == transform)
                continue;

            RectTransform cellRT = cell.GetComponent<RectTransform>();
            if (cellRT == null)
                continue;

            cellRT.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Vertical,
                targetHeight
            );
        }

        // Set height ROW
        if (rowRT != null)
        {
            rowRT.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Vertical,
                targetHeight
            );
        }
    }
}
