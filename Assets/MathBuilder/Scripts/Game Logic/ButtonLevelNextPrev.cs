using UnityEngine;

public class ButtonLevelNextPrev : MonoBehaviour
{
    public ControllerLevel controller;
    public bool isNext;

    public void OnButtonClick()
    {
        if (isNext)
            controller.NextQuestion();
        else
            controller.PrevQuestion();
    }
}
