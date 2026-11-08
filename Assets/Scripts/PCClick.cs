/*using UnityEngine;
using UnityEngine.EventSystems;

public class PCClick : MonoBehaviour
{
    public MenuController menuController;

    void OnMouseDown()
    {
        // Fare şu an bir UI (Tab, Inventory, Button vb.) üzerindeyse arkadaki PC tıklamasını engelle
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        // PC'ye tıklandığında menüyü toggle yapmak yerine doğrudan AÇ
        if (menuController != null)
        {
            menuController.OpenComputerMenu();
        }
    }
}*/
using UnityEngine;
using UnityEngine.EventSystems;

public class PCClick : MonoBehaviour
{
    public MenuController menuController;

    // OnMouseDown yerine OnMouseUpAsButton kullanarak istemsiz dosya tıklamasını engelliyoruz
    void OnMouseUpAsButton()
    {
        // Fare tıklama anında herhangi bir UI elemanının üzerindeyse tetiklenme
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        // PC'ye tıklandığında menüyü aç
        if (menuController != null)
        {
            menuController.OpenComputerMenu();
        }
    }
}