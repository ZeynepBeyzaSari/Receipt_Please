
using UnityEngine;
using UnityEngine.EventSystems;

public class PCClick : MonoBehaviour
{
    public MenuController menuController;
    public TimeManager timeManager;

    void OnMouseUpAsButton()
    {
        // Gün bittiyse bilgisayara tıklanamaz.
        if (timeManager != null && timeManager.gunBitti)
        {
            return;
        }

        // Fare UI üzerindeyse bilgisayar açılmaz.
        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        // Bilgisayar menüsünü aç.
        if (menuController != null)
        {
            menuController.OpenComputerMenu();
        }
    }
}
