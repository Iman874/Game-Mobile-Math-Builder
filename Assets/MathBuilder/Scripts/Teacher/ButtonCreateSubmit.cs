using UnityEngine;

public class ButtonCreateSubmit : MonoBehaviour
{
    [Header("Windows")]
    public GameObject ButtonSubmit;
    public GameObject ButtonSubmitEdit;

    public void OnSubmit()
    {
        if (ButtonSubmit != null) ButtonSubmit.SetActive(true);
        if (ButtonSubmitEdit != null) ButtonSubmitEdit.SetActive(false);
    }
    
    public void OnSubmitEdit()
    {
        if (ButtonSubmitEdit != null) ButtonSubmitEdit.SetActive(true);
        if (ButtonSubmit != null) ButtonSubmit.SetActive(false);
    }
    
}