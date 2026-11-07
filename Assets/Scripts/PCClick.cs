using UnityEngine;

public class PCClick : MonoBehaviour
{
    public MenuController menuController;

    void OnMouseDown()
    {
        // PC'ye tıklandığında MenuController içindeki açma/kapama metodunu tetikle
        if (menuController != null)
        {
            menuController.ToggleMenu();
        }
    }
}