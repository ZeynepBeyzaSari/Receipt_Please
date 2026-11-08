/*using UnityEngine;

public class ComputerDesktopManager : MonoBehaviour
{
    [Header("Monitör Ýçi Pencereler")]
    public GameObject inventoryPage; // Hierarchy'deki InventoryPage
    public GameObject settingsPage;  // Hierarchy'deki SettingsPage

    void Start()
    {
        // Bilgisayar ilk açýldýðýnda pencereler kapalý dursun, sadece masaüstü görünsün
        CloseAllWindows();
    }

    // InventoryButton basýlýnca çalýþacak
    public void OpenInventory()
    {
        CloseAllWindows();
        if (inventoryPage != null)
        {
            inventoryPage.SetActive(true);
        }
    }

    // SettingsButton basýlýnca çalýþacak
    public void OpenSettings()
    {
        CloseAllWindows();
        if (settingsPage != null)
        {
            settingsPage.SetActive(true);
        }
    }

    // PlayerButton ve MedicineButton için þimdilik boþ metotlar (ileride doldurabilirsin)
    public void OpenPlayerFile()
    {
        Debug.Log("Player dosyasý henüz hazýrlanmadý.");
    }

    public void OpenMedicineFile()
    {
        Debug.Log("Medicine dosyasý henüz hazýrlanmadý.");
    }

    // Pencerelerin içindeki BackButton / Kapat butonlarýna ve sýfýrlamalara baðlanacak
    public void CloseAllWindows()
    {
        if (inventoryPage != null) inventoryPage.SetActive(false);
        if (settingsPage != null) settingsPage.SetActive(false);
    }
}*/
using UnityEngine;

public class ComputerDesktopManager : MonoBehaviour
{
    [Header("Monitör Ýçi Pencereler")]
    public GameObject inventoryPage;
    public GameObject settingsPage;

    void OnEnable()
    {
        // Ekran (ComputerPage) her açýldýðýnda pencereler kapalý olarak baþlasýn
        CloseAllWindows();
    }

    void Start()
    {
        CloseAllWindows();
    }

    public void OpenInventory()
    {
        CloseAllWindows();
        if (inventoryPage != null) inventoryPage.SetActive(true);
    }

    public void OpenSettings()
    {
        CloseAllWindows();
        if (settingsPage != null) settingsPage.SetActive(true);
    }

    public void CloseAllWindows()
    {
        if (inventoryPage != null) inventoryPage.SetActive(false);
        if (settingsPage != null) settingsPage.SetActive(false);
    }
}