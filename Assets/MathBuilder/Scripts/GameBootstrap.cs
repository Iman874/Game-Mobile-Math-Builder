using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    [SerializeField] private GameObject dataControllerPrefab;

    private void Awake()
    {
        // kalau lupa assign di Inspector, pakai Resources
        if (dataControllerPrefab == null)
        {
            dataControllerPrefab = Resources.Load<GameObject>("Prefabs/DataController");
        }

        // cek apakah DataController sudah ada
        if (DataController.Instance == null)
        {
            Instantiate(dataControllerPrefab);
        }
    }
}
