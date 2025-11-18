using UnityEngine;
using UnityEngine.EventSystems;

public class Choice : MonoBehaviour, IPointerClickHandler
{
    public int choiceIndex;               // 0–3
    public ControllerLevel controller;    // drag controller level

    public void OnPointerClick(PointerEventData eventData)
    {
        controller.OnUserChoose(choiceIndex);
    }
}
