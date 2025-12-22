using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TableSpawner : MonoBehaviour
{
    [Header("References")]
    public Transform contentTransform;       // Container
    public TableListManager rowPrefab;       // Prefab Row (TableListManager)

    [Header("Data Source")]
    public ConnectToDatabase connectToDatabase;
    public CRUDTable crudTable;

    [Header("UI References")]
    public ButtonEdit buttonEdit;
    public ButtonCreateWindow windowController;
    public ButtonCreateSubmit buttonSubmitController;

    private void Start()
    {
        if (connectToDatabase == null) 
            connectToDatabase = FindObjectOfType<ConnectToDatabase>();
        
        if (crudTable == null)
            crudTable = FindObjectOfType<CRUDTable>();

        // Auto find references if null (Try recursive/inactive)
        if (buttonEdit == null) buttonEdit = FindObjectOfType<ButtonEdit>();
        if (windowController == null) windowController = FindObjectOfType<ButtonCreateWindow>();
        if (buttonSubmitController == null) buttonSubmitController = FindObjectOfType<ButtonCreateSubmit>();

        RefreshTable();
    }

    public async void RefreshTable()
    {
        if (connectToDatabase == null) 
            connectToDatabase = FindObjectOfType<ConnectToDatabase>();
        
        if (crudTable == null)
            crudTable = FindObjectOfType<CRUDTable>();

        // 1. Clear Data Lama (Kecuali Template/Prefab)
        foreach (Transform child in contentTransform)
        {
            // Jika child adalah prefab/template itu sendiri, jangan destroy
            if (rowPrefab != null && child.gameObject == rowPrefab.gameObject) continue;
            
            Destroy(child.gameObject);
        }

        // 2. Fetch Data Baru
        var listData = await connectToDatabase.GetAllQuestions();
        if (listData != null)
        {
            // Sort (Level -> Abjad)
            listData.Sort((a, b) => {
                int compareLevel = a.level.CompareTo(b.level);
                if (compareLevel == 0)
                    return string.Compare(a.abjad, b.abjad);
                return compareLevel;
            });

            // 3. Spawn Rows
            // Pastikan template aktif sebelum instantiate (agar clone aktif) atau manual set active
            bool wasActive = false;
            if (rowPrefab != null)
            {
                 wasActive = rowPrefab.gameObject.activeSelf;
                 rowPrefab.gameObject.SetActive(true); 
            }

            foreach (var item in listData)
            {
                if (rowPrefab != null)
                {
                    TableListManager newRow = Instantiate(rowPrefab, contentTransform);
                    newRow.SetData(item, this);
                    newRow.gameObject.SetActive(true); // Pastikan yang baru aktif
                }
            }

            // Sembunyikan Template Asli
            if (rowPrefab != null) rowPrefab.gameObject.SetActive(false);
        }

        // Berhasil 
        Debug.Log("Refresh Table berhasil!");
    }

    // Dipanggil oleh row (TableListManager) saat delete ditekan
    public async void DeleteData(string id)
    {
        if (crudTable != null)
        {
            bool success = await crudTable.DeleteData(id);
            if (success)
            {
                Debug.Log($"Data {id} deleted.");
                RefreshTable();
            }
        }
    }

    // Dipanggil oleh row (TableListManager) saat edit ditekan
    public void OpenEditWindow(AnswerModel data)
    {
        // 1. Buka Window dulu agar object aktif
        if (windowController != null) 
            windowController.OnClick(); // Switch to Form View
        
        // 2. Set Data (Object ButtonEdit harusnya sudah aktif sekarang)
        if (buttonEdit != null)
        {
            buttonEdit.gameObject.SetActive(true); // Memastikan aktif
            buttonEdit.SetDataToEdit(data);
        }
        else
        {
             // Fallback search if reference is missing
             ButtonEdit be = FindObjectOfType<ButtonEdit>();
             if (be != null) be.SetDataToEdit(data);
             else Debug.LogError("[TableSpawner] ButtonEdit not found!");
        }

        // 3. Toggle Button Submit
        if (buttonSubmitController != null)
            buttonSubmitController.OnSubmitEdit();
    }
}
