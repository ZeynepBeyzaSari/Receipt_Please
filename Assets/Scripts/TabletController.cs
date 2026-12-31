using UnityEngine;
using UnityEngine.EventSystems;

public class TabletController : MonoBehaviour, IPointerClickHandler
{
    public GameObject tabletPanel;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || eventData.clickCount != 2)
            return;

        TabletAc();
    }

    public void TabletAc()
    {
        if (PCPowerController.GirdiKilitli || !tabletPanel || tabletPanel.activeSelf) return;
        tabletPanel.SetActive(true);
    }

    public void TabletKapat()
    {
        if (tabletPanel) tabletPanel.SetActive(false);
    }
}
