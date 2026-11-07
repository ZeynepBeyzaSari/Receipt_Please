using UnityEngine;

public class InventoryController : MonoBehaviour
{
    public GameObject inventoryPanel; // Inspector'da 'Slots' objesini baðla!
    public GameObject slotPrefab;
    public int slotCount = 24; // 3x8 = 24 slot
    public GameObject[] itemPrefabs;

    void Start()
    {
        CreateSlots();
    }

    void CreateSlots()
    {
        if (inventoryPanel == null || slotPrefab == null) return;

        for (int i = 0; i < slotCount; i++)
        {
            // 'false' ekleyerek dünya koordinatý kaymasýný engelliyoruz
            GameObject slotObj = Instantiate(slotPrefab, inventoryPanel.transform, false);
            Slot slot = slotObj.GetComponent<Slot>();

            // Eþyalarý slotlarýn içine yerleþtirme
            if (itemPrefabs != null && i < itemPrefabs.Length && itemPrefabs[i] != null)
            {
                GameObject item = Instantiate(itemPrefabs[i], slot.transform, false);
                RectTransform itemRect = item.GetComponent<RectTransform>();

                if (itemRect != null)
                {
                    itemRect.anchoredPosition = Vector2.zero;
                }

                if (slot != null)
                {
                    slot.currentItem = item;
                }
            }
        }
    }
}
