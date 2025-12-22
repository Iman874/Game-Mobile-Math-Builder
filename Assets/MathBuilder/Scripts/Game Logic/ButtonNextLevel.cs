using UnityEngine;

public class ButtonNextLevel : MonoBehaviour
{
    public ControllerLevel controller;

    // fungsi yang dipanggil dari Button → OnClick()
    public void OnNextLevelButtonPressed()
    {
        controller.GoToNextLevel();
    }

    public void OnMainMenuButtonPressed()
    {
        controller.GoToMainMenu();
    }
}
