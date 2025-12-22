using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using System.Collections;

[ExecuteAlways]
public class LevelListGenerator : MonoBehaviour
{
    public GameObject levelTemplate;
    public Transform listParent;
    public int totalLevel = 3;

    public void Generate()
    {
        if (levelTemplate == null || listParent == null)
            return;

        // Hapus hasil generate lama (jangan hapus template)
        for (int i = listParent.childCount - 1; i >= 0; i--)
        {
            var child = listParent.GetChild(i).gameObject;
            if (child != levelTemplate)
            {
                if (Application.isPlaying)
                    Destroy(child);
                else
                    DestroyImmediate(child);
            }
        }

        // Template selalu off
        levelTemplate.SetActive(false);

        // Generate baru
        for (int i = 1; i <= totalLevel; i++)
        {
            GameObject obj = Instantiate(levelTemplate, listParent);
            obj.name = "Level_" + i;
            obj.SetActive(true);

            LevelItem levelItem = obj.GetComponent<LevelItem>();
            if (levelItem != null)
            {
                levelItem.levelIndex = i; // Loop starts from 1, so use i directly
                // UpdateView is removed - LevelListController will handle unlock state
            }
        }

        // Update layout kalau ada
        LevelListLayout layout = GetComponent<LevelListLayout>();
        if (layout != null)
            layout.UpdateLayout();
    }

    // start
    private void Start()
{
    if (Application.isPlaying)
        StartCoroutine(DelayedGenerate());
    else
        Generate(); // editor tetap instant
}

private IEnumerator DelayedGenerate()
{
    yield return null;
    yield return null;
    yield return null;

    // Force Unity update RectTransforms (SANGAT PENTING)
    //UnityEngine.RectTransform.ForceUpdateRectTransforms();
    Canvas.ForceUpdateCanvases();

    Generate();

    // Setelah Generate, paksa layout benar-benar dihitung ulang
    LevelListLayout layout = GetComponent<LevelListLayout>();
    if (layout != null)
        layout.UpdateLayoutDelayed();

    // Refresh LevelListController untuk update unlock states
    LevelListController levelListController = FindObjectOfType<LevelListController>();
    if (levelListController != null)
    {
        yield return new WaitForSeconds(0.1f); // Small delay
        levelListController.RefreshAfterGenerate();
    }
}
}
#if UNITY_EDITOR

[CustomEditor(typeof(LevelListGenerator))]
public class LevelListGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        LevelListGenerator gen = (LevelListGenerator)target;

        if (GUILayout.Button("Generate Level List"))
        {
            gen.Generate();
        }
    }
}
#endif
