using UnityEngine;
using System.Collections;

[ExecuteAlways]
public class LevelListLayout : MonoBehaviour
{
    [Header("Base Layout Settings")]
    public int defaultMaxPerRow = 7;
    public float spacingY = 20f;
    public float marginTop = 20f;

    [Header("Item Size")]
    public Vector2 itemSize = new Vector2(120f, 120f);

    [Header("Spacing Auto Adjust")]
    public float spacingMin = 10f;
    public float spacingMax = 50f;
    public float spacingStep = 1f;

    [Header("Template (skip layout)")]
    public GameObject templateObject;

    private int dynamicMaxPerRow = 1;
    private float dynamicSpacingX = 20f;

    public void UpdateLayout()
    {
        CalculateOptimalLayout();

        RectTransform parent = GetComponent<RectTransform>();
        float parentWidth = parent.rect.width;

        // total width from left to right
        float rowWidth = (itemSize.x * dynamicMaxPerRow) + dynamicSpacingX * (dynamicMaxPerRow - 1);

        // START FROM CENTER
        float startX = -rowWidth / 2f;

        int index = 0;

        for (int i = 0; i < transform.childCount; i++)
        {
            Transform tr = transform.GetChild(i);

            if (templateObject != null && tr.gameObject == templateObject)
                continue;

            RectTransform rt = tr.GetComponent<RectTransform>();

            int row = index / dynamicMaxPerRow;
            int col = index % dynamicMaxPerRow;

            float x = startX + col * (itemSize.x + dynamicSpacingX);
            float y = -(marginTop + row * (itemSize.y + spacingY));

            // pivot compensation
            Vector2 offset = new Vector2(
                itemSize.x * rt.pivot.x,
                itemSize.y * (1 - rt.pivot.y)
            );

            rt.sizeDelta = itemSize;
            rt.anchoredPosition = new Vector2(x, y) - offset;

            index++;
        }
    }


    private void CalculateOptimalLayout()
    {
        float contentWidth = GetComponent<RectTransform>().rect.width;

        int bestCols = 1;
        float bestSpacing = spacingMin;

        for (int cols = defaultMaxPerRow; cols >= 1; cols--)
        {
            for (float sp = spacingMax; sp >= spacingMin; sp -= spacingStep)
            {
                float rowWidth = (itemSize.x * cols) + sp * (cols - 1);

                if (rowWidth <= contentWidth)
                {
                    bestCols = cols;
                    bestSpacing = sp;
                    goto finish;
                }
            }
        }

    finish:
        dynamicMaxPerRow = bestCols;
        dynamicSpacingX = bestSpacing;
    }


    public void UpdateLayoutDelayed() => StartCoroutine(Delayed());

    private IEnumerator Delayed()
    {
        yield return null;
        yield return null;
        yield return null;

        Canvas.ForceUpdateCanvases();
        UpdateLayout();
    }

    private void OnValidate() => UpdateLayout();
    private void OnRectTransformDimensionsChange()
    {
        if (Application.isPlaying)
            UpdateLayoutDelayed();
        else
            UpdateLayout();
    }
}
