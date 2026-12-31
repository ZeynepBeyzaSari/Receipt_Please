using UnityEngine;
using UnityEngine.EventSystems;

public class CustomerClickHandler : MonoBehaviour, IPointerClickHandler
{
    public CustomerManager customerManager;

    private void Start()
    {
        if (customerManager == null)
            customerManager = FindObjectOfType<CustomerManager>();
    }

    // 2D Sprite (BoxCollider2D ile) tiklandiginda
    private void OnMouseDown()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        if (!PCPowerController.GirdiKilitli && customerManager != null)
            customerManager.MusteriyeTiklandi();
    }

    // UI Image olarak kullaniliyorsa tiklandiginda
    public void OnPointerClick(PointerEventData eventData)
    {
        if (!PCPowerController.GirdiKilitli && customerManager != null)
            customerManager.MusteriyeTiklandi();
    }
}